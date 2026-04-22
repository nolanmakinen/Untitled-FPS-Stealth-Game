using UnityEngine;

public class LightDetector : MonoBehaviour
{
    public Transform player;
    public float maxDistance = 10f;
    public float angle = 30f;

    public GameManager gameManager;

    bool hasDetected = false;

    void Update()
    {
        if (hasDetected) return;
        if (!gameManager.canBeDetected) return;

        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        float angleToPlayer = Vector3.Angle(transform.forward, dirToPlayer);

        if (angleToPlayer < angle)
        {
            if (Physics.Raycast(transform.position, dirToPlayer, out RaycastHit hit, maxDistance))
            {
                if (hit.collider.transform.root.CompareTag("Player"))
                {
                    hasDetected = true;
                    gameManager.OnPlayerDetected();
                }
            }
        }
    }
    public void ResetDetection()
    {
        hasDetected = false;
    }
}