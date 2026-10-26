mergeInto(LibraryManager.library, {
    FreeMem: function(ptr) {
        _free(ptr);
    },
    GetPlatformString: function() {
        var ua = navigator.userAgent || "";
        // Default browser; override only for known mini-game hosts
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
        }

        console.log("Detected platform: " + platform + ", ua: " + ua);

        var buffer = _malloc(platform.length + 1);
        writeStringToMemory(platform, buffer);
        return buffer;
    }
});
