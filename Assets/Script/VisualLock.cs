using UnityEngine;

public class VisualLock : MonoBehaviour
{
    private Vector3 localPosInicial;

    void Start()
    {
        localPosInicial = transform.localPosition;
    }

    void LateUpdate()
    {
        transform.localPosition = localPosInicial;
    }
}
