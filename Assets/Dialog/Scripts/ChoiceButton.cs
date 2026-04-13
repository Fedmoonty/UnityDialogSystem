using UnityEngine;
using UnityEngine.UI;

public class ChoiceButton : MonoBehaviour
{
    [HideInInspector] public int ChoiceIndex;

    private DialogPlayer _controller;
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    public void Init(DialogPlayer controller, int index)
    {
        _controller = controller;
        ChoiceIndex = index;

        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        _controller.SelectChoice(ChoiceIndex);
        Destroy(gameObject);
    }
}