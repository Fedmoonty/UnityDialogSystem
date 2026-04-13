using UnityEngine;

public class UnicDialogTriggerOnClick : DialogTriggerOnClick
{
    private bool IsShown = false;

    protected override void StartDialog(DialogNode dialog)
    {
        if (!IsShown)
        {
            base.StartDialog(dialog);
            IsShown = true;
        }
    }
}
