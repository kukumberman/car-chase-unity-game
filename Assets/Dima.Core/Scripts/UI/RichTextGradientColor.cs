using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine;
using Text = TMPro.TMP_Text;

public sealed class RichTextGradientColor : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private float _speed;
    [SerializeField] private float _updateCountPerSecond;
    [SerializeField] private string _linkId;

    private float _progress01;

    private IEnumerator Start()
    {
        while (true)
        {
            var color = Color.HSVToRGB(_progress01, 1, 1);

            if (TryReplaceColor(_linkId, _text.text, color, out var result))
            {
                _text.text = result;
            }

            yield return new WaitForSeconds(1f / _updateCountPerSecond);
        }
    }

    private void Update()
    {
        _progress01 += _speed * Time.deltaTime;

        if (_progress01 >= 1)
        {
            _progress01 -= 1;
        }
    }

    public static bool TryReplaceColor(string linkId, string text, Color color, out string result)
    {
        result = "";

        var regExp = new Regex($"(<link=\"{linkId}\">)(.+?)(<\\/link>)");
        if (!regExp.IsMatch(text))
        {
            return false;
        }

        var match = regExp.Match(text);
        var colorTag = match.Groups[2].Value;

        var hexColor = ColorUtility.ToHtmlStringRGB(color);
        result = text.Replace(colorTag, $"<color=#{hexColor}>");
        return true;
    }
}
