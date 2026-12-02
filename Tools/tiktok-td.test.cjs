'use strict';
const {test}=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const vm=require('node:vm');
const path=require('node:path');
const {createRuntime}=require('../Assets/TikTokTD/golf-td.js');
const config={game:'Golf Master',gameId:'KLT-1010',channel:19,channelName:'TikTok',version:'1.0.0',platformAppId:'7713758210221606913',
 backendUrl:'https://www.kltct.com/kltgame',appId:'651402d82a254e1096444a144df78f74',serverUrl:'https://global-receiver-ta.thinkingdata.cn'};
const settle=async()=>{for(let i=0;i<15;i++) await Promise.resolve();};
function harness(options={}) {
 let now=0, timer=0, account='', supers={}, observer, initFails=options.initFails||0;
 const timers=new Map(), storage=options.storage||new Map(), events=[], transport=[], listeners={}, system=[];
 const later=(fn,ms=0)=>{timers.set(++timer,{fn,at:now+ms});return timer;};
 const api={getStorageSync:k=>storage.get(k)||'',setStorageSync:(k,v)=>storage.set(k,v),removeStorage:({key})=>storage.delete(key),
   removeStorageSync:k=>storage.delete(k),getLaunchOptionsSync:()=>({query:{}}),
   onShow:fn=>{listeners.show=fn;},onHide:fn=>{listeners.hide=fn;},onNetworkStatusChange:fn=>{listeners.network=fn;},
   getNetworkType:o=>{o.success({networkType:'wifi'});o.complete();},getSystemInfo:o=>system.push(o),
   getEnvInfoSync:()=>({microapp:{mpVersion:'1.0.0'}}),
   request:o=>{transport.push(o);if(!options.offline)o.success?.({statusCode:200,data:{}});return {abort(){}};}};
 const sdk={init(){if(initFails-->0)throw Error('unready');},getDistinctId:()=> 'device-golf',getDeviceId:()=> 'device-golf',
   login:id=>{account=id;},logout:()=>{account='';},setSuperProperties:p=>Object.assign(supers,p),unsetSuperProperty:k=>delete supers[k],
   flush(){},registerAnalyticsObserver:fn=>{observer=fn;},track(e){const event={'#event_name':e.eventName,'#account_id':account||undefined,
   '#distinct_id':'device-golf',properties:{...supers,...e.properties}};events.push(event);observer?.('onDataEnqueue',{event});},
   trackFirst(e){if(events.some(v=>v['#event_name']===e.eventName))return;sdk.track(e);}};
 let runtime;
 const root={TTMinis:{game:api}};
 function realSDK() {
   class ClockDate extends Date {constructor(...args){super(...(args.length?args:[1796083200000+now]));}static now(){return 1796083200000+now;}}
   const sandbox={tt:api,TTMinis:{game:api},Date:ClockDate,module:{exports:{}},setTimeout:later,clearTimeout:id=>timers.delete(id),
     console:{log(){},warn(){},error(){}},setInterval:(fn,ms)=>later(fn,ms),clearInterval:id=>timers.delete(id)};
   sandbox.GameGlobal=sandbox;
   vm.runInNewContext(fs.readFileSync(path.resolve(__dirname,'../Assets/TikTokTD/tdanalytics.mg.tt.min.js'),'utf8'),sandbox);
   const td=sandbox.module.exports, reg=td.registerAnalyticsObserver;
   td.registerAnalyticsObserver=function(fn){reg.call(td,(type,info)=>{if(type==='onDataEnqueue')events.push(JSON.parse(JSON.stringify(info.event)));fn(type,info);});};
   return td;
 }
 const actual=options.real?realSDK():sdk;
 const start=(override={})=>runtime=createRuntime({...config,...override},root,()=>actual,{now:()=>now,later});
 async function advance(ms=0){const end=now+ms;await settle();for(let guard=0;guard<1000;guard++){
   const next=[...timers].filter(([,v])=>v.at<=end).sort((a,b)=>a[1].at-b[1].at)[0];if(!next)break;
   timers.delete(next[0]);now=next[1].at;next[1].fn();await settle();}now=end;await settle();}
 async function completeSystem(){for(const o of system.splice(0)){o.success({appName:'TikTok',system:'Android 14',platform:'android',screenWidth:720,screenHeight:1280});o.complete();}await settle();}
 return {start,advance,completeSystem,root,api,sdk:actual,events,storage,transport,listeners,get runtime(){return runtime;}};
}
const track=(r,name,props={})=>r.command({op:'track',name,props});
const login=(r,id='server-B')=>r.command({op:'identity',success:true,openid:id,isNew:false});
const named=(h,n)=>h.events.filter(e=>e['#event_name']===n);

