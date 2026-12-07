
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewDialogueTree",
    menuName = "Dialogue/Tree"
)]
public class DialogueTree : ScriptableObject
{
    public DialogueNode rootNode;
}
