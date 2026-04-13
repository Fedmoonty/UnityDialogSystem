using System;
using System.Collections.Generic;
using UnityEngine;

public class DialogPlayer : MonoBehaviour
{
    // ******************** Public types ******************** //
    [HideInInspector] public bool IsOnChoice = false;

    // ******************** Private types ******************** //
    [SerializeField] private Transform _dialogCanvas;

    private DialogNode _currentNode;
    private GameState _currentState = new();

    private Stack<GameState> _stateHistory = new();
    private Stack<DialogNode> _nodeHistory = new();

    private int _lineIndex;
    private bool _isShowing = false;

    // ************************ Events *********************** //
    public event Action<DialogLine> OnLineChanged;
    public event Action<ChoiceNode> OnChoicePresented;
    public event Action<GameState> OnStateChanged;

    // **************** MonoBehaviour methods **************** //
    void Start()
    {
        _dialogCanvas.gameObject.SetActive(false);
    }

    // ******************** Public methods ******************* //
    public void StartDialog(DialogNode startNode)
    {
        _dialogCanvas.gameObject.SetActive(true);
        _isShowing = true;

        _stateHistory.Clear();
        _nodeHistory.Clear();

        JumpTo(startNode, new GameState());
    }

    public void EndDialog()
    {
        _dialogCanvas.gameObject.SetActive(false);
        _isShowing = false;
    }

    public void NextNode()
    {
        if (!_isShowing || IsOnChoice)
            return;

        if (_lineIndex < _currentNode.Lines.Count)
        {
            OnLineChanged?.Invoke(_currentNode.Lines[_lineIndex]);
            _lineIndex++;
            return;
        }

        if (_currentNode.NextChoice != null)
            EnterChoice(_currentNode.NextChoice);

        else 
            EndDialog();
    }

    public void SelectChoice(int index)
    {
        ExitChoice();

        var choice = _currentNode.NextChoice.Options[index];

        _stateHistory.Push(_currentState.Clone());
        _nodeHistory.Push(_currentNode);

        _currentState = choice.ResultState.Clone();
        OnStateChanged?.Invoke(_currentState);

        JumpTo(choice.NextDialogue, _currentState);
    }

    public void Rewind()
    {
        if (!_isShowing)
            return;

        if (IsOnChoice)
        {
            _lineIndex -= 1;
            OnLineChanged?.Invoke(_currentNode.Lines[_lineIndex]);
            _lineIndex++;
            ExitChoice();
            return;
        }

        if (_lineIndex > 1)
        {
            _lineIndex -= 2;
            OnLineChanged?.Invoke(_currentNode.Lines[_lineIndex]);
            _lineIndex++;
            return;
        }

        if (_stateHistory.Count == 0 || _nodeHistory.Count == 0)
        {
            EndDialog();
            return;
        }

        _currentState = _stateHistory.Pop();
        _currentNode = _nodeHistory.Pop();

        _lineIndex = _currentNode.Lines.Count;

        OnStateChanged?.Invoke(_currentState);
        EnterChoice(_currentNode.NextChoice);
    }

    // ******************** Private methods ****************** //
    private void JumpTo(DialogNode node, GameState state)
    {
        ExitChoice();

        _currentNode = node;
        _lineIndex = 0;
        _currentState = state.Clone();

        OnStateChanged?.Invoke(_currentState);
        NextNode();
    }

    private void EnterChoice(ChoiceNode choice)
    {
        IsOnChoice = true;
        OnChoicePresented?.Invoke(choice);
    }

    private void ExitChoice()
    {
        IsOnChoice = false;
        DestroyAllChoiceButtons();
    }

    private void DestroyAllChoiceButtons()
    {
        var buttons = GetComponentsInChildren<ChoiceButton>();

        foreach (var button in buttons)
        {
            Destroy(button.gameObject);
        }
    }
}