for(const game of ['Golf King','Golf Master'])test('skin identity is present before login and retained after login: '+game,async()=>{
 const h=harness({real:true}),app=game==='Golf King'?'king-fixture':'master-fixture';
 const r=h.start({game,platformAppId:app});await h.completeSystem();await settle();
 const first=named(h,'load_start')[0];assert.ok(first);
 assert.equal(first.properties.game,game);assert.equal(first.properties.platform_app_id,app);
 assert.equal(first.properties.is_new_user,undefined);
 login(r);track(r,'shot_end');await settle();
 const last=named(h,'shot_end')[0];assert.equal(last.properties.game,game);assert.equal(last.properties.platform_app_id,app);
 assert.equal(last.properties.channel,19);
});

for(const delay of [12000,18000,25000]) test('events upload before delayed identity '+delay,async()=>{
 const h=harness(),r=h.start();await settle();track(r,'upgrade',{source:'coin'});await h.advance(delay);
 assert.equal(named(h,'upgrade').length,1);assert.equal(named(h,'upgrade')[0]['#account_id'],undefined);
 login(r);track(r,'shot_end');assert.equal(named(h,'shot_end')[0]['#account_id'],'server-B');
 assert.equal(named(h,'shot_end')[0].properties.identity_status,'identified');
 assert.equal(named(h,'load_start').length,1);
});
test('absent identity still sends all subsequent events',async()=>{
 const h=harness(),r=h.start();await settle();r.command({op:'identity',success:false});track(r,'upgrade');await h.advance(60000);track(r,'shot_end');
 assert.equal(named(h,'shot_end').length,1);assert.equal(named(h,'shot_end')[0].properties.identity_status,'failed');
 assert.equal(named(h,'shot_end')[0].properties.is_new_user,undefined);
});
test('identity SDK exception never gates business events',async()=>{
 const h=harness(),r=h.start();await settle();h.sdk.login=()=>{throw Error('identity persistence unavailable');};
 login(r);track(r,'shot_end');track(r,'upgrade');
 assert.equal(named(h,'shot_end').length,1);assert.equal(named(h,'upgrade').length,1);
 assert.equal(named(h,'shot_end')[0].properties.identity_status,'pending');
});
test('cache A is used at startup and replaced by verified B without replay',async()=>{
 const h=harness(),r=h.start();await settle();login(r,'A');
 const h2=harness({storage:h.storage}),r2=h2.start();await settle();
 assert.equal(named(h2,'load_start')[0]['#account_id'],'A');assert.equal(named(h2,'load_start')[0].properties.is_new_user,undefined);
 login(r2,'B');track(r2,'upgrade');assert.equal(named(h2,'upgrade')[0]['#account_id'],'B');assert.equal(named(h2,'load_start').length,1);
 const h3=harness({storage:h.storage});h3.start({platformAppId:'different-app'});await settle();assert.equal(named(h3,'load_start')[0]['#account_id'],undefined);
});
test('SDK can recover after init failure; buffer is bounded and identity does not block',async()=>{
 const h=harness({initFails:3}),r=h.start();for(let i=0;i<300;i++)track(r,'event_'+i);assert.equal(r.state().buffered,256);login(r);await h.advance(9000);
 assert.equal(r.state().ready,true);assert.ok(r.state().buffered<=256);assert.ok(h.events.length>0);
 assert.equal(named(h,'load_start').length,1);
});
for(const cached of [false,true]) for(const serverFirst of [false,true]) test('REAL SDK enqueue barrier cache='+cached+' serverFirst='+serverFirst,async()=>{
 const seed=harness(),seedR=seed.start();await settle();if(cached)login(seedR,'A');
 const h=harness({real:true,storage:seed.storage}),r=h.start();
 if(serverFirst){login(r,'B');assert.equal(h.events.length,0);}
 await h.completeSystem();await h.advance();
 assert.equal(named(h,'load_start').length,1);const early=named(h,'load_start')[0];
 assert.equal(early['#account_id'],cached?'A':undefined);assert.equal(early.properties.identity_status,cached?'cached':'pending');
 if(!serverFirst)login(r,'B');track(r,'upgrade');await h.advance();
 assert.equal(named(h,'upgrade')[0]['#account_id'],'B');assert.equal(named(h,'upgrade')[0].properties.is_new_user,false);
 assert.equal(early['#distinct_id'],named(h,'upgrade')[0]['#distinct_id']);
 r.command({op:'flush'});await h.advance(12000);assert.ok(h.transport.length>0,'real SDK transport was invoked against mock');
});
test('REAL SDK offline collection does not await identity',async()=>{
 const h=harness({real:true,offline:true}),r=h.start();await h.completeSystem();track(r,'shot_end');await h.advance();
 assert.equal(named(h,'shot_end').length,1);r.command({op:'flush'});await h.advance(15000);
 assert.ok(h.transport.length>0);assert.equal(named(h,'shot_end').length,1);
});
function nativeAd(h,{reject=false,throwShow=false,promise=true}={}) {
 const listeners={};let resolve,rejectPromise;
 const p=new Promise((a,b)=>{resolve=a;rejectPromise=b;});
 const ad={show(){if(throwShow)throw Error('show failed');if(reject)rejectPromise(Error('not available'));return promise?p:undefined;}};
 for(const key of ['Load','Close','Error','Click'])ad['on'+key]=fn=>{listeners[key]=fn;};
 h.api.createRewardedVideoAd=()=>ad;
 return {ad,p,listeners,resolve};
}
function begin(h,id='r1',placement='R6') {h.runtime.command({op:'ad_begin',id,placement,ad_type:'rewarded'});return h.api.createRewardedVideoAd({adUnitId:'unit'});}
test('real show, duplicate callbacks, delayed business grant are independently deduplicated',async()=>{
 const h=harness();h.start();await settle();const a=nativeAd(h),ad=begin(h);
 assert.equal(named(h,'ad_show').length,0);assert.equal(ad.show(),a.p);a.resolve();await settle();
 a.listeners.Load();a.listeners.Load();a.listeners.Click();a.listeners.Click();a.listeners.Close({isEnded:true});a.listeners.Close({isEnded:true});
 assert.equal(named(h,'ad_fill').length,1);assert.equal(named(h,'ad_show').length,1);assert.equal(named(h,'ad_close').length,1);
 assert.equal(named(h,'ad_reward').length,0);await h.advance(3000);
 h.runtime.command({op:'ad_reward',id:'r1',reward_type:'coins',amount:200});h.runtime.command({op:'ad_reward',id:'r1',reward_type:'coins',amount:200});
 assert.equal(named(h,'ad_reward').length,1);assert.equal(named(h,'ad_click').length,1);
 assert.equal(named(h,'ad_revenue').length,0);
});
for(const mode of ['reject','throw','early','timeout','error_then_close'])test('ad '+mode+' cannot grant a reward or fake a show',async()=>{
 const h=harness();h.start();await settle();const a=nativeAd(h,{reject:mode==='reject',throwShow:mode==='throw',promise:mode==='timeout'||mode==='reject'}),ad=begin(h);
 if(mode==='throw')assert.throws(()=>ad.show());else ad.show();await settle();
 if(mode==='early')a.listeners.Close({isEnded:false});
 if(mode==='timeout')h.runtime.command({op:'ad_fail',id:'r1',reason:'timeout'});
 if(mode==='error_then_close'){a.listeners.Error({});a.listeners.Close({isEnded:true});}
 h.runtime.command({op:'ad_reward',id:'r1',reward_type:'coins',amount:200});
 assert.equal(named(h,'ad_reward').length,0);assert.equal(named(h,'ad_show').length,0);
 if(mode!=='early')assert.equal(named(h,'ad_nofill').length,1);
});
test('native hide during ad does not emit session_end; real background does once',async()=>{
 const h=harness();h.start();await settle();const a=nativeAd(h);begin(h).show();h.listeners.hide();assert.equal(named(h,'session_end').length,0);
 a.listeners.Close({isEnded:false});h.listeners.show();await h.advance(1000);track(h.runtime,'shot_end');h.listeners.hide();h.listeners.hide();
 assert.equal(named(h,'session_end').length,1);assert.equal(named(h,'session_end')[0].properties.shots,1);
 h.listeners.network({isConnected:true});assert.equal(h.runtime.consumeRecovery(),true);assert.equal(h.runtime.consumeRecovery(),false);
});
test('load milestones, first_shot and ready are once-only',async()=>{
 const h=harness();const r=h.start();await settle();for(let i=0;i<2;i++){[25,50,75].forEach(r.milestone);r.command({op:'load_done'});r.command({op:'track',name:'first_shot',first:true});}
 assert.equal(named(h,'load_progress').length,3);assert.equal(named(h,'load_done').length,1);assert.equal(named(h,'first_shot').length,1);
 assert.equal(named(h,'load_done')[0].properties.game,'Golf Master');assert.equal(named(h,'load_done')[0].properties.channel,19);
});
test('WebGL bridge transports commands and frees polled event buffers',()=>{
 const memory=new Map(),commands=[];let freed,allocation=100;
 const sandbox={LibraryManager:{library:{}},mergeInto:(a,b)=>Object.assign(a,b),UTF8ToString:v=>v,
   lengthBytesUTF8:s=>Buffer.byteLength(s),_malloc:()=>++allocation,stringToUTF8:(s,p)=>memory.set(p,s),_free:p=>{freed=p;memory.delete(p);},
   GameGlobal:{__golfTD:{command:c=>commands.push(c),poll:()=>({request_id:'request',type:'close',ended:false}),consumeRecovery:()=>true}}};
 vm.runInNewContext(fs.readFileSync(path.resolve(__dirname,'../Assets/Plugins/WebGL/GolfTD.jslib'),'utf8'),sandbox);
 const bridge=sandbox.LibraryManager.library;bridge.GolfTD_Command('{"op":"track","name":"shot_end"}');
 assert.equal(commands[0].name,'shot_end');const ptr=bridge.GolfTD_Poll();assert.equal(JSON.parse(memory.get(ptr)).request_id,'request');
 bridge.GolfTD_Free(ptr);assert.equal(freed,ptr);assert.equal(memory.size,0);assert.equal(bridge.GolfTD_RecoveryRequested(),1);
});
test('WebGL bridge reports a missing export bootstrap once without blocking gameplay',()=>{
 const warnings=[];
 const sandbox={LibraryManager:{library:{}},mergeInto:(a,b)=>Object.assign(a,b),UTF8ToString:v=>v,GameGlobal:{},console:{warn:s=>warnings.push(s)}};
 vm.runInNewContext(fs.readFileSync(path.resolve(__dirname,'../Assets/Plugins/WebGL/GolfTD.jslib'),'utf8'),sandbox);
 sandbox.LibraryManager.library.GolfTD_Command('{"op":"load_done"}');
 sandbox.LibraryManager.library.GolfTD_Command('{"op":"track","name":"shot_end"}');
 assert.equal(warnings.length,1);assert.match(warnings[0],/Missing early TD bootstrap/);
});
