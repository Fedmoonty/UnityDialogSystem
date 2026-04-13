using System;
using UnityEngine;

[Serializable]
public class ChoiceOption
{
    [SerializeField] private string _text;
    [SerializeField] private GameState _resultState;
    [SerializeField] private DialogNode _nextDialogue;

    public string Text => _text;
    public GameState ResultState => _resultState;
    public DialogNode NextDialogue => _nextDialogue;
}
