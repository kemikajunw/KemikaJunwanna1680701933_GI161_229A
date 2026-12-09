using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    [Header("Dialogue Panel")]
    public GameObject dialoguePanel;

    [Header("Dialogue Text")]
    public TMP_Text npcNameText;
    public TMP_Text dialogueText;
    public TMP_Text continueText;

    [Header("Choice Settings")]
    public GameObject choiceContainer;
    public Button choiceButtonPrefab;

    private void Awake()
    {
        // ซ่อน UI ก่อนเริ่มเกม
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        ClearChoices();
    }

    // เปิดหรือปิด Dialogue Panel
    public void ShowPanel(bool value)
    {
        if (dialoguePanel == null)
        {
            Debug.LogError("DialoguePanel is missing!");
            return;
        }

        dialoguePanel.SetActive(value);

        if (!value)
        {
            ClearChoices();

            if (continueText != null)
                continueText.gameObject.SetActive(false);

            if (choiceContainer != null)
                choiceContainer.SetActive(false);
        }
    }

    // แสดง Dialogue Node
    public void DisplayNode(
        DialogueNode node,
        DialogueManager manager)
    {
        if (node == null)
        {
            Debug.LogError("Dialogue Node is NULL!");
            return;
        }

        // ตรวจสอบ Reference
        if (dialoguePanel == null ||
            npcNameText == null ||
            dialogueText == null ||
            continueText == null ||
            choiceContainer == null ||
            choiceButtonPrefab == null)
        {
            Debug.LogError(
                "DialogueUI: Missing Inspector References!"
            );
            return;
        }

        // เปิด Panel
        dialoguePanel.SetActive(true);

        // แสดงชื่อ NPC และข้อความ
        npcNameText.gameObject.SetActive(true);
        dialogueText.gameObject.SetActive(true);

        npcNameText.text = node.npcName;
        dialogueText.text = node.dialogueText;

        // ล้าง Choice เก่า
        ClearChoices();

        // ตรวจสอบว่ามี Choice หรือไม่
        bool hasChoices =
            node.choices != null &&
            node.choices.Length > 0;

        Debug.Log(
            "Dialogue Node: " + node.name +
            " | Choices: " +
            (node.choices == null ? 0 : node.choices.Length)
        );

        if (hasChoices)
        {
            ShowChoices(node, manager);
        }
        else
        {
            ShowContinue(node);
        }
    }

    // แสดงปุ่ม Choice
    private void ShowChoices(
        DialogueNode node,
        DialogueManager manager)
    {
        Debug.Log("Showing Dialogue Choices");

        // เปิด Container
        choiceContainer.SetActive(true);

        // ซ่อน Continue
        continueText.gameObject.SetActive(false);

        for (int i = 0; i < node.choices.Length; i++)
        {
            int index = i;

            DialogueChoice choice = node.choices[i];

            if (choice == null)
                continue;

            // ถ้าตัวเลือกนี้ต้องใช้ของ แต่ผู้เล่นยังไม่มีของ -> ข้ามไม่สร้างปุ่มนี้
            if (choice.requireQuestItem && !DialogueManager.hasQuestItem)
                continue;

            if (choice.nextNode == null)
            {
                Debug.LogWarning(
                    "Choice " + i + " has no Next Node!"
                );
            }

            // สร้างปุ่มจาก Prefab
            Button button = Instantiate(
                choiceButtonPrefab,
                choiceContainer.transform
            );

            button.gameObject.name =
                "Choice_" + i;

            button.gameObject.SetActive(true);

            // กำหนดข้อความ
            TMP_Text buttonText =
                button.GetComponentInChildren<TMP_Text>(true);

            if (buttonText != null)
            {
                buttonText.text = choice.choiceText;
                buttonText.gameObject.SetActive(true);
            }
            else
            {
                Debug.LogError(
                    "Choice Button Prefab has no TMP_Text!"
                );
            }

            // เชื่อมปุ่ม
            button.onClick.RemoveAllListeners();

            button.onClick.AddListener(
                () => manager.SelectChoice(index)
            );
        }
    }

    // แสดงปุ่ม Continue
    private void ShowContinue(DialogueNode node)
    {
        Debug.Log("Showing Continue Text");

        // ซ่อน Choice
        choiceContainer.SetActive(false);

        // เปิด Continue
        continueText.gameObject.SetActive(true);

        continueText.text = node.isEndNode
            ? "Press E to close"
            : "Press E to continue";
    }

    // ลบปุ่ม Choice ทั้งหมด
    private void ClearChoices()
    {
        if (choiceContainer == null)
            return;

        for (int i = choiceContainer.transform.childCount - 1;
             i >= 0;
             i--)
        {
            GameObject child =
                choiceContainer.transform.GetChild(i).gameObject;

            Destroy(child);
        }
    }
}