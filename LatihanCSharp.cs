using UnityEngine;

public class LatihanCSharp : MonoBehaviour
{
    // NPC Health
    public int health = 5;

    // NPC Level
    public int level = 1;

    // NPC Speed
    public float speed = 1.2f;

    void Start()
    {
        // Add the NPC's level to its health once at the beginning of the game
        health += level;

        // Output the updated health value to the Console to verify
        Debug.Log("Updated NPC health: " + health);
    }

    void Update()
    {
        // Get the current position of the NPC
        Vector3 newPosition = transform.position;

        // Move the NPC forward along the Z axis based on speed and frame delta time
        newPosition.z += speed * Time.deltaTime;

        // Apply the updated position back to the NPC
        transform.position = newPosition;
    }
}