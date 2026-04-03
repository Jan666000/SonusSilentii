using UnityEngine;
using UnityEngine.Video;

public class SyncVideo : MonoBehaviour
{
    Cutscene cutscene;

    public VideoPlayer videoPlayer;
    public AudioSource audioSource;

    private void Awake()
    {
        cutscene = GetComponent<Cutscene>();
    }
    void Start()
    {
        videoPlayer.playOnAwake = false;
        audioSource.playOnAwake = false;

        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.Prepare();
    }

    void OnPrepared(VideoPlayer vp)
    {
        videoPlayer.playbackSpeed = 0f;

        videoPlayer.Play();
        audioSource.Play();

        cutscene.isPlaying = true;
        videoPlayer.playbackSpeed = 1f;
    }
}