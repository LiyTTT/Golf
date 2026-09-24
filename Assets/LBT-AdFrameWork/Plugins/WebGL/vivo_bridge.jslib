mergeInto(LibraryManager.library, {
    VIVO_GetEnterOptionsSync: function () {
        if (typeof qg !== 'undefined' && typeof qg.getEnterOptionsSync === 'function') {
            console.info("function == typeof qg.getEnterOptionsSync");
            var opt = qg.getEnterOptionsSync();
            var optStr = JSON.stringify(opt);
            console.info("qg.getEnterOptionsSync success: " + optStr);
            return allocate(intArrayFromString(optStr), 'i8', ALLOC_NORMAL);
        } else {
            console.info("function != typeof qg.getEnterOptionsSync");
            return allocate(intArrayFromString(""), 'i8', ALLOC_NORMAL);
        }
    }
});