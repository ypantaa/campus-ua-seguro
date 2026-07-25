using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSimulator : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float rotateSpeed = 60f;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        Vector3 movement = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
            movement += transform.forward;

        if (Keyboard.current.sKey.isPressed)
            movement -= transform.forward;

        if (Keyboard.current.aKey.isPressed)
            movement -= transform.right;

        if (Keyboard.current.dKey.isPressed)
            movement += transform.right;

        movement.y = 0;

        transform.position +=
            movement.normalized * moveSpeed * Time.deltaTime;

        if (Keyboard.current.qKey.isPressed)
            transform.Rotate(0, -rotateSpeed * Time.deltaTime, 0);

        if (Keyboard.current.eKey.isPressed)
            transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);
    }
}