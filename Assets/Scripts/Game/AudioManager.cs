using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    [System.Serializable]
    public class SceneTrack
    {
        public string sceneName;
        public AudioClip musicClip;
    }

    [System.Serializable]
    public class FightTrack
    {
        public int fightNumber;
        public AudioClip music;
    }

    public List<SceneTrack> sceneTracks;
    public List<FightTrack> fightTracks;
    public AudioClip defaultMusic;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private float fadeDuration = 1f;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioClip clip = GetDynamicTrack(scene.name);
        if(clip == null) { musicSource.Stop(); }
        if (musicSource.clip != clip) ChangeMusic(clip);
    }

    private AudioClip GetDynamicTrack(string sceneName)
    {
        if (sceneName == "Encounter")
        {
            int fight = GameObject.Find("SaveManager").GetComponent<SaveManager>().currentFight;
            foreach (var f in fightTracks)
                if (f.fightNumber == fight)
                    return f.music;
        }

        foreach (var t in sceneTracks)
            if (t.sceneName == sceneName)
                return t.musicClip;

        return defaultMusic;
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        sfxSource.pitch = Random.Range(0.8f, 1.2f);
        sfxSource.PlayOneShot(clip, volume);
    }

    public void ChangeMusic(AudioClip newClip)
    {
        StopAllCoroutines();
        StartCoroutine(FadeMusicRoutine(newClip));
    }

    private IEnumerator FadeMusicRoutine(AudioClip newClip)
    {
        if (musicSource.isPlaying)
            while (musicSource.volume > 0)
            {
                musicSource.volume -= Time.deltaTime / fadeDuration;
                yield return null;
            }

        musicSource.Stop();
        musicSource.clip = newClip;

        if (newClip == null) yield break;

        musicSource.Play();

        while (musicSource.volume < 1f)
        {
            musicSource.volume += Time.deltaTime / fadeDuration;
            yield return null;
        }

        musicSource.volume = 1f;
    }
}