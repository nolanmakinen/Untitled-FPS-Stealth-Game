using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 spawnPosition;
    private CharacterController controller;

    void Start()
    {
        spawnPosition = transform.position;
        controller = GetComponent<CharacterController>();
    }

    public void Respawn()
    {
        if (controller != null)
            controller.enabled = false;
        transform.position = spawnPosition;
        if (controller != null)
            controller.enabled = true;
    }
}