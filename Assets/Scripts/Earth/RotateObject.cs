using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [SerializeField] Vector3 rotateVector;
    [SerializeField] float rotateSpeed;

    void Update() => transform.Rotate(rotateSpeed * Time.deltaTime * rotateVector.normalized, Space.Self);
}
