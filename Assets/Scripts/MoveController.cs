using UnityEngine;
using UnityEngine.InputSystem;


public class MoveController : MonoBehaviour
{

    public void OnMove(InputAction.CallbackContext ctx)
    {
        var delta = ctx.ReadValue<Vector2>();

        transform.localPosition += (Vector3)delta;
    }

}
