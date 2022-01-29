mergeInto(LibraryManager.library, {
  IntegrityCheckEx: function () {
    var allowed = [
      "app-181670.games.s3.yandex.net",
      "127.0.0.1:5500",
      "localhost:5500",
    ]
    return allowed.includes(window.location.host)
  },
})
