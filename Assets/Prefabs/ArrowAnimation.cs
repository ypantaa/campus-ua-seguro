using UnityEngine;

public class ArrowAnimation : MonoBehaviour
{
    public float speed = 2f;
    public float minScale = 0.7f;
    public float maxScale = 1.15f;

    private Vector3 initialScale;
    private float offset;

    void Start()
    {
        initialScale = transform.localScale;
        offset = transform.position.x + transform.position.z;
    }

    void Update()
    {
        float pulse = Mathf.Lerp(
            minScale,
            maxScale,
            (Mathf.Sin(Time.time * speed + offset) + 1f) / 2f
        );

        transform.localScale = new Vector3(
            initialScale.x * pulse,
            initialScale.y,
            initialScale.z * pulse
        );
    }
}