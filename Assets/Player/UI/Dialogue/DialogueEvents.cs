using System;

public static class DialogueEvents
{
    public static event Action<DialogueData> OnDialogueRequested;

    public static void RequestDialogue(DialogueData dialogue)
    {
        if (dialogue == null)
            return;

        OnDialogueRequested?.Invoke(dialogue);
    }
}