using Unity.VisualScripting;
using UnityEngine;

public class Grid : MonoBehaviour
{
    public DefendersCreate defendersCreate; // Создатель защитников

    [SerializeField] int xSize; // Сколько клеток будет по горизонтали
    [SerializeField] int ySize; // Сколько клеток будет по вертикали
    [SerializeField] GameObject cellPrefab; // Пример клетки

    [SerializeField] float xCellSize; // Размер 1 клеточки по горизонтали
    [SerializeField] float yCellSize; // Размер 1 клеточки по вертикали

    [SerializeField] LayerMask layerMask;

    public void Start()
    {
        GenerateGrid();
    }
    public void GenerateGrid() // Создаём сетку
    {
        for (int x = 0; x < xSize; x++)
        {
            for (int y = 0; y < ySize; y++)
            {
                GameObject newCell = Instantiate(cellPrefab, transform);
                newCell.transform.localPosition = new Vector3(x * xCellSize, y * yCellSize, 0);
                newCell.GetComponent<Cell>().batyaGrid = this;
                newCell.GetComponent<Cell>().x = x;
                newCell.GetComponent<Cell>().y = y;
            }
        }
    }

    public void Update()
    {
        CellClicked();
    }

    public void CellClicked() // Проверка на нажатие кнопки
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 positionMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 positionMouse2D = new Vector2(positionMouse.x, positionMouse.y);

            RaycastHit2D hited = Physics2D.Raycast(positionMouse2D, Vector2.zero, 1, layerMask);

            if (hited)
            {
                Cell cell = hited.collider.gameObject.GetComponent<Cell>();
                if (cell != null)
                {
                    Debug.Log("Нажата клеточка " + cell.x + " " + cell.y);
                    defendersCreate.CreateDefender(cell);
                }
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            Vector3 positionMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 positionMouse2D = new Vector2(positionMouse.x, positionMouse.y);

            RaycastHit2D hited = Physics2D.Raycast(positionMouse2D, Vector2.zero, 1, layerMask);

            if (hited)
            {
                Cell cell = hited.collider.gameObject.GetComponent<Cell>();
                if (cell != null)
                {
                    Debug.Log("Нажата клеточка " + cell.x + " " + cell.y);
                    if (cell.plantedDefender != null)
                    {
                        Destroy(cell.plantedDefender.gameObject);
                        cell.plantedDefender = null;
                        
                    }
                }
            }
        }
    }
}

