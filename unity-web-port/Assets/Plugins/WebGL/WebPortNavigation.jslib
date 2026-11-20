mergeInto(LibraryManager.library, {
  UKWeb_NavigateSameTab: function (urlPtr) {
    var url = UTF8ToString(urlPtr);
    var navigated = false;
    function prepareNav() {
      try {
        if (typeof window !== "undefined" && typeof window.__ultrakillPrepareNavigation === "function") {
          window.__ultrakillPrepareNavigation();
        }
      } catch (e) {}
    }
    function go() {
      if (navigated) return;
      navigated = true;
      prepareNav();
      window.location.assign(url);
    }
    prepareNav();
    try {
      if (typeof FS !== "undefined" && typeof FS.syncfs === "function") {
        setTimeout(go, 1200);
        FS.syncfs(false, function () {
          go();
        });
        return;
      }
    } catch (e) {}
    go();
  },
  UKWeb_ParityResult: function (jsonPtr) {
    var json = UTF8ToString(jsonPtr);
    try {
      if (typeof window !== "undefined" && typeof window.__ultrakillParityOnResult === "function") {
        window.__ultrakillParityOnResult(json);
      }
    } catch (e) {}
  }
});
