using System;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public sealed class TMP_TextClickHandler : MonoBehaviour, IPointerClickHandler
{
    public event Action<TMP_LinkInfo> OnLinkPressed;

    private TMP_Text _text;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        var linkIndex = TMP_TextUtilities.FindIntersectingLink(_text, eventData.pressPosition, eventData.pressEventCamera);

        if (linkIndex != -1)
        {
            var linkInfo = _text.textInfo.linkInfo[linkIndex];
            OnLinkPressed.SafeInvoke(linkInfo);
            TryOpenURL(linkInfo);
        }
    }

    private void TryOpenURL(TMP_LinkInfo linkInfo)
    {
        var id = linkInfo.GetLinkID();

        const string valueToFind = "url=";
        var index = id.IndexOf(valueToFind);

        if (index != -1)
        {
            var url = id.Substring(index + valueToFind.Length);
            Application.OpenURL(url);
        }
    }
}
