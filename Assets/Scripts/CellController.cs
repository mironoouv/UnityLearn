using UnityEngine;

public class CellController : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        transform.localScale = new(0.7f, 0.7f, 0.7f); 
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        transform.localScale = new(1, 1, 1);
    }

}
