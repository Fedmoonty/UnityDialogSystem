using UnityEngine;
using UnityEngine.EventSystems;

public class DialogTriggerOnClick : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private DialogNode _dialog;
    [SerializeField] private DialogPlayer _dialogPlayer;

    void Awake()
    {
        if (_dialogPlayer == null)
            _dialogPlayer = GameObject.FindFirstObjectByType<DialogPlayer>().GetComponent<DialogPlayer>();

        if (_dialogPlayer == null)
            Debug.LogError("DialogPlayer not found", _dialogPlayer);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            StartDialog(_dialog);
        }
    }
    
    protected virtual void StartDialog(DialogNode dialog)
    {
        _dialogPlayer.StartDialog(dialog);
    }
}
