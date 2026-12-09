using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Teleporter : MonoBehaviour
{
    private static Dictionary<string, string> warpPairs = new Dictionary<string, string>()
    {
        { "TeleA", "TeleB" },
        { "TeleB", "TeleA" },
        { "TeleC", "TeleA" },
        { "TeleD", "TeleC" }
    };

    [Header("Settings")]
    public float triggerDistance = 1.6f; // ระยะเริ่มวาร์ป
    public float exitDistance = 2.0f;    // ระยะห่างหลังวาร์ป

    private Transform destination;
    private PlayerMovement playerMovement;
    private static bool isTeleporting = false;

    void Start()
    {
        isTeleporting = false;

        if (warpPairs.ContainsKey(gameObject.name))
        {
            string targetName = warpPairs[gameObject.name];
            GameObject targetObj = GameObject.Find(targetName);
            if (targetObj != null) destination = targetObj.transform;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerMovement = playerObj.GetComponent<PlayerMovement>();
        }
    }

    void Update()
    {
        if (isTeleporting || destination == null || playerMovement == null)
            return;

        // วัดระยะห่างแบบ 3D จะได้ไม่วาร์ปข้ามชั้นมั่ว
        float dist = Vector3.Distance(playerMovement.transform.position, transform.position);

        if (dist <= triggerDistance)
        {
            StartCoroutine(TeleportPlayer());
        }
    }

    private IEnumerator TeleportPlayer()
    {
        isTeleporting = true;

        // 1. คำนวณจุดโผล่ตามทิศที่โมเดลหัน
        Vector3 exitPos = destination.position + (destination.right * exitDistance);

        // 2. ยิง Raycast จากด้านบนลงพื้น เพื่อหาความสูงของผิวพื้นชั้นนั้นจริงๆ
        float targetY = destination.position.y;
        if (Physics.Raycast(exitPos + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 10f))
        {
            // hit.point.y คือผิวหน้าของพื้น + ครึ่งหนึ่งของความสูงตัวละคร (boxSize * 0.5f = 0.5f)
            targetY = hit.point.y + (playerMovement.boxSize * 0.5f);
        }

        Vector3 finalPos = new Vector3(exitPos.x, targetY, destination.position.z);

        // 3. สั่งวาร์ป
        playerMovement.TeleportTo(finalPos);

        yield return new WaitForSeconds(1.0f);

        isTeleporting = false;
    }
}