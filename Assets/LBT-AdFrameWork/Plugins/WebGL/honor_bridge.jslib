mergeInto(LibraryManager.library, {
    GetDeviceId: function () {
        var qgApi = window.qg;
        if (!qgApi) {
            console.info("[honor_bridge] qg not found");
            return;
        }

        function sendOaidToUnity(oaid) {
            oaid = oaid ? String(oaid) : "";
            try {
                if (typeof unityInstance !== "undefined" && unityInstance.SendMessage) {
                    unityInstance.SendMessage("AdMgr", "ReceiveOaid", oaid);
                    return;
                }
                if (qgApi.unityInstance && qgApi.unityInstance.Module && qgApi.unityInstance.Module.SendMessage) {
                    qgApi.unityInstance.Module.SendMessage("AdMgr", "ReceiveOaid", oaid);
                    return;
                }
                console.error("[honor_bridge] unityInstance not found, oaid=" + oaid);
            } catch (e) {
                console.error("[honor_bridge] SendMessage error: " + e);
            }
        }

        function extractOaid(res) {
            if (!res) return "";
            if (res.oaid) return res.oaid;
            if (res.deviceId) return res.deviceId;
            if (res.data && res.data.oaid) return res.data.oaid;
            return "";
        }

        function requestDeviceId() {
            if (typeof qgApi.getDeviceId !== "function") {
                console.info("[honor_bridge] qg.getDeviceId not available");
                sendOaidToUnity("");
                return;
            }

            qgApi.getDeviceId({
                success: function (res) {
                    console.info("[honor_bridge] qg.getDeviceId success: " + JSON.stringify(res));
                    sendOaidToUnity(extractOaid(res));
                    console.log("success");
                },
                fail: function (err) {
                    console.info("[honor_bridge] qg.getDeviceId fail: " + JSON.stringify(err));
                    sendOaidToUnity("");
                },
                complete: function () {
                    console.log("complete");
                }
            });
        }

        requestDeviceId();
    },
});
