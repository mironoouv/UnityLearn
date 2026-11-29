using DG.Tweening;
using UnityEngine;

public class CellController : MonoBehaviour
{
    private float size = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        transform.DOScale(new Vector3(0.7f, 0.7f, 0.7f), 1f)
            .SetEase(Ease.OutBack);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        transform.DOScale(new Vector3(size, size, size), 1f)
            .SetEase(Ease.InBack);
    }

}
