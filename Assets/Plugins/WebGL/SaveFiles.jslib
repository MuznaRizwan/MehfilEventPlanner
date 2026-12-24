// In a browser, files are kept in memory until they are copied to the browser's storage.
// BestPlanStore calls this after saving, so the save file is still there after a reload.
mergeInto(LibraryManager.library, {
    SyncSaveFiles: function () {
        FS.syncfs(false, function (error) {
            if (error) console.warn("The save file could not be stored: " + error);
        });
    }
});
