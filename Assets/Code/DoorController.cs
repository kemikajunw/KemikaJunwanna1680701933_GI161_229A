
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public PuzzleDoor puzzleDoor;

    public void OpenDoor()
    {
        if (puzzleDoor == null)
        {
            Debug.LogError("PuzzleDoor is missing!");
            return;
        }

        puzzleDoor.UnlockDoor();

        Debug.Log("Door Opened!");
    }
}