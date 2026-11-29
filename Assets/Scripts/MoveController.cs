using UnityEngine;
using UnityEngine.InputSystem;

public class MoveController : MonoBehaviour
{

    [Header("Настройки")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float distanceFromCamera = 1f;

    private Vector2 mouseDelta;
    private bool isActive = true;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    public void OnLook(InputAction.CallbackContext ctx)
    {
        mouseDelta = ctx.ReadValue<Vector2>();
    }

    private void LateUpdate()
    {
        if (!isActive) return;

        Vector3 screenPos = mainCamera.WorldToScreenPoint(transform.position);
        screenPos.x += mouseDelta.x * 1;
        screenPos.y += mouseDelta.y * 1;

        Ray ray = mainCamera.ScreenPointToRay(screenPos);
        transform.position = ray.GetPoint(distanceFromCamera);
    }



}
