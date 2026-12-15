using UnityEngine;
using UnityEngine.InputSystem;

public class Cursor1 : MonoBehaviour
{
    private Vector2 mousePos;

    void Update()
    {
        Vector2 pos = Camera.main.ScreenToWorldPoint(mousePos);

        transform.position = new Vector3(pos.x, pos.y, 0);
    }

    public void OnMoveMouse(InputAction.CallbackContext context)
    {
        mousePos = context.ReadValue<Vector2>();
    }
}
