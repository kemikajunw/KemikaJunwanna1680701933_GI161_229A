using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public static bool hasQuestItem = false;

    [Header("Dialogue UI")]
    public DialogueUI dialogueUI;

    [Header("Camera")]
    public CameraFollow cameraFollow;

    [Header("Puzzle Actions")]
    public DoorController doorController;

    private DialogueNode currentNode;
    private PlayerMovement playerMovement;

    public bool IsDialogueActive { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // ค้นหาตัวประกอบในฉากอัตโนมัติ เผื่อค่าใน Inspector หลุดตอนข้ามฉาก
        if (doorController == null)
            doorController = FindFirstObjectByType<DoorController>();

        if (dialogueUI == null)
            dialogueUI = FindFirstObjectByType<DialogueUI>();

        if (cameraFollow == null)
            cameraFollow = FindFirstObjectByType<CameraFollow>();
    }

    public void StartDialogue(
        DialogueTree tree,
        PlayerMovement player)
    {
        if (IsDialogueActive)
            return;

        if (tree == null || tree.rootNode == null)
        {
            Debug.LogError("Dialogue Tree or Root Node is missing!");
            return;
        }

        IsDialogueActive = true;
        playerMovement = player;

        if (playerMovement != null)
            playerMovement.SetInteracting(true);

        if (cameraFollow != null)
            cameraFollow.SetDialogueCamera(true);

        if (dialogueUI != null)
            dialogueUI.ShowPanel(true);

        ShowNode(tree.rootNode);
    }

    void ShowNode(DialogueNode node)
    {
        if (node == null)
        {
            EndDialogue();
            return;
        }

        currentNode = node;

        // Execute Node Action
        ExecuteNodeAction(node.actionID);

        if (dialogueUI != null)
            dialogueUI.DisplayNode(node, this);
    }

    void ExecuteNodeAction(string actionID)
    {
        if (string.IsNullOrEmpty(actionID))
            return;

        switch (actionID)
        {
            case "OpenDoor":
            case "GiveItemAndOpenDoor":
                hasQuestItem = false;

                // ถ้า Reference หลุด ให้ค้นหา DoorController ในฉากทันทีก่อนสั่งเปิดประตู
                if (doorController == null)
                {
                    doorController = FindFirstObjectByType<DoorController>();
                }

                if (doorController != null)
                {
                    doorController.OpenDoor();
                }
                else
                {
                    Debug.LogError("DoorController is missing!");
                }
                break;

            default:
                Debug.LogWarning("Unknown Action ID: " + actionID);
                break;
        }
    }

    public void Advance()
    {
        if (!IsDialogueActive || currentNode == null)
            return;

        if (currentNode.choices != null &&
            currentNode.choices.Length > 0)
            return;

        if (currentNode.isEndNode)
        {
            EndDialogue();
            return;
        }

        ShowNode(currentNode.nextNode);
    }

    public void SelectChoice(int index)
    {
        if (!IsDialogueActive || currentNode == null)
            return;

        if (currentNode.choices == null)
            return;

        if (index < 0 ||
            index >= currentNode.choices.Length)
            return;

        ShowNode(currentNode.choices[index].nextNode);
    }

    public void EndDialogue()
    {
        if (!IsDialogueActive)
            return;

        IsDialogueActive = false;
        currentNode = null;

        if (dialogueUI != null)
            dialogueUI.ShowPanel(false);

        if (cameraFollow != null)
            cameraFollow.SetDialogueCamera(false);

        if (playerMovement != null)
            playerMovement.SetInteracting(false);

        playerMovement = null;
    }
}