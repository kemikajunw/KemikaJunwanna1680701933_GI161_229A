using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public GameObject interactionPrompt;

    private NPCInteraction currentNPC;
    private QuestItem currentItem; // เพิ่มตัวแปรจำของเควสที่อยู่ใกล้
    private PlayerMovement playerMovement;

    void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    void Update()
    {
        // ถ้ากำลังคุยอยู่ ให้ซ่อนป้าย Press E เสมอ
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive)
        {
            if (interactionPrompt != null && interactionPrompt.activeSelf)
                interactionPrompt.SetActive(false);
        }
        // ถ้าคุยจบแล้ว และผู้เล่นยังยืนอยู่หน้า NPC ให้เปิดป้าย Press E กลับมา
        else if (currentNPC != null)
        {
            if (interactionPrompt != null && !interactionPrompt.activeSelf)
                interactionPrompt.SetActive(true);
        }

        if (Keyboard.current == null)
            return;

        if (!Keyboard.current.eKey.wasPressedThisFrame)
            return;

        // ถ้ากำลังสนทนา ให้ไปข้อความถัดไป
        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.IsDialogueActive)
        {
            DialogueManager.Instance.Advance();
            return;
        }

        // ถ้าไม่ได้สนทนา ให้เริ่มคุยกับ NPC
        if (currentNPC != null)
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false); // ซ่อนป้ายทันทีที่เริ่มคุย

            currentNPC.Interact(playerMovement);
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        NPCInteraction npc = other.GetComponentInParent<NPCInteraction>();
        if (npc != null)
        {
            currentNPC = npc;
            if (interactionPrompt != null)
                interactionPrompt.SetActive(true);
        }

        // ตรวจจับการเดินเข้าใกล้ไอเทมเควส
        QuestItem item = other.GetComponentInParent<QuestItem>();
        if (item != null)
        {
            currentItem = item;
            if (interactionPrompt != null)
                interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        NPCInteraction npc = other.GetComponentInParent<NPCInteraction>();
        if (npc != null && currentNPC == npc)
        {
            currentNPC = null;
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
        }

        QuestItem item = other.GetComponentInParent<QuestItem>();
        if (item != null && currentItem == item)
        {
            currentItem = null;
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
        }
    }
}