using UnityEngine;

namespace MiningClicker
{
    public class ProceduralAudioPlayer : MonoBehaviour
    {
        private AudioSource _source;
        private AudioClip _hitClip;
        private AudioClip _breakClip;
        private AudioClip _missClip;
        private AudioClip _upgradeClip;

        private void Awake()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;

            _hitClip = CreateToneClip("HitSFX", 420f, 180f, 0.06f, 0.45f, true);
            _breakClip = CreateToneClip("BreakSFX", 580f, 920f, 0.14f, 0.6f, false);
            _missClip = CreateToneClip("MissSFX", 160f, 90f, 0.05f, 0.25f, false);
            _upgradeClip = CreateToneClip("UpgradeSFX", 520f, 1040f, 0.18f, 0.5f, false);
        }

        public void PlayHit(float pitchMultiplier = 1f)
        {
            PlayClip(_hitClip, pitchMultiplier * Random.Range(0.95f, 1.08f));
        }

        public void PlayBreak(float pitchMultiplier = 1f)
        {
            PlayClip(_breakClip, Mathf.Clamp(pitchMultiplier, 0.9f, 1.5f));
        }

        public void PlayMiss()
        {
            PlayClip(_missClip, Random.Range(0.9f, 1.1f));
        }

        public void PlayUpgrade()
        {
            PlayClip(_upgradeClip, 1f);
        }

        private void PlayClip(AudioClip clip, float pitch)
        {
            if (_source == null || clip == null) return;
            _source.pitch = pitch;
            _source.PlayOneShot(clip);
        }

        private static AudioClip CreateToneClip(string name, float startFreq, float endFreq, float duration, float volume, bool addNoise)
        {
            int sampleRate = 44100;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];

            float phase = 0f;
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float envelope = Mathf.Pow(1f - t, 1.8f);
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += (2f * Mathf.PI * freq) / sampleRate;

                float wave = Mathf.Sin(phase);
                if (addNoise)
                {
                    wave = Mathf.Lerp(wave, Random.Range(-1f, 1f), 0.35f * (1f - t));
                }
                samples[i] = wave * envelope * volume;
            }

            AudioClip clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
