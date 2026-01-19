using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float playerSpeed = 0.01f;  // для мыши/тача (пиксели -> юниты)
    public float posXmin = -2f;
    public float posXmax = 2f;

    private bool isDragging;
    private float lastPointerX; // прошлый X (и для мыши, и для тача)
    public AudioClip[] audios; 
    public void crashsound() { this.GetComponent<AudioSource>().PlayOneShot(audios[0]); }
    public void correctsound() { this.GetComponent<AudioSource>().PlayOneShot(audios[1]); }
    void Update()
    {
        float deltaX = 0f;

        // --- ПК (мышь) ---
        if (Input.mousePresent)
        {
            if (Input.GetMouseButtonDown(0))
            {
                isDragging = true;
                lastPointerX = Input.mousePosition.x;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                isDragging = false;
            }

            if (isDragging)
            {
                float currentX = Input.mousePosition.x;
                deltaX = currentX - lastPointerX;
                lastPointerX = currentX;
            }
        }

        // --- Телефон (touch) ---
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);

            if (t.phase == TouchPhase.Began)
                lastPointerX = t.position.x;

            if (t.phase == TouchPhase.Moved)
            {
                deltaX = t.deltaPosition.x; // уже “дельта”, как в твоём коде
            }
        }

        // --- Движение ---
        if (Mathf.Abs(deltaX) > 0f)
        {
            Vector3 p = transform.position;
            p.x += deltaX * playerSpeed;
            p.x = Mathf.Clamp(p.x, posXmin, posXmax); // границы
            transform.position = p;
        }
    }
}
