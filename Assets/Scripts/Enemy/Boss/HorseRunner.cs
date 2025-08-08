using UnityEngine;

public class HorseRunner : MonoBehaviour
{
    public float runSpeed = 5f;
    public float destroyDelay = 5f;

    private bool running = false;

    public void RunAway()
    {
        running = true;
        Destroy(gameObject, destroyDelay); // Tự hủy sau thời gian
    }

    private void Update()
    {
        if (running)
        {
            transform.Translate(Vector2.right * runSpeed * Time.deltaTime);
        }
    }
}
