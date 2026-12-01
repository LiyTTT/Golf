mergeInto(LibraryManager.library, {
  GolfTD_Free: function (ptr) { _free(ptr); },
  GolfTD_RecoveryRequested: function () {
    var root = typeof GameGlobal !== 'undefined' ? GameGlobal : globalThis;
    return root.__golfTD && root.__golfTD.consumeRecovery() ? 1 : 0;
  },
  GolfTD_Command: function (json) {
    try {
      var root = typeof GameGlobal !== 'undefined' ? GameGlobal : globalThis;
      if (root.__golfTD) root.__golfTD.command(JSON.parse(UTF8ToString(json)));
      else if (!root.__golfTDMissingWarned) {
        root.__golfTDMissingWarned = true;
        console.warn('[GolfTD] Missing early TD bootstrap. Re-export with Golf/TikTok TD/Build TikTok with TD or install TD into this export. Gameplay continues.');
      }
    } catch (e) { console.warn('[GolfTD] command failed; game continues'); }
  },
  GolfTD_Poll: function () {
    try {
      var root = typeof GameGlobal !== 'undefined' ? GameGlobal : globalThis;
      var value = root.__golfTD && root.__golfTD.poll();
      if (value) {
        var json = JSON.stringify(value), size = lengthBytesUTF8(json) + 1;
        var ptr = _malloc(size); stringToUTF8(json, ptr, size); return ptr;
      }
    } catch (e) {}
    return 0;
  }
});
