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

    }) // todo
    unity.handlePlayerAuth(json)
  })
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
        
        console.log(`OnInterstitialClosed: ${wasShown}`)
      },
      onOpen: () => {
        console.log("OnInterstitialOpen")
      },
      onError: (error) => {
        console.log("OnInterstitialError", error)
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
        console.log("OnRewardedAdError", error)
      }
    }
  });
}

async function getLeaderboardEntries(tableName) {
  //HandleLeaderboardEntriesFetch(json)
}

async function getPlayerScore(tableName) {
  // HandlePlayerScoreFetch(json)
  try {
    const lb = await window.ysdk.getLeaderboards()
    const result = await lb.getLeaderboardPlayerEntry(tableName)
    const o = {
      score: result.score,
      name: result.player.publicName,
      avatar: result.player.getAvatarSrc(),
      uniqueID: result.uniqueID
    }
    return o; // todo
  }
  catch(err) {
    if (err.code === 'LEADERBOARD_PLAYER_NOT_PRESENT') {
      // Срабатывает, если у игрока нет записи в соревновательной таблице
      await setLeaderboardScore(tableName, 0)
      const result = await getPlayerScore()
      return result
    }
  }
}

async function setLeaderboardScore(tableName, score) {
  
}

async function overridePlayerScore(tableName, score) {
  const lb = await window.ysdk.getLeaderboards()
  lb.setLeaderboardScore(tableName, score)
}
