
const someData = {
  isAuthorized: false
}

const unity = {
  sdkBridgeName: "[Yandex SDK]",
  instance: unityInstance,
  send(message, data) {
    if (data) {
      this.instance.SendMessage(this.sdkBridgeName, message, data)
    }
    else {
      this.instance.SendMessage(this.sdkBridgeName, message)
    }
  },
  handleInterstitialClosed() {
    this.send("OnInterstitialClosed")
  },
  handleInterstitialOpen() {
    this.send("OnInterstitialOpen")
  },
  handleInterstitialError() {
    this.send("OnInterstitialError")
  },
  handleRewardedOpened(id) {
    this.send("OnRewardedAdOpened", id)
  },
  handleRewardedWatched(id) {
    this.send("OnRewardedAdWatched", id)
  },
  handleRewardedClosed(id) {
    this.send("OnRewardedAdClosed", id)
  },
  handleRewardedError(id) {
    this.send("OnRewardedAdError", id)
  },
  handlePlayerAuth(json) {
    this.send("HandlePlayerAuth", json)
  },
  handlePlayerScoreFetch(json) {
    this.send("HandlePlayerScoreFetch", json)
  },
  handleLeadeboardEntriesFetch(json) {
    this.send("HandleLeaderboardEntriesFetch", json)
  }
}

YaGames.init({
  adv: {
    onAdvClose: wasShown => {
      console.log(`adv closed! ${wasShown}`)
    }
  }
}).then(ysdk => {
  window.ysdk = ysdk;
  console.log("SDK initialized")
  showInterstitialAdv()
})

function _initPlayer() {
  return window.ysdk.getPlayer().then(player => {
    const json = JSON.stringify({
      name: player.getName(),
      uniqueId: player.getUniqueID(),
      avatar: player.getPhoto("medium")
    })
    unity.handlePlayerAuth(json)
  })
}

async function authPlayerSilently() {
  try {
    await _initPlayer()
  }
  catch(error) {
    console.log("silent auth")
    console.log(error)
  }
}

function authPlayer() {
  // HandlePlayerAuth(json)
  _initPlayer().catch(() => {
    ysdk.auth.openAuthDialog().then(() => {
      // Игрок не авторизован, выбрасывает исключение USER_NOT_AUTHORIZED.
      _initPlayer()
    }).catch(() => {
      // Игрок не авторизован.
    })
  })
}

function showInterstitialAdv() {
  window.ysdk.adv.showFullscreenAdv({
    callbacks: {
      onClose: (wasShown) => {
        unity.handleInterstitialClosed()
        console.log(`OnInterstitialClosed: ${wasShown}`)
      },
      onOpen: () => {
        unity.handleInterstitialOpen()
        console.log("OnInterstitialOpen")
      },
      onError: (error) => {
        unity.handleInterstitialError()
        console.log("OnInterstitialError")
        console.log(error)
      }
    }
  })
}

function showRewardedAdv(id) {
  window.ysdk.adv.showRewardedVideo({
    callbacks: {
      onOpen: () => {
        unity.handleRewardedOpened(id)
        console.log(`OnRewardedAdOpened: ${id}`)
      },
      onRewarded: () => {
        unity.handleRewardedWatched(id)
        console.log(`OnRewardedAdWatched: ${id}`)
      },
      onClose: () => {
        unity.handleRewardedClosed(id)
        console.log(`OnRewardedAdClosed: ${id}`)
      }, 
      onError: (error) => {
        unity.handleInterstitialError(id)
        console.log("OnRewardedAdError")
        console.log(error)
      }
    }
  });
}

async function getLeaderboardEntries(tableName) {
  // PopulateLeaderboardEntries(tableName) -> HandleLeaderboardEntriesFetch(json)
  try {
    const lb = await window.ysdk.getLeaderboards()
    const result = await lb.getLeaderboardEntries(tableName, {
      includeUser: someData.isAuthorized, // include user only if authorized
      quantityTop: 20,
      quantityAround: 1,
    })
  
    const entries = result.entries.map(entry => {
      //
      return {
        score: entry.score,
        name: entry.player.publicName,
        uniqueId: entry.player.uniqueID
      }
    })
    const json = JSON.stringify({
      tableName,
      entries
    })
    unity.handleLeadeboardEntriesFetch(json)
  }
  catch(error) {
    console.log("getLeaderboardEntries")
    console.log(error)
  }
}

async function getPlayerScore(tableName) {

  if (!someData.isAuthorized) {
    return
  }

  // PopulatePlayerScore(tableName) -> HandlePlayerScoreFetch(json)
  try {
    const lb = await window.ysdk.getLeaderboards()
    const result = await lb.getLeaderboardPlayerEntry(tableName)
    const o = {
      name: result.player.publicName,
      score: result.score,
      uniqueId: result.uniqueID
    }
    unity.handlePlayerScoreFetch(JSON.stringify(o))
  }
  catch(err) {
    if (err.code === 'LEADERBOARD_PLAYER_NOT_PRESENT') {
      // Срабатывает, если у игрока нет записи в соревновательной таблице
      await overridePlayerScore(tableName, 0)
      await getPlayerScore()
    }
  }
}

async function setLeaderboardScore(tableName, score) {
  try {
    const lb = await window.ysdk.getLeaderboards()
    const { score: currentScore } = await lb.getLeaderboardPlayerEntry(tableName)
    if (score > currentScore) {
      lb.setLeaderboardScore(tableName, score)
    }
  }
  catch(err) {
    if (err.code === 'LEADERBOARD_PLAYER_NOT_PRESENT') {
      console.log("setLeaderboardScore", err.code)
    }
  }
}

async function overridePlayerScore(tableName, score) {
  const lb = await window.ysdk.getLeaderboards()
  lb.setLeaderboardScore(tableName, score)
}
