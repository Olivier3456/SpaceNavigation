using UnityEngine;
using UnityEngine.InputSystem;

// ==========================
// Claude.
// ==========================

/// <summary>
/// Pans an orthographic top-down camera on the world X/Z plane while the right mouse button is held.
/// The point under the cursor stays under the cursor while dragging ("grab the map" behaviour).
/// </summary>
public class MouseCameraPanController : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private InputActionReference rightClickInputAction;      // e.g. UI/RightClick
    [SerializeField] private InputActionReference pointerPositionInputAction; // e.g. UI/Point

    private bool isDragging;
    private Vector2 lastPointerPosition;


    void OnEnable()
    {
        // Not disabled in OnDisable: these actions are shared with the UI input module.
        rightClickInputAction.action.Enable();
        pointerPositionInputAction.action.Enable();
    }


    void OnDisable()
    {
        isDragging = false;
    }


    void Update()
    {
        if (!rightClickInputAction.action.IsPressed())
        {
            isDragging = false;
            return;
        }

        Vector2 pointerPosition = pointerPositionInputAction.action.ReadValue<Vector2>();

        if (!isDragging)
        {
            isDragging = true;
            lastPointerPosition = pointerPosition;
            return;
        }

        Vector2 screenDelta = pointerPosition - lastPointerPosition;
        lastPointerPosition = pointerPosition;

        if (screenDelta == Vector2.zero) return;

        // Orthographic camera: the visible height is 2 * orthographicSize world units.
        float worldUnitsPerPixel = 2f * cam.orthographicSize / cam.pixelHeight;

        // Screen axes projected onto the horizontal plane (works even if the camera is rotated around Y).
        Vector3 screenRightOnGround = Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized;
        Vector3 screenUpOnGround = Vector3.ProjectOnPlane(cam.transform.up, Vector3.up).normalized;

        Vector3 worldDelta = (screenRightOnGround * screenDelta.x + screenUpOnGround * screenDelta.y) * worldUnitsPerPixel;

        // Move opposite to the mouse so the scene follows the cursor.
        cam.transform.position -= worldDelta;
    }
}
