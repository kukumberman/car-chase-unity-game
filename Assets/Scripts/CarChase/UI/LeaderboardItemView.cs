using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace CarChase.UI
{
    public sealed class LeaderboardItemModel : Observable
    {
        public int Index;
        public string Name;
        public int Score;
    }
    
    public sealed class LeaderboardItemView : BehaviourWithModel<LeaderboardItemModel>
    {
        [SerializeField] private Image _imgPlace;
        [SerializeField] private Text _txtPlace;

        [Space]
        [SerializeField] private Text _txtName;
        [SerializeField] private Text _txtScore;

        [Space]
        [SerializeField] private Sprite[] _spritesForPlace;

        protected override void OnModelChanged(LeaderboardItemModel model)
        {
            var showSprite = model.Index < _spritesForPlace.Length;

            _imgPlace.gameObject.SetActive(showSprite);
            _txtPlace.gameObject.SetActive(!showSprite);

            _txtPlace.text = $"{model.Index + 1}";

            if (showSprite)
            {
                _imgPlace.sprite = _spritesForPlace[model.Index];
            }

            _txtName.text = model.Name;
            _txtScore.text = $"{model.Score}";
        }
    }
}
