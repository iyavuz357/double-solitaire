using UnityEngine;

namespace DoubleSolitaire.Visual
{
    /// <summary>Basit tıklama/hamle ses geri bildirimi (uVegas'ın hazır UI ses efektleriyle).</summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class AudioFeedback : MonoBehaviour
    {
        [SerializeField] private AudioClip drawClip;
        [SerializeField] private AudioClip moveClip;
        [SerializeField] private AudioClip invalidClip;

        private AudioSource _source;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _source.playOnAwake = false;
        }

        public void PlayDraw() => PlayOneShot(drawClip);
        public void PlayMove() => PlayOneShot(moveClip);
        public void PlayInvalid() => PlayOneShot(invalidClip);

        private void PlayOneShot(AudioClip clip)
        {
            if (clip != null)
                _source.PlayOneShot(clip);
        }
    }
}
