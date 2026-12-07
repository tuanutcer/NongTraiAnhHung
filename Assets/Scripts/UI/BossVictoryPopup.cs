using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace NongTraiAnhHung.UI
{
    /// <summary>Bảng "Hạ Boss thành công!" - tự dựng bằng code, nằm trong BattlePanel.</summary>
    public class BossVictoryPopup
    {
        private readonly GameObject _root;
        private readonly TMP_Text _title, _body, _nextLabel, _homeLabel;
        private readonly Button _next, _home;
        private readonly RectTransform _homeRt;

        public BossVictoryPopup(Transform parent, TMP_FontAsset font)
        {
            _root = NewRect("BossVictoryPopup", parent, out var rootRt);
            Stretch(rootRt);
            var dim = _root.AddComponent<Image>();
            dim.color = new Color(0, 0, 0, 0.65f);          // chặn bấm xuyên qua

            var box = NewRect("Box", _root.transform, out var boxRt);
            boxRt.sizeDelta = new Vector2(680, 400);
            var boxImg = box.AddComponent<Image>();
            boxImg.color = new Color32(0xFF, 0xF4, 0xD6, 255);
            var ol = box.AddComponent<Outline>();
            ol.effectColor = new Color32(0x5A, 0x3A, 0x22, 255);
            ol.effectDistance = new Vector2(5, -5);

            _title = NewText("Title", box.transform, font, 48, FontStyles.Bold, new Color32(0x3B, 0x24, 0x14, 255), out var tr);
            tr.anchorMin = new Vector2(0, 1); tr.anchorMax = new Vector2(1, 1);
            tr.pivot = new Vector2(0.5f, 1); tr.anchoredPosition = new Vector2(0, -28); tr.sizeDelta = new Vector2(-40, 70);

            _body = NewText("Body", box.transform, font, 30, FontStyles.Normal, new Color32(0x6B, 0x4A, 0x2E, 255), out var br);
            br.anchorMin = new Vector2(0, 0.5f); br.anchorMax = new Vector2(1, 0.5f);
            br.anchoredPosition = new Vector2(0, 20); br.sizeDelta = new Vector2(-60, 120);

            _next = NewButton("NextBtn", box.transform, font, new Color32(0x3E, 0x9B, 0x4A, 255), out var nr, out _nextLabel);
            _home = NewButton("HomeBtn", box.transform, font, new Color32(0xE0, 0x8A, 0x2B, 255), out _homeRt, out _homeLabel);
            _nextLabel.text = "Khu tiếp theo";
            _homeLabel.text = "Về nông trại";
            nr.anchoredPosition = new Vector2(-150, 60);

            _root.SetActive(false);
        }

        public void Show(string title, string body, bool canNext, Action onNext, Action onHome)
        {
            _title.text = title;
            _body.text = body;
            _next.gameObject.SetActive(canNext);
            _homeRt.anchoredPosition = canNext ? new Vector2(150, 60) : new Vector2(0, 60);

            _next.onClick.RemoveAllListeners();
            _home.onClick.RemoveAllListeners();
            _next.onClick.AddListener(() => onNext?.Invoke());
            _home.onClick.AddListener(() => onHome?.Invoke());

            _root.transform.SetAsLastSibling();
            _root.SetActive(true);
        }

        public void Hide() => _root.SetActive(false);

        // ---------- helpers ----------
        private static GameObject NewRect(string name, Transform parent, out RectTransform rt)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            rt = (RectTransform)go.transform;
            return go;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        private static TMP_Text NewText(string name, Transform parent, TMP_FontAsset font, float size,
                                        FontStyles style, Color color, out RectTransform rt)
        {
            var go = NewRect(name, parent, out rt);
            var t = go.AddComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.fontSize = size; t.fontStyle = style; t.color = color;
            t.alignment = TextAlignmentOptions.Center;
            t.raycastTarget = false;
            return t;
        }

        private static Button NewButton(string name, Transform parent, TMP_FontAsset font, Color color,
                                        out RectTransform rt, out TMP_Text label)
        {
            var go = NewRect(name, parent, out rt);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(280, 84);
            var img = go.AddComponent<Image>(); img.color = color;
            var ol = go.AddComponent<Outline>();
            ol.effectColor = new Color32(0x2B, 0x1B, 0x10, 255); ol.effectDistance = new Vector2(3, -3);
            var btn = go.AddComponent<Button>(); btn.targetGraphic = img;

            label = NewText("Label", go.transform, font, 32, FontStyles.Bold, Color.white, out var lr);
            Stretch(lr);
            return btn;
        }
    }
}