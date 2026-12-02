/* Golf TikTok telemetry. No login, no gameplay waits, no vendor SDK modifications. */
'use strict';
function createRuntime(cfg, root, sdkFactory, clock) {
  clock = clock || { now: Date.now, later: setTimeout };
  var td, ready = false, early = false, initializing = false, retry, applied = '', result, identityRevision=0, appliedRevision=-1;
  var buffer = [], nativeEvents = [], requests = {}, active, next = 0;
  var startTime = clock.now(), segment = startTime, shots = 0, hidden = false, done = false, progress = {}, recovery = false;
  var api = (root.TTMinis && root.TTMinis.game) || root.tt || root.jssdk;
  if (!root.tt && api) root.tt = api;
  if (!root.GameGlobal) root.GameGlobal = root;
  var scope = [cfg.backendUrl, cfg.gameId, cfg.channel, cfg.platformAppId, cfg.appId, cfg.serverUrl].join('|');
  var cacheKey = 'golf:td:verified:v1:' + scope, cached = '';
  function safe(fn) { try { return fn(); } catch (_) { return undefined; } }
  safe(function () {
    var c = api.getStorageSync(cacheKey);
    if (typeof c === 'string') c = JSON.parse(c);
    if (c && c.version === 1 && c.verifiedBy === 'server' && c.scope === scope && typeof c.openid === 'string') cached = c.openid.trim();
  });
  var status = cached ? 'cached' : 'pending', account = cached;
  var source = safe(function () { var q=api.getLaunchOptionsSync().query; return q.source || q.link; }) || '0';
  var common = {game: cfg.game, game_id: cfg.gameId, platform_app_id: cfg.platformAppId, channel: cfg.channel, channel_name: cfg.channelName,
    app_version: cfg.version, game_version: cfg.version, source: String(source), ab_group: 'default',
    cfg_version: 'local', cfg_version_source: 'local', identity_status: status};
  function applyIdentity() {
    if (!ready || !early || !result || appliedRevision === identityRevision) return;
    if (account !== applied) { if (account) td.login(account); else td.logout(); applied = account; }
    td.unsetSuperProperty('is_new_user');
    td.unsetSuperProperty('is_new_user_source');
    var p = {identity_status: status};
    if (result.success && typeof result.isNew === 'boolean') { p.is_new_user = result.isNew; p.is_new_user_source = 'server'; }
    td.setSuperProperties(p);
    appliedRevision = identityRevision;
  }
  function deliver(e) {
    if (e.first) td.trackFirst({eventName:e.name, properties:e.props, firstCheckId:cfg.gameId + ':' + td.getDeviceId()});
    else td.track({eventName:e.name, properties:e.props});
  }
  function drain() {
    if (!ready || !early) return;
    // Identity persistence errors must never prevent anonymous/current-identity events.
    safe(applyIdentity);
    while (buffer.length) {
      var e = buffer[0];
      try { deliver(e); buffer.shift(); } catch (_) { break; }
    }
  }
  function track(name, props, first) {
    var e = {name:name, props:props || {}, first:!!first};
    if (buffer.length === 256) buffer.shift();
    buffer.push(e);
    safe(drain);
    if (!ready && !retry) init();
  }
  function init() {
    if (ready || initializing) return;
    initializing = true;
    try {
      td = td || sdkFactory();
      td.init({appId:cfg.appId, serverUrl:cfg.serverUrl, enableLog:false, enableBatch:true});
      if (!td.getDistinctId()) throw new Error('distinctId pending');
      td.logout(); td.unsetSuperProperty('is_new_user'); td.unsetSuperProperty('is_new_user_source');
      td.setSuperProperties(common);
      if (cached) td.login(cached);
      applied = cached;
      td.registerAnalyticsObserver(function (type, info) {
        if (type === 'onDataEnqueue' && info && info.event && info.event['#event_name'] === 'load_start' && !early) {
          early = true;
          // Observer runs inside SDK enqueue. Apply identity only after that enqueue completes.
          Promise.resolve().then(function () { safe(drain); });
        }
      });
      ready = true;
      td.track({eventName:'load_start', properties:{}});
      safe(function () { td.flush(); });
    } catch (_) {
      ready = false;
      if (!retry) retry = clock.later(function () { retry = null; init(); }, 3000);
    } finally { initializing = false; }
  }
  function identity(value) {
    identityRevision++;
    if (!value || !value.success || typeof value.openid !== 'string' || !value.openid.trim()) {
      result = {success:false}; status = cached ? 'cached' : 'failed'; account = cached;
    } else {
      result = value; account = value.openid.trim(); status = 'identified';
      safe(function () { api.setStorageSync(cacheKey, {version:1, verifiedBy:'server', scope:scope, openid:account}); });
    }
    safe(drain);
  }
  function propsFor(r, extra) { return Object.assign({placement:r.placement, entry_id:r.entry, ad_type:r.type, request_id:r.id}, extra || {}); }
  function event(r, name, extra) { track(name, propsFor(r, extra)); }
  function notify(r, type, extra) {
    if (nativeEvents.length === 32) nativeEvents.shift();
    nativeEvents.push(Object.assign({request_id:r.id, type:type}, extra || {}));
  }
  function fill(r, source) {
    if (r.terminal || r.fill) return;
    r.fill = true; event(r, 'ad_fill', {fill_source:source});
  }
  function shown(r) {
    if (r.terminal || r.shown) return;
    fill(r, 'show_success'); r.shown = true; event(r, 'ad_show'); notify(r, 'show');
  }
  function failed(r, reason) {
    if (!r || r.terminal) return;
    r.terminal = true;
    if (!r.fill) event(r, 'ad_nofill', {reason:reason});
    else event(r, 'ad_error', {reason:reason});
    notify(r, 'error');
    if (active === r) active = null;
  }
  function closed(r, ended) {
    if (r.terminal) return;
    r.terminal = true; r.eligible = ended === true && r.type === 'rewarded';
    event(r, 'ad_close', {is_ended:ended === true, shown:r.shown});
    notify(r, 'close', {ended:ended === true, shown:r.shown});
    if (active === r) active = null;
  }
  function observe(ad, type) {
    if (!ad || ad.__golfObserved) return ad;
    // One native object can be reused; callbacks resolve its current request at delivery time.
    var state = {request:active && active.type === type ? active : null};
    safe(function () { Object.defineProperty(ad, '__golfObserved', {value:state}); });
    function bind(method, fn) { if (typeof ad[method] === 'function') safe(function () { ad[method](fn); }); }
    bind('onLoad', function () { var r = state.request; if (r) fill(r, 'onLoad'); });
    bind('onError', function () { failed(state.request, 'native_error'); });
    bind('onClose', function (res) { if (state.request) closed(state.request, !!(res && res.isEnded)); });
    bind('onClick', function () { var r = state.request; if (r && r.shown && !r.clicked) { r.clicked = true; event(r, 'ad_click'); } });
    // Revenue is deliberately not inferred: this SDK exposes no verified paid-impression API.
    var show = ad.show;
    if (typeof show === 'function') ad.show = function () {
      var r = active && active.type === type ? active : null;
      if (r) state.request = r;
      var value;
      try { value = show.apply(this, arguments); } catch (e) { failed(r, 'show_throw'); throw e; }
      if (r && value && typeof value.then === 'function') {
        value.then(function () { shown(r); }, function () { failed(r, 'show_rejected'); });
      }
      return value;
    };
    return ad;
  }
  function installAds() {
    [root.tt, root.jssdk, root.TTMinis && root.TTMinis.game].forEach(function (host) {
      if (!host) return;
      ['createRewardedVideoAd','createInterstitialAd'].forEach(function (key) {
        var factory = host[key]; if (typeof factory !== 'function' || factory.__golfWrapped) return;
        var type = key === 'createRewardedVideoAd' ? 'rewarded' : 'interstitial';
        var wrapper = function () {
          var ad = factory.apply(this, arguments);
          // Preserve factories returning promises as well as synchronous native objects.
          if (ad && typeof ad.then === 'function') { ad.then(function (v) { observe(v, type); }, function () { failed(active, 'create_rejected'); }); return ad; }
          return observe(ad, type);
        };
        wrapper.__golfWrapped = true;
        safe(function () { host[key] = wrapper; });
      });
    });
  }
  function beginAd(c) {
    installAds();
    var r = {id:c.id || String(++next), placement:c.placement, entry:c.entry_id || c.placement, type:c.ad_type, terminal:false, rewarded:false, eligible:false};
    requests[r.id] = r; active = r;
    event(r, 'ad_request');
    // Retain only a bounded amount of completed request state, including delayed wheel grants.
    var keys = Object.keys(requests); if (keys.length > 64) keys.slice(0, keys.length - 64).forEach(function(k) { if (requests[k].terminal) delete requests[k]; });
  }
  function command(c) {
    switch (c.op) {
    case 'identity': identity(c); break;
    case 'track': if (c.name === 'shot_end') shots++; track(c.name, c.props, c.first); break;
    case 'config': Object.assign(common, c.props); if (ready) safe(function () { td.setSuperProperties(c.props); }); break;
    case 'load_done': if (!done) { done = true; track('load_done', {ms:Math.max(0, clock.now()-startTime)}); } break;
    case 'ad_begin': beginAd(c); break;
    case 'ad_fail': failed(requests[c.id], c.reason || 'timeout'); break;
    case 'ad_close': if (requests[c.id]) closed(requests[c.id], c.ended); break;
    case 'ad_reward':
      var r = requests[c.id];
      if (r && r.eligible && !r.rewarded && c.amount > 0) { r.rewarded = true; event(r,'ad_reward',{reward_id:r.id,reward_type:c.reward_type,amount:c.amount}); }
      break;
    case 'flush': if (ready) safe(function () { td.flush(); }); break;
    }
  }
  function milestone(pct) { if (!progress[pct]) { progress[pct]=true; track('load_progress', {pct:pct}); } }
  function hide() {
    if (hidden || active) return;
    hidden = true;
    track('session_end', {shots:shots, secs:Math.max(0, (clock.now()-segment)/1000)});
    if (ready) safe(function () { td.flush(); });
  }
  function show() { recovery=true; if (hidden) { hidden=false; segment=clock.now(); shots=0; } if (!ready) init(); installAds(); }
  safe(function () { api.onHide(hide); api.onShow(show); });
  safe(function () { api.onNetworkStatusChange(function (r) { if (r.isConnected) { recovery=true; init(); if (ready) td.flush(); } }); });
  installAds(); init();
  return {command:command, milestone:milestone, hide:hide, show:show,
    poll:function () { return nativeEvents.shift() || null; },
    consumeRecovery:function () { var value=recovery; recovery=false; return value; },
    state:function () { return {ready:ready, early:early, status:status, buffered:buffer.length}; }};
}
function start(cfg) {
  var root = typeof GameGlobal !== 'undefined' ? GameGlobal : globalThis;
  if (root.__golfTD) return root.__golfTD;
  root.__golfTD = createRuntime(cfg, root, function () { return require('./tdanalytics.mg.tt.min.js'); });
  return root.__golfTD;
}
module.exports = {createRuntime:createRuntime, start:start};
