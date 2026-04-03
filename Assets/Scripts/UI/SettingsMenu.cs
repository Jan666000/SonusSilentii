using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;
using TMPro;
public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    [SerializeField] private TMP_Dropdown resolutionsDropdown;

    Resolution[] resolutions;

    //Gather Available Resolutions
    private void Start()
    {
        resolutions = Screen.resolutions;

        // Set max resolution and fullscreen
        Resolution maxRes = resolutions[resolutions.Length - 1];

        resolutionsDropdown.ClearOptions();

        List<string> options = new List<string>();
        List<Resolution> filteredResolutions = new List<Resolution>();

        Dictionary<Vector2Int, Resolution> bestResolutions = new Dictionary<Vector2Int, Resolution>();

        foreach (Resolution res in resolutions)
        {
            Vector2Int key = new Vector2Int(res.width, res.height);

            if (!bestResolutions.ContainsKey(key) || res.refreshRateRatio.value > bestResolutions[key].refreshRateRatio.value)
            {
                bestResolutions[key] = res;
            }
        }

        filteredResolutions.AddRange(bestResolutions.Values);
        filteredResolutions.Sort((a, b) => a.width.CompareTo(b.width));

        int currentResolutionIndex = 0;

        for (int i = 0; i < filteredResolutions.Count; i++)
        {
            Resolution res = filteredResolutions[i];
            string option = res.width + " x " + res.height;
            options.Add(option);

            if (res.width == maxRes.width && res.height == maxRes.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionsDropdown.AddOptions(options);
        resolutionsDropdown.value = currentResolutionIndex;
        resolutionsDropdown.RefreshShownValue();

        resolutions = filteredResolutions.ToArray();

        Screen.fullScreen = true;
        Screen.SetResolution(maxRes.width, maxRes.height, true);
    }

    //Volume Sliders
    public void SetMusicVolume(float musicVolume) 
    {
        audioMixer.SetFloat("MusicVolume", musicVolume);
    }

    public void SetSFXVolume(float sfxVolume)
    {
        audioMixer.SetFloat("SFXVolume", sfxVolume);
    }

    public void SetDialogueVolume(float dialogueVolume)
    {
        audioMixer.SetFloat("DialogueVolume", dialogueVolume);
    }

    //Graphics Quality
    public void SetGraphicsQuality(int qualityIndex) 
    {
        QualitySettings.SetQualityLevel(qualityIndex);
    }

    //Fullscreen Mode
    public void SetFullscreen(bool isFullscreen) 
    {
        Screen.fullScreen = isFullscreen;
    }

    //Resolution Setting
    public void SetResolution(int resolutionIndex) 
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }

}
