using System.Collections.Generic;
using UnityEngine;

public class ProceduralAudioManager : MonoBehaviour
{
    public static ProceduralAudioManager Instance { get; private set; }

    private readonly Dictionary<string, AudioClip> clipCache = new Dictionary<string, AudioClip>();

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0.18f;
    }

    public static void EnsureExists()
    {
        if (Instance != null)
        {
            return;
        }

        GameObject audioObject = new GameObject("ProceduralAudio");
        audioObject.AddComponent<ProceduralAudioManager>();
    }

    public void PlaySlash(int comboStep)
    {
        float baseFrequency = comboStep >= 3 ? 420f : comboStep == 2 ? 360f : 320f;
        PlayOneShot($"slash_{comboStep}", () => CreateSliceClip(baseFrequency, 0.09f, 0.16f + comboStep * 0.04f), 0.7f);
    }

    public void PlayDash()
    {
        PlayOneShot("dash", () => CreateNoiseSweepClip(0.14f, 0.22f, 0.02f), 0.9f);
    }

    public void PlayJump()
    {
        PlayOneShot("jump", () => CreateDualToneClip(280f, 420f, 0.1f), 0.35f);
    }

    public void PlayCoin()
    {
        PlayOneShot("coin", () => CreateDualToneClip(880f, 1320f, 0.11f), 0.65f);
    }

    public void PlayHeal()
    {
        PlayOneShot("heal", () => CreateDualToneClip(520f, 780f, 0.18f), 0.6f);
    }

    public void PlayPlayerHit()
    {
        PlayOneShot("player_hit", () => CreateNoiseSweepClip(0.12f, 0.12f, 0.05f), 0.7f);
    }

    public void PlayEnemyHit()
    {
        PlayOneShot("enemy_hit", () => CreateNoiseSweepClip(0.08f, 0.08f, 0.03f), 0.5f);
    }

    public void PlayEnemyDefeat(bool boss)
    {
        PlayOneShot(boss ? "boss_down" : "enemy_down", () => boss ? CreateDualToneClip(220f, 140f, 0.32f) : CreateDualToneClip(200f, 120f, 0.18f), boss ? 0.95f : 0.55f);
    }

    public void PlayProjectile()
    {
        PlayOneShot("projectile", () => CreateSliceClip(510f, 0.1f, 0.08f), 0.45f);
    }

    public void PlayPortal()
    {
        PlayOneShot("portal", () => CreateDualToneClip(620f, 980f, 0.28f), 0.75f);
    }

    private void PlayOneShot(string key, System.Func<AudioClip> clipFactory, float volumeScale)
    {
        if (audioSource == null)
        {
            return;
        }

        if (!clipCache.TryGetValue(key, out AudioClip clip) || clip == null)
        {
            clip = clipFactory();
            clipCache[key] = clip;
        }

        audioSource.PlayOneShot(clip, volumeScale);
    }

    private AudioClip CreateSliceClip(float frequency, float duration, float vibrato)
    {
        int sampleRate = 22050;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float envelope = Mathf.Exp(-12f * t / duration);
            float wave = Mathf.Sin(2f * Mathf.PI * (frequency + Mathf.Sin(t * 80f) * frequency * vibrato) * t);
            samples[i] = wave * envelope * 0.55f;
        }

        return BuildClip("slice", samples, sampleRate);
    }

    private AudioClip CreateDualToneClip(float startFrequency, float endFrequency, float duration)
    {
        int sampleRate = 22050;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float lerp = t / duration;
            float frequency = Mathf.Lerp(startFrequency, endFrequency, lerp);
            float envelope = Mathf.Sin(Mathf.Clamp01(lerp) * Mathf.PI);
            float wave = Mathf.Sin(2f * Mathf.PI * frequency * t) + Mathf.Sin(2f * Mathf.PI * frequency * 2f * t) * 0.25f;
            samples[i] = wave * envelope * 0.35f;
        }

        return BuildClip("dual", samples, sampleRate);
    }

    private AudioClip CreateNoiseSweepClip(float duration, float toneBlend, float rumble)
    {
        int sampleRate = 22050;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float lerp = t / duration;
            float envelope = Mathf.Exp(-8f * lerp);
            float noise = (Mathf.PerlinNoise(t * 80f, 0f) * 2f - 1f) * (1f - toneBlend);
            float tone = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(160f, 70f, lerp) * t) * toneBlend;
            float lowRumble = Mathf.Sin(2f * Mathf.PI * 45f * t) * rumble;
            samples[i] = (noise + tone + lowRumble) * envelope * 0.5f;
        }

        return BuildClip("noise", samples, sampleRate);
    }

    private AudioClip BuildClip(string prefix, float[] samples, int sampleRate)
    {
        AudioClip clip = AudioClip.Create($"{prefix}_{samples.Length}", samples.Length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
