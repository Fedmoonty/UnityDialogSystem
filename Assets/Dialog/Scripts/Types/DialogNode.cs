using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Dialog", menuName = "Scriptable Objects/Dialog")]
[Serializable]
public class DialogNode : ScriptableObject
{
    [SerializeField] private string _id;
    [SerializeField] private List<DialogLine> _lines = new();
    [SerializeField] private ChoiceNode _nextChoice;

    public string Id => _id;
    public ChoiceNode NextChoice => _nextChoice;
    public List<DialogLine> Lines => _lines;
}
