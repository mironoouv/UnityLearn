using UnityEngine;

public class CanvasController : MonoBehaviour
{
    [Header("Размер полотна")]
    [SerializeField] private int countCellsW;
    [SerializeField] private int countCellsH;

    [Header("Игровой шаблон")]
    [SerializeField] private GameObject prefab;
    [SerializeField] private GameObject owner;

    [Header("Координаты")]
    [SerializeField] private float startX;
    [SerializeField] private float startY;


    void InitCells()
    {
        float x = startX;
        float y = startY;

        int size = (int)prefab.transform.localScale.x;

        for (int i = 0; i < countCellsW; i++) 
        { 
            for (int j = 0; j < countCellsH; j++)
            {
                Instantiate(prefab, new(x, y, 0), Quaternion.identity, owner.transform);

                y -= size;
            }

            y = startY;
            x += size;
        }
    }

    void Start()
    {
        if (prefab == null)
        {
            Debug.LogWarning("Не указали префаб");
            return;
        }

        if (countCellsH == 0 || countCellsW == 0)
        {
            Debug.LogWarning("Не указали размеры полотна");
            return;
        }

        InitCells();
    }
}
