mergeInto(LibraryManager.library, {
  LbtWxVibrateShort: function () {
    if (typeof wx !== "undefined" && typeof wx.vibrateShort === "function") {
      wx.vibrateShort({ type: "light" });
    }
  },

  WxAddShortcut: function () {
    try {
      if (typeof wx === "undefined") {
        console.warn("[WxAddShortcut] wx undefined");
        return;
      }
      if (typeof wx.addShortcut === "function") {
        wx.addShortcut({
          success: function (res) {
            console.log("[WxAddShortcut] success", res);
          },
          fail: function (err) {
            console.warn("[WxAddShortcut] fail", err);
          }
        });
        return;
      }
      // 部分基础库 / 宿主使用 saveAppToDesktop
      if (typeof wx.saveAppToDesktop === "function") {
        wx.saveAppToDesktop({
          success: function (res) {
            console.log("[WxAddShortcut] saveAppToDesktop success", res);
          },
          fail: function (err) {
            console.warn("[WxAddShortcut] saveAppToDesktop fail", err);
          }
        });
        return;
      }
      console.warn("[WxAddShortcut] API not available");
    } catch (e) {
      console.error("[WxAddShortcut] exception", e);
    }
  },

  WxCheckShortcut: function () {
    // 同步探测能力：1=已添加/存在，0=未添加或未知（Unity 侧再决定是否弹窗）
    try {
      if (typeof wx === "undefined") {
        return 0;
      }
      // 部分实现支持同步检查；没有则返回 0，允许继续弹引导
      if (typeof wx.checkShortcut === "function") {
        // 异步 API 无法在此同步返回，统一交由业务侧弹窗
        return 0;
      }
      return 0;
    } catch (e) {
      console.error("[WxCheckShortcut] exception", e);
      return 0;
    }
  }
});
