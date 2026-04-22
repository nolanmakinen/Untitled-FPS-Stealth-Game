using UnityEngine;

public class HoldItem : MonoBehaviour
{
    public Transform holdPoint;

    void Update()
    {
        transform.position = holdPoint.position;
        transform.rotation = holdPoint.rotation;
    }
}