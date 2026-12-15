using UnityEngine;
using UnityEngine.InputSystem;

//a tutorial was used, credit: https://youtu.be/H7pjj1K91HE?si=En05OtRZjK--y1TA

public class DragCamera : MonoBehaviour
{

    private Vector3 origin;
    private Vector3 difference;

    private bool isDragging;

    [SerializeField] Camera mainCamera;

    private void Awake()
    {
        if (!mainCamera) mainCamera = Camera.main;
    }

    public void OnDrag(InputAction.CallbackContext context)
    {
        if (context.started) origin = GetMousePosition();

        isDragging = context.started || context.performed;
    }

    private void LateUpdate()
    {
        if (!isDragging) return;

        difference = GetMousePosition() - transform.position;
        transform.position = origin - difference;
    }

    private Vector3 GetMousePosition() { return mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue()); }
}
