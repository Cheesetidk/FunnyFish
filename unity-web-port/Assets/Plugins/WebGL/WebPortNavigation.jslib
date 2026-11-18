mergeInto(LibraryManager.library, {
  UKWeb_NavigateSameTab: function (urlPtr) {
    var url = UTF8ToString(urlPtr);
    var navigated = false;
    function go() {
      if (navigated) return;
      navigated = true;
      window.location.assign(url);
    }
    try {
      if (typeof FS !== "undefined" && typeof FS.syncfs === "function") {
        setTimeout(go, 400);
        FS.syncfs(false, function () {
          go();
        });
        return;
      }
    } catch (e) {}
    go();
  }
});
