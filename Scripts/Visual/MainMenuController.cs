using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace DoubleSolitaire.Visual
{
    /// <summary>
    /// Ana menü: Oyna / Nasıl Oynanır / Çıkış. Oyun, "Oyna"ya basılana kadar hiç kurulmaz
    /// (GameController.BeginGame çağrılmadığı sürece kart/tahta nesneleri hiç oluşmaz) —
    /// bu yüzden menü gösterilirken ayrıca bir şeyi gizlememiz gerekmiyor.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private GameController gameController;

        private static readonly Color PanelColor = new Color(0.04f, 0.16f, 0.09f, 0.93f);
        private static readonly Color ButtonColor = new Color(0.86f, 0.70f, 0.32f); // sıcak altın
        private static readonly Color ButtonPressedColor = new Color(0.73f, 0.58f, 0.24f);
        private static readonly Color ButtonTextColor = new Color(0.14f, 0.09f, 0.02f);
        private static readonly Color TitleColor = new Color(0.93f, 0.82f, 0.55f); // soluk altın

        private const string HowToPlayText =
            "- Her oyuncunun kendi 52 kartlık destesi, 7 sütunluk masası ve 4 toplama alanı vardır.\n" +
            "- Destenin üstündeki kart yığınına (stock) dokun: tek kart çekilir. Deste bitince " +
            "tekrar dokunarak açık kartları (waste) geri karıştırırsın.\n" +
            "- Toplama alanları sabit takım yuvalarıdır (♥ ♦ ♣ ♠); her yuvaya o takım A'dan K'ye sırayla girer.\n" +
            "- Masada kartlar renk değişimli ve azalan sırayla dizilir (ör. kırmızı 7 üzerine siyah 6).\n" +
            "- Bir karta dokunursan otomatik en uygun yere gider; sürükleyip bırakarak da istediğin " +
            "yere taşıyabilirsin.\n" +
            "- Yetenek kartları (bomba/kalkan) destenin içine karışır, çekilince elinde bekler; " +
            "bir toplama alanına sürükleyip takabilirsin.\n" +
            "- Üstte rakibinin toplama alanları görünür ama kaç kart biriktirdiği gizlidir — " +
            "sadece hangi takımda başladığını görürsün.";

        private GameObject _menuPanel;
        private GameObject _howToPlayPanel;
        private static Sprite _roundedSpriteCache;

        private void Awake()
        {
            EnsureEventSystem();
            BuildUi();
        }

        private static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
                return;

            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            var inputModule = go.AddComponent<InputSystemUIInputModule>();
            // Editor'de bileşeni elle eklersen Unity varsayılan input action'ları otomatik atar;
            // kodla eklerken bunu kendimiz yapmazsak buton tıklamaları hiç çalışmaz.
            inputModule.AssignDefaultActions();
        }

        private void BuildUi()
        {
            var canvasGo = new GameObject("MainMenuCanvas");
            canvasGo.transform.SetParent(transform, worldPositionStays: false);

            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            _menuPanel = BuildMenuPanel(canvasGo.transform);
            _howToPlayPanel = BuildHowToPlayPanel(canvasGo.transform);
            _howToPlayPanel.SetActive(false);
        }

        private GameObject BuildMenuPanel(Transform parent)
        {
            var panel = CreateFullScreenPanel(parent, "MenuPanel", PanelColor);

            // Başlık ekranın üst kenarına göre sabit mesafede duruyor (merkeze göre değil) — bu
            // sayede ekran oranı ne olursa olsun (geniş/kısa pencereler dahil) her zaman görünür
            // kalır.
            CreateTopAnchoredText(panel.transform, "DOUBLE SOLITAIRE", 64, -160f, new Vector2(960f, 140f), TitleColor, FontStyle.Bold);

            CreateButton(panel.transform, "OYNA", new Vector2(0f, 40f), OnPlayClicked);
            CreateButton(panel.transform, "NASIL OYNANIR", new Vector2(0f, -110f), OnHowToPlayClicked);
            CreateButton(panel.transform, "ÇIKIŞ", new Vector2(0f, -260f), OnQuitClicked);

            return panel;
        }

        private GameObject BuildHowToPlayPanel(Transform parent)
        {
            var panel = CreateFullScreenPanel(parent, "HowToPlayPanel", PanelColor);

            // Başlık, metin ve "Geri" butonu hepsi kendi kenarına (üst/üst/alt) göre konumlanıyor —
            // merkeze göre sabit offset kullanmak, ekran oranı değiştiğinde (ör. geniş/kısa test
            // pencereleri) başlığın metinle çakışmasına veya butonun ekran dışına taşmasına
            // sebep oluyordu.
            CreateTopAnchoredText(panel.transform, "KURALLAR", 48, -70f, new Vector2(960f, 90f), TitleColor, FontStyle.Bold);

            var text = CreateTopAnchoredText(panel.transform, HowToPlayText, 30, -180f, new Vector2(920f, 1300f), Color.white, FontStyle.Normal);
            text.alignment = TextAnchor.UpperCenter;

            CreateBottomAnchoredButton(panel.transform, "GERİ", 80f, OnBackClicked);

            return panel;
        }

        private void OnPlayClicked()
        {
            gameObject.SetActive(false);
            gameController.BeginGame();
        }

        private void OnHowToPlayClicked()
        {
            _menuPanel.SetActive(false);
            _howToPlayPanel.SetActive(true);
        }

        private void OnBackClicked()
        {
            _howToPlayPanel.SetActive(false);
            _menuPanel.SetActive(true);
        }

        private static void OnQuitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static GameObject CreateFullScreenPanel(Transform parent, string name, Color backgroundColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, worldPositionStays: false);

            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = go.AddComponent<Image>();
            image.color = backgroundColor;

            return go;
        }

        /// <summary>Ekranın üst kenarına göre sabit mesafede durur; ekran oranından bağımsız her zaman görünür.</summary>
        private static Text CreateTopAnchoredText(Transform parent, string content, int fontSize, float yFromTop, Vector2 size, Color color, FontStyle style)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, worldPositionStays: false);

            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, yFromTop);
            rect.sizeDelta = size;

            var text = go.AddComponent<Text>();
            text.text = content;
            text.font = ResolveDefaultFont();
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = color;
            text.alignment = TextAnchor.UpperCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.lineSpacing = 1.15f;

            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
            shadow.effectDistance = new Vector2(2f, -2f);

            return text;
        }

        private static void CreateButton(Transform parent, string label, Vector2 anchoredPosition, UnityEngine.Events.UnityAction onClick)
        {
            var button = BuildButtonSkeleton(parent, label, new Vector2(600f, 120f), onClick);
            var rect = button.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
        }

        /// <summary>Alt kenara göre sabit mesafede durur — "Geri" gibi butonların her ekran oranında görünür kalması için.</summary>
        private static void CreateBottomAnchoredButton(Transform parent, string label, float yFromBottom, UnityEngine.Events.UnityAction onClick)
        {
            var button = BuildButtonSkeleton(parent, label, new Vector2(500f, 110f), onClick);
            var rect = button.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, yFromBottom);
        }

        private static GameObject BuildButtonSkeleton(Transform parent, string label, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject($"Button_{label}");
            go.transform.SetParent(parent, worldPositionStays: false);

            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = size;

            var image = go.AddComponent<Image>();
            image.sprite = GetRoundedSprite();
            image.type = Image.Type.Sliced;
            image.color = ButtonColor;

            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = Color.white; // Image.color zaten ButtonColor; çarpan olarak white bırakıyoruz
            colors.highlightedColor = new Color(1.1f, 1.1f, 1.1f);
            colors.pressedColor = ButtonPressedColor;
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.onClick.AddListener(onClick);

            var text = CreateCenteredText(go.transform, label, 40, size);
            text.color = ButtonTextColor;
            text.fontStyle = FontStyle.Bold;

            return go;
        }

        private static Text CreateCenteredText(Transform parent, string content, int fontSize, Vector2 size)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, worldPositionStays: false);

            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;

            var text = go.AddComponent<Text>();
            text.text = content;
            text.font = ResolveDefaultFont();
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            return text;
        }

        /// <summary>
        /// Unity'nin eski yerleşik yuvarlak köşe sprite'ları ("UI/Skin/UISprite.psd" vb.) bu
        /// sürümde kaldırılmış/bulunamıyor — bu yüzden köşeleri kendimiz, kodla, 9-sliced bir
        /// sprite olarak üretiyoruz. Tek seferlik üretilip önbelleğe alınır.
        /// </summary>
        private static Sprite GetRoundedSprite()
        {
            if (_roundedSpriteCache != null)
                return _roundedSpriteCache;

            const int size = 64;
            const float radius = 22f;

            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float alpha = RoundedRectCoverage(x + 0.5f, y + 0.5f, size, size, radius);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();

            float border = radius + 2f;
            _roundedSpriteCache = Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(border, border, border, border));

            return _roundedSpriteCache;
        }

        /// <summary>1 = tamamen içeride, 0 = tamamen dışarıda, aradaki ~1px yumuşak geçiş (anti-alias).</summary>
        private static float RoundedRectCoverage(float px, float py, float w, float h, float r)
        {
            float dx = Mathf.Max(Mathf.Abs(px - w * 0.5f) - (w * 0.5f - r), 0f);
            float dy = Mathf.Max(Mathf.Abs(py - h * 0.5f) - (h * 0.5f - r), 0f);
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            return Mathf.Clamp01(r - dist + 0.5f);
        }

        private static Font ResolveDefaultFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return font != null ? font : Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
    }
}
