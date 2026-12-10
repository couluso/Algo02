using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpawnManager : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;
    private int nextSpawnIndex = 0;

    // Automatically called by PlayerInputManager when Notification Behavior is set to Send Messages
    public void OnPlayerJoined(PlayerInput playerInput)
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("No spawn points assigned to PlayerSpawnManager!");
            return;
        }

        Transform spawnPoint = spawnPoints[nextSpawnIndex];

        // Temporarily disable CharacterController so Unity doesn't override the position change
        CharacterController controller = playerInput.GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = false;
        }

        playerInput.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);

        if (controller != null)
        {
            controller.enabled = true;
        }

        // Advance to the next spawn point, looping back to 0 if needed
        nextSpawnIndex = (nextSpawnIndex + 1) % spawnPoints.Length;
    }
}
