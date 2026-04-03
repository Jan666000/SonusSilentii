using UnityEngine;

[System.Serializable]
public class DialogueLines
{
    public string text;
    public Character character;
    public Expression expression;

    public AudioClip voiceLine;

    public enum Character
    {
        GusFring,
        Guardian
    }

    public enum Expression
    {
        Happy,
        Sad,
        Angry,
        Stunned
    }
}