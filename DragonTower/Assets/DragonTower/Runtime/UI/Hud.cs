using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DragonTower
{
    /// uGUI HUD: üst hap (sayaç + tehlike barı), tutorial bannerı, dokunma eli, makara sayıları, retry, end card.
    /// Görseller prosedürel (UiSprites). Font Resources'tan: Playworks'te GetBuiltinResource uygulanmamış.
    public sealed class Hud
    {
        public const int LabelPool = 12;
        const float BarInner = 300f;
        const float BarInset = 14f;
        const float BarFillH = 44f;

        sealed class LabelItem
        {
            public RectTransform Rect;
            public Text Text;
        }

        public GameObject Root { get; private set; }
        public float DangerFill { get; private set; }
        public bool HandVisible { get { return hand.gameObject.activeSelf; } }
        public bool BannerVisible { get { return bannerRoot.activeSelf; } }
        public bool RetryVisible { get { return retry.activeSelf; } }
        public bool EndCardVisible { get { return endCard.activeSelf; } }
        public string TimerText { get { return timer.text; } }
        public Vector2 HandPoint { get { return handPoint; } }

        readonly Camera worldCamera;
        readonly Font font;
        readonly CanvasScaler scaler;
        readonly RectTransform safe;
        readonly Text timer, banner;
        readonly RectTransform barFill;
        readonly Image barFillImage;
        readonly GameObject bannerRoot, retry, endCard;
        readonly RectTransform hand;
        readonly List<LabelItem> labels = new List<LabelItem>(LabelPool);
        // Kurulumda saklanır: Playworks'te transform.Find düz Transform döndürüyor, RectTransform cast'i patlıyor.
        Button retryButton, ctaButton;
        RectTransform retryRect, ctaRect, endPanel;
        Text endSubtitle;
        Rect lastSafe;
        int lastScreenW, lastScreenH, labelsUsed;
        Vector2 handPoint;
        float handTime;

        public Hud(Camera camera)
        {
            worldCamera = camera;
            font = Resources.Load<Font>("Fonts/Fredoka-Bold");
            EnsureEventSystem();

            Root = Objects.Create("hud");
            var canvas = Root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            scaler = Root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            // Playworks'te koddan eklenen Canvas'ın referencePixelsPerUnit'i 0 kalıyor: 9-slice kenarları çöker.
            scaler.referencePixelsPerUnit = 100f;
            canvas.referencePixelsPerUnit = 100f;
            ApplyOrientation();
            Root.AddComponent<GraphicRaycaster>();

            safe = NewRect("safe", Root.transform);
            Stretch(safe);

            var pill = Panel("pill", safe, UiSprites.Rounded, Palette.UiCream, new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(760f, 130f));
            var timerBox = NewRect("timer_box", pill);
            timerBox.anchoredPosition = new Vector2(-210f, 0f);
            timerBox.sizeDelta = new Vector2(260f, 120f);
            timer = MakeText("timer", timerBox, "0:45", 88, Palette.UiBrown);
            var bar = Panel("danger_bar", pill, UiSprites.Rounded, new Color(0.35f, 0.22f, 0.24f), new Vector2(0.5f, 0.5f), new Vector2(140f, 0f), new Vector2(BarInner + BarInset * 2f, 72f));
            barFill = Panel("fill", bar, UiSprites.Rounded, Palette.DangerLow, new Vector2(0f, 0.5f), new Vector2(BarInset, 0f), new Vector2(BarInner, BarFillH));
            barFill.pivot = new Vector2(0f, 0.5f);
            barFillImage = barFill.GetComponent<Image>();

            var bannerRect = Panel("banner", safe, UiSprites.Rounded, Palette.UiCream, new Vector2(0.5f, 1f), new Vector2(0f, -300f), new Vector2(760f, 130f));
            bannerRoot = bannerRect.gameObject;
            banner = MakeText("text", bannerRect, "TAP A SPOOL!", 70, Palette.UiBrown);
            bannerRoot.SetActive(false);

            for (int i = 0; i < LabelPool; i++)
            {
                var r = NewRect("spool_label", safe);
                r.sizeDelta = new Vector2(160f, 100f);
                var t = MakeText("text", r, "", 64, Color.white);
                var outline = t.gameObject.AddComponent<Outline>();
                outline.effectDistance = new Vector2(4f, -4f);
                outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
                r.gameObject.SetActive(false);
                labels.Add(new LabelItem { Rect = r, Text = t });
            }

            hand = Panel("hand", safe, UiSprites.Hand, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150f, 188f));
            hand.pivot = new Vector2(0.5f, 0.85f); // parmak ucu işaret edilen noktada
            hand.gameObject.AddComponent<Outline>().effectDistance = new Vector2(3f, -3f);
            hand.GetComponent<Image>().raycastTarget = false;
            hand.gameObject.SetActive(false);

            retry = BuildRetry();
            endCard = BuildEndCard();
            ApplySafeArea();
        }

        public static string FormatTime(float seconds)
        {
            int s = Mathf.Max(0, Mathf.CeilToInt(seconds - 1e-3f));
            return (s / 60) + ":" + (s % 60).ToString("00");
        }

        public void SetTimer(float seconds) { timer.text = FormatTime(seconds); }

        public void SetDanger(float danger)
        {
            DangerFill = Mathf.Clamp01(danger);
            barFill.sizeDelta = new Vector2(Mathf.Max(BarFillH, BarInner * DangerFill), BarFillH);
            barFillImage.color = Color.Lerp(Palette.DangerLow, Palette.DangerHigh, DangerFill);
            barFill.gameObject.SetActive(DangerFill > 0.001f);
        }

        public void ShowBanner(string text) { banner.text = text; bannerRoot.SetActive(true); }
        public void HideBanner() { bannerRoot.SetActive(false); }

        public void ShowHand(Vector2 screen)
        {
            UpdateHand(screen);
            handTime = 0f;
            hand.gameObject.SetActive(true);
        }

        public void UpdateHand(Vector2 screen)
        {
            handPoint = ScreenToLocal(screen);
            hand.anchoredPosition = handPoint;
        }

        public void HideHand() { hand.gameObject.SetActive(false); }

        public void BeginLabels() { labelsUsed = 0; }

        public void AddLabel(Vector3 world, int number)
        {
            if (labelsUsed >= labels.Count) return;
            var item = labels[labelsUsed++];
            item.Text.text = number.ToString();
            item.Rect.anchoredPosition = ScreenToLocal(worldCamera.WorldToScreenPoint(world));
            if (!item.Rect.gameObject.activeSelf) item.Rect.gameObject.SetActive(true);
        }

        public void EndLabels()
        {
            for (int i = labelsUsed; i < labels.Count; i++)
                if (labels[i].Rect.gameObject.activeSelf) labels[i].Rect.gameObject.SetActive(false);
        }

        public int VisibleLabels()
        {
            int n = 0;
            for (int i = 0; i < labels.Count; i++) if (labels[i].Rect.gameObject.activeSelf) n++;
            return n;
        }

        public string LabelText(int i) { return labels[i].Text.text; }
        public Button RetryButton() { return retryButton; }
        public Button CtaButton() { return ctaButton; }
        public string EndSubtitle() { return endSubtitle.text; }

        public void ShowRetry(Action onRetry)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(() => { retry.SetActive(false); onRetry(); });
            retry.SetActive(true);
            Pulse(retryRect);
        }

        public void ShowEndCard(bool won, Action onCta)
        {
            HideHand();
            HideBanner();
            retry.SetActive(false);
            endSubtitle.text = won ? "THE TOWER HOLDS!" : "SO CLOSE!";
            ctaButton.onClick.RemoveAllListeners();
            ctaButton.onClick.AddListener(() => onCta());
            endCard.SetActive(true);
            Tween.Run(0.45f, k => endPanel.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, k), null, Ease.OutBack);
            Pulse(ctaRect);
        }

        public void Tick(float dt)
        {
            if (Screen.width != lastScreenW || Screen.height != lastScreenH) ApplyOrientation();
            if (Screen.safeArea != lastSafe) ApplySafeArea();
            if (!hand.gameObject.activeSelf) return;
            // Dokunma animasyonu: bas (0–0.25), bekle, bırak (0.5–0.75), bekle.
            handTime = (handTime + dt) % 1f;
            float press = handTime < 0.25f ? handTime / 0.25f : (handTime < 0.5f ? 1f : (handTime < 0.75f ? 1f - (handTime - 0.5f) / 0.25f : 0f));
            hand.localScale = Vector3.one * (1f - 0.15f * press);
            hand.anchoredPosition = handPoint + new Vector2(0f, -18f * press);
        }

        void Pulse(RectTransform rect)
        {
            Tween.Run(1.2f, k => { if (rect != null) rect.localScale = Vector3.one * (1f + Mathf.Sin(k * Mathf.PI * 2f) * 0.04f); },
                () => { if (rect != null && rect.gameObject.activeInHierarchy) Pulse(rect); else if (rect != null) rect.localScale = Vector3.one; },
                Ease.Linear);
        }

        GameObject BuildRetry()
        {
            var root = NewRect("retry", safe);
            Stretch(root);
            root.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.45f);
            retryRect = MakeButton(root, "retry_button", "TRY AGAIN", Palette.Yarn[4], Vector2.zero);
            retryButton = retryRect.GetComponent<Button>();
            root.gameObject.SetActive(false);
            return root.gameObject;
        }

        GameObject BuildEndCard()
        {
            var root = NewRect("endcard", safe);
            Stretch(root);
            root.gameObject.AddComponent<Image>().color = new Color(0.05f, 0.03f, 0.15f, 0.6f);
            endPanel = Panel("panel", root, UiSprites.Rounded, Palette.UiCream, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(920f, 980f));
            var titleRect = NewRect("title", endPanel);
            titleRect.anchoredPosition = new Vector2(0f, 270f);
            titleRect.sizeDelta = new Vector2(880f, 220f);
            var title = MakeText("text", titleRect, "DRAGON TOWER", 120, Palette.Dragon);
            title.gameObject.AddComponent<Outline>().effectDistance = new Vector2(6f, -6f);
            var subRect = NewRect("subtitle", endPanel);
            subRect.anchoredPosition = new Vector2(0f, 60f);
            subRect.sizeDelta = new Vector2(880f, 120f);
            endSubtitle = MakeText("text", subRect, "", 70, Palette.UiBrown);
            ctaRect = MakeButton(endPanel, "cta", "PLAY NOW", Palette.Yarn[0], new Vector2(0f, -230f));
            ctaButton = ctaRect.GetComponent<Button>();
            root.gameObject.SetActive(false);
            return root.gameObject;
        }

        RectTransform MakeButton(RectTransform parent, string name, string text, Color color, Vector2 pos)
        {
            var rect = Panel(name, parent, UiSprites.Rounded, color, new Vector2(0.5f, 0.5f), pos, new Vector2(660f, 180f));
            rect.gameObject.AddComponent<Button>().targetGraphic = rect.GetComponent<Image>();
            var label = MakeText("label", rect, text, 84, Color.white);
            label.gameObject.AddComponent<Outline>().effectDistance = new Vector2(3f, -3f);
            return rect;
        }

        /// Dikeyde genişliğe, yatayda yüksekliğe göre ölçekle.
        void ApplyOrientation()
        {
            lastScreenW = Screen.width;
            lastScreenH = Screen.height;
            scaler.matchWidthOrHeight = Screen.width > Screen.height ? 1f : 0f;
        }

        void ApplySafeArea()
        {
            lastSafe = Screen.safeArea;
            if (Screen.width <= 0 || Screen.height <= 0) return;
            safe.anchorMin = new Vector2(lastSafe.xMin / Screen.width, lastSafe.yMin / Screen.height);
            safe.anchorMax = new Vector2(lastSafe.xMax / Screen.width, lastSafe.yMax / Screen.height);
        }

        Vector2 ScreenToLocal(Vector2 screen)
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(safe, screen, null, out local);
            return local;
        }

        static void EnsureEventSystem()
        {
            // Playworks'ün UnityEngine'inde FindFirstObjectByType yok; Unity 6 eskisini obsolete sayar.
#pragma warning disable 0618
            if (UnityEngine.Object.FindObjectOfType<EventSystem>() != null) return;
#pragma warning restore 0618
            var go = Objects.Create("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = Objects.Create(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var r = (RectTransform)go.transform;
            // Playworks'te yeni RectTransform'un varsayılan anchor/pivot'u (0.5, 0.5) değil; açıkça ortala.
            r.anchorMin = new Vector2(0.5f, 0.5f);
            r.anchorMax = new Vector2(0.5f, 0.5f);
            r.pivot = new Vector2(0.5f, 0.5f);
            return r;
        }

        static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
        }

        static RectTransform Panel(string name, Transform parent, Sprite sprite, Color color, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var r = NewRect(name, parent);
            r.anchorMin = anchor;
            r.anchorMax = anchor;
            r.anchoredPosition = pos;
            r.sizeDelta = size;
            var img = r.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.type = sprite.border.sqrMagnitude > 0f ? Image.Type.Sliced : Image.Type.Simple;
            img.color = color;
            return r;
        }

        Text MakeText(string name, Transform parent, string text, int size, Color color)
        {
            var r = NewRect(name, parent);
            Stretch(r);
            var t = r.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontStyle = FontStyle.Normal; // Fredoka-Bold zaten kalın
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.color = color;
            t.text = text;
            t.raycastTarget = false;
            return t;
        }
    }
}
