using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float stepDuration = 0.25f;
    public float boxSize = 1f;

    private bool isMoving = false;
    private int moveDirection = 0;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        // กด D ค้าง = 1 (ขวา), กด A ค้าง = -1 (ซ้าย), ปล่อยปุ่ม = 0 (หยุด)
        if (Keyboard.current.dKey.isPressed)
            moveDirection = 1;
        else if (Keyboard.current.aKey.isPressed)
            moveDirection = -1;
        else
            moveDirection = 0;

        // เริ่มกลิ้งถ้ายังไม่ได้เคลื่อนที่และมีการกดปุ่ม
        if (!isMoving && moveDirection != 0)
        {
            StartCoroutine(RollContinuously());
        }
    }

    IEnumerator RollContinuously()
    {
        isMoving = true;

        // ตราบใดที่ยังกดปุ่มค้างอยู่ จะกลิ้งก้าวถัดไปเรื่อยๆ
        // หากปล่อยปุ่มระหว่างก้าว ลูปนี้จะรอให้ RollStep ปัจจุบันทำงานจนจบก่อนแล้วจึงหยุด
        while (moveDirection != 0)
        {
            int currentDirection = moveDirection;
            yield return StartCoroutine(RollStep(currentDirection));
        }

        isMoving = false;
    }

    IEnumerator RollStep(int direction)
    {
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;

        // จุดหมุนขอบล่างตามทิศทางที่เดิน (World Space)
        Vector3 worldPivot = startPosition + new Vector3(
            direction * boxSize * 0.5f,
            -boxSize * 0.5f,
            0f
        );

        float elapsed = 0f;
        float totalAngle = -90f * direction;

        while (elapsed < stepDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / stepDuration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            Quaternion stepRotation = Quaternion.AngleAxis(
                totalAngle * smoothT,
                Vector3.forward
            );

            transform.rotation = stepRotation * startRotation;
            transform.position = worldPivot + stepRotation * (startPosition - worldPivot);

            yield return null;
        }

        // ล็อกตำแหน่งและมุมหมุนสุดท้ายให้แม่นยำ 90 องศาพอดี
        Quaternion deltaRotation = Quaternion.AngleAxis(totalAngle, Vector3.forward);
        transform.rotation = deltaRotation * startRotation;
        transform.position = worldPivot + deltaRotation * (startPosition - worldPivot);

        // ปรับพิกัด X และ Y ให้ลงล็อกพอดี ป้องกันค่าคลาดเคลื่อนสะสม
        float snapUnit = boxSize * 0.5f;
        transform.position = new Vector3(
            Mathf.Round(transform.position.x / snapUnit) * snapUnit,
            boxSize * 0.5f,
            0f
        );
    }
}