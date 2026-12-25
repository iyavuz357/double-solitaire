using UnityEngine;

namespace DoubleSolitaire.Visual
{
    /// <summary>
    /// Ortografik kamerayı, ekran en-boy oranı ne olursa olsun (dikey telefon, tablet, geniş
    /// editör penceresi) tüm tahta içeriğinin sığacağı şekilde otomatik boyutlandırır ve
    /// ortalar. Sabit bir orthographic size kullanmak farklı cihazlarda tahtayı kırpıyordu.
    /// Ayrıca, atanmışsa, masa arka planını her zaman görünen alanı tam kaplayacak şekilde
    /// ölçekler (Unity'nin düz mavi kamera rengi yerine).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFitter : MonoBehaviour
    {
        [SerializeField] private Vector2 contentSize = new Vector2(9f, 12.5f);
        [SerializeField] private Vector2 contentCenter = new Vector2(0.4f, 2f);
        [SerializeField] private Sprite tableBackground;
        [SerializeField] private int backgroundSortingOrder = -1000;

        private Camera _camera;
        private SpriteRenderer _backgroundRenderer;
        private int _lastScreenWidth;
        private int _lastScreenHeight;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _camera.orthographic = true;

            if (tableBackground != null)
            {
                var go = new GameObject("TableBackground");
                _backgroundRenderer = go.AddComponent<SpriteRenderer>();
                _backgroundRenderer.sprite = tableBackground;
                _backgroundRenderer.sortingOrder = backgroundSortingOrder;
            }

            Fit();
        }

        private void Update()
        {
            if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
                Fit();
        }

        private void Fit()
        {
            _lastScreenWidth = Screen.width;
            _lastScreenHeight = Screen.height;

            float screenAspect = (float)Screen.width / Screen.height;
            float contentAspect = contentSize.x / contentSize.y;

            _camera.orthographicSize = screenAspect >= contentAspect
                ? contentSize.y / 2f
                : (contentSize.x / 2f) / screenAspect;

            var position = transform.position;
            transform.position = new Vector3(contentCenter.x, contentCenter.y, position.z);

            if (_backgroundRenderer != null)
                FitBackground(screenAspect);
        }

        private void FitBackground(float screenAspect)
        {
            float visibleHeight = _camera.orthographicSize * 2f;
            float visibleWidth = visibleHeight * screenAspect;

            _backgroundRenderer.transform.position = new Vector3(contentCenter.x, contentCenter.y, 0f);

            Vector2 spriteSize = _backgroundRenderer.sprite.bounds.size;
            if (spriteSize.x > 0f && spriteSize.y > 0f)
            {
                _backgroundRenderer.transform.localScale = new Vector3(
                    visibleWidth / spriteSize.x,
                    visibleHeight / spriteSize.y,
                    1f);
            }
        }
    }
}
