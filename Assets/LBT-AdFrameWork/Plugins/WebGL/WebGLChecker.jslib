mergeInto(LibraryManager.library, {
    LBT_CanCreateTikTokInterstitial: function() {
        // The bundled SDK's static capability table omits this API. Probe the
        // same host object used by its actual interstitial implementation.
        return typeof tt !== 'undefined' && tt && typeof tt.createInterstitialAd === 'function' ? 1 : 0;
    },
    FreeMem: function(ptr) {
        _free(ptr);
    },
    GetPlatformString: function() {
        var ua = navigator.userAgent || "";
        var platform = "browser";

        if (ua.indexOf("MiniGame") > -1 && ua.indexOf("MicroMessenger") > -1) {
            platform = "wechat";
        }
        else if (ua.indexOf("toutiaomicrogame") > -1) {
            platform = "douyin";
        }
        else if (ua.indexOf("quickgame") > -1) {
            platform = "kuaishou";
        }
        else if (ua.indexOf("vivo") > -1) {
            platform = "vivo";
        }
        else if (ua.indexOf("MiniGame") > -1) {
            platform = "minigame";
        }else{
            platform = ua;
        }
       
        console.log("Detected platform: " + ua);

        var size = lengthBytesUTF8(platform) + 1;
        var buffer = _malloc(size);
        stringToUTF8(platform, buffer, size);
        return buffer;
    }
});
