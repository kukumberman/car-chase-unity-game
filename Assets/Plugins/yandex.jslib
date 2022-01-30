mergeInto(LibraryManager.library, {
  AuthPlayerPopupEx: function () {
    authPlayer()
  },
  AuthPlayerSilentEx: function() {
  	authPlayerSilently()
  },
  ShowInterstitialAdvEx: function () {
    showInterstitialAdv()
  },
  ShowRewardedAdvEx: function(id) {
    id = Pointer_stringify(id)
    showRewardedAdv(id)
  },
  GetLeaderboardEntriesEx: function (tableName) {
    tableName = Pointer_stringify(tableName)
    getLeaderboardEntries(tableName)
  },
  GetPlayerScoreEx: function (tableName) {
    tableName = Pointer_stringify(tableName)
    getPlayerScore(tableName)
  },
  SetLeaderboardScoreEx: function (tableName, score) {
    tableName = Pointer_stringify(tableName)
    setLeaderboardScore(tableName, score)
  },
  OverridePlayerScoreEx: function (tableName, score) {
    tableName = Pointer_stringify(tableName)
    overridePlayerScore(tableName, score)
  },
})