using UnityEngine;
using UnityEngine.InputSystem;

//a tutorial was used for the camera's movement, credit: https://youtu.be/H7pjj1K91HE?si=En05OtRZjK--y1TA

public class DragCamera : MonoBehaviour
{
    [Header("--- References ---")]
    [SerializeField] Camera mainCamera; [Space]
    [Header("--- Values ---")]
    [SerializeField] float minZoom = 1;
    [SerializeField] float maxZoom = 10;
    private float zoomModifier = 1;


    private Vector3 origin;
    private Vector3 difference;

    private bool isDragging;

    private void Awake()
    {
        if (!mainCamera) mainCamera = Camera.main;
    }

    public void OnDrag(InputAction.CallbackContext context)
    {
        if (context.started) origin = GetMousePosition();

        isDragging = context.started || context.performed;
    }

    public void OnScroll(InputAction.CallbackContext context)
    {
        mainCamera.orthographicSize = Mathf.Clamp(mainCamera.orthographicSize + zoomModifier * -context.ReadValue<float>(), 
                                                  minZoom, maxZoom);
    }

    private void LateUpdate()
    {
        if (!isDragging) return;

        difference = GetMousePosition() - transform.position;
        transform.position = origin - difference;
    }

    private Vector3 GetMousePosition() { return mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue()); }
}
