mergeInto(LibraryManager.library, {
      GetOAID: function () {
        if ("function" == typeof window["qg"].getOAID) {
            console.info("function == typeof qg.getOAID");
            window["qg"].getOAID({
              success: function (ret) {
                console.info("qg.getOAID success :" + JSON.stringify(ret.oaid));
                window.qg.unityInstance.Module.SendMessage("AdMgr", "ReceiveOaid", ret.oaid);
              },
              fail: function (erromsg, errocode) {
                console.info("qg.getOAID fail " + errocode + ": " + erromsg);
              },
              complete: function () {
                console.info("qg.getOAID complete");
              },
            });
          } else {
            console.info("function != typeof qg.getOAID");
          }
        },
});