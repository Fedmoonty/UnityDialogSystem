using UnityEngine;

[System.Serializable]
public class DialogLine
{
    [SerializeField] private string _speakerName;
    [SerializeField] private string _text;

    [SerializeField] private Sprite _speakerImage;

    public string SpeakerName => _speakerName;
    public string Text => _text;
    public Sprite SpeakerImage => _speakerImage;
}
