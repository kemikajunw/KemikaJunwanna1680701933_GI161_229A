
using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    [Header("NPC Settings")]
    public string npcName = "NPC";

    public DialogueTree dialogueTree;

    public void Interact(PlayerMovement player)
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager not found!");
            return;
        }

        if (dialogueTree == null)
        {
            Debug.LogError("Dialogue Tree is missing!");
            return;
        }

        DialogueManager.Instance.StartDialogue(
            dialogueTree,
            player
        );
    }
}
