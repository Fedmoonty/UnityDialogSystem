using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Choice", menuName = "Scriptable Objects/Choice")]
[Serializable]
public class ChoiceNode : ScriptableObject
{
    [SerializeField] private string _id;
    [SerializeField] private List<ChoiceOption> _options = new();

    public string Id => _id;
    public List<ChoiceOption> Options => _options;
}