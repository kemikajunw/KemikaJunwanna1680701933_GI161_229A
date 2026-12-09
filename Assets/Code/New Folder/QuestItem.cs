using UnityEngine;
using UnityEngine.InputSystem;

public class QuestItem : MonoBehaviour
{
    [Header("Pickup Settings")]
    public float pickupDistance = 2.0f;
    public GameObject interactPrompt; // ลากป้าย press E มาใส่ได้เลย ไม่ตีกับ NPC แล้ว

    private Transform player;
    private bool isPlayerNearby = false; // เช็กสถานะเข้า-ออกระยะ

    void Start()
    {
        DialogueManager.hasQuestItem = false;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(player.position, transform.position);

        if (dist <= pickupDistance)
        {
            // สั่งเปิดป้ายแค่ครั้งเดียวตอนเพิ่งเดินเข้ามาในระยะ
            if (!isPlayerNearby)
            {
                isPlayerNearby = true;
                if (interactPrompt != null) interactPrompt.SetActive(true);
            }

            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                PickUp();
            }
        }
        else
        {
            // สั่งปิดป้ายแค่ครั้งเดียวตอนเพิ่งเดินพ้นระยะออกไป
            if (isPlayerNearby)
            {
                isPlayerNearby = false;
                if (interactPrompt != null) interactPrompt.SetActive(false);
            }
        }
    }

    public void PickUp()
    {
        DialogueManager.hasQuestItem = true;
        Debug.Log("เก็บไอเทมเควสเรียบร้อย!");

        if (interactPrompt != null)
            interactPrompt.SetActive(false);

        gameObject.SetActive(false);
    }

}