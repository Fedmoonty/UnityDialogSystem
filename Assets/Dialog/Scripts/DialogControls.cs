using System;
using System.Collections.Generic;
using UnityEngine;

public class DialogControls : MonoBehaviour
{
    private DialogPlayer _controller;
    private Dictionary<KeyCode, Action> _actions;

    private void Awake()
    {
        if (!TryGetComponent(out _controller))
            throw new MissingComponentException(typeof(DialogPlayer) + " not found");

        _actions = new Dictionary<KeyCode, Action>
        {
            { KeyCode.Space, _controller.NextNode },
            { KeyCode.Backspace, _controller.Rewind }
        };
    }

    private void Update()
    {
        foreach (var pair in _actions)
        {
            if (Input.GetKeyDown(pair.Key))
                pair.Value.Invoke();
        }
    }
}