
using UnityEngine;

[System.Serializable]
public class DialogueChoice
{
    public string choiceText;
    public DialogueNode nextNode;
    public bool requireQuestItem; // เพิ่มบรรทัดนี้! (ติ๊กถูกถ้าตัวเลือกนี้ต้องใช้ของ)
}


[CreateAssetMenu(
    fileName = "NewDialogueNode",
    menuName = "Dialogue/Node"
)]
public class DialogueNode : ScriptableObject
{
    [Header("Dialogue Information")]
    public string npcName;

    [TextArea(3, 6)]
    public string dialogueText;

    [Header("Next Node")]
    public DialogueNode nextNode;

    [Header("Choices")]
    public DialogueChoice[] choices;

    [Header("Settings")]
    public bool isEndNode;

    [Header("Node Actions")]
    public string actionID;
}