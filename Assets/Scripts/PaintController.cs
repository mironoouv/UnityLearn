using UnityEngine;

public class PaintController : MonoBehaviour
{

    [SerializeField] private SpriteRenderer spriteRenderer;

    public void SetSprite(SpriteRenderer sprite)
    {
        if (sprite == null)
        {
            Debug.LogWarning("Не передался спрайт");
            return;
        }

        spriteRenderer = sprite;
    }

}
