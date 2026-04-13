
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueView : MonoBehaviour
{
    [SerializeField] private Canvas _dialogCanvas;

    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private TextMeshProUGUI _speakerName;
    [SerializeField] private UnityEngine.UI.Image _speakerImage;

    [SerializeField] private GameObject _choiceButtonPrefab;

    private DialogPlayer _controller;

    void Awake()
    {
        if (!TryGetComponent<DialogPlayer>(out _controller))
            throw new MissingComponentException(typeof(DialogPlayer) + " not found");

        _controller.OnLineChanged += ShowLine;
        _controller.OnChoicePresented += ShowChoices;
        _controller.OnStateChanged += RenderState;
    }

    void ShowLine(DialogLine line)
    {
        _text.SetText(line.Text);
        _speakerName.SetText(line.SpeakerName);
        _speakerImage.sprite = line.SpeakerImage;
    }

    void ShowChoices(ChoiceNode choice)
    {
        ButtonCreator(choice.Options.Count, choice);
    }

    void RenderState(GameState state)
    {
        Debug.Log("State updated");
    }

    private void ButtonCreator(int count, ChoiceNode choice)
    {
        GameObject[] buttons = new GameObject[count];

        int activeButtonsCount = 0;
        float spaceBetweenChoiceButtons = 2;

        for (int i = 0; i < buttons.Length; i++)
        {

                buttons[i] = Instantiate(_choiceButtonPrefab, _dialogCanvas.transform);
                buttons[i].GetComponentInChildren<TextMeshProUGUI>().SetText(choice.Options[i].Text);
                buttons[i].GetComponent<ChoiceButton>().Init(_controller, i);

                RectTransform buttonReactTransform = buttons[i].GetComponent<RectTransform>();

                buttonReactTransform.anchorMin = new Vector2(0.5f, 0.5f);
                buttonReactTransform.anchorMax = new Vector2(0.5f, 0.5f);
                buttonReactTransform.pivot = new Vector2(0.5f, 0.5f);

                float y = (buttons.Length * buttonReactTransform.sizeDelta.y + (buttons.Length - 1) * spaceBetweenChoiceButtons) / 2 - (buttonReactTransform.sizeDelta.y / 2) - activeButtonsCount * (buttonReactTransform.sizeDelta.y + spaceBetweenChoiceButtons);
                activeButtonsCount++;

                buttonReactTransform.anchoredPosition = new Vector2(0f, y);
            
        }
    }
}
