
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public GameObject interactionPrompt;

    private NPCInteraction currentNPC;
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
            currentNPC.Interact(playerMovement);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        NPCInteraction npc =
            other.GetComponentInParent<NPCInteraction>();

        if (npc != null)
        {
            currentNPC = npc;

            if (interactionPrompt != null)
                interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        NPCInteraction npc =
            other.GetComponentInParent<NPCInteraction>();

        if (npc != null && currentNPC == npc)
        {
            currentNPC = null;

            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
        }
    }
}
