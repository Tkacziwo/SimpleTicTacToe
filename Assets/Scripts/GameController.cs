using System;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public bool TurnCircle = false;

    public GameObject prefab;

    public Canvas canvasRef;

    public TextMeshProUGUI turnString;

    public TextMeshProUGUI winText;

    public static Action<bool> TurnChanged;

    public static Action GameEnded;

    public TileController[,] Grid;

    private void OnEnable()
    {
        TileController.TileClicked += OnTileClicked;
    }

    private void OnDisable()
    {
        TileController.TileClicked -= OnTileClicked;
    }

    private void OnTileClicked()
    {
        ChangeString();
        ChangeTurn();
        CheckRowsAndColumns();
    }

    public void CheckTile(int x, int y, ref int crosses, ref int circles)
    {
        var tile = Grid[x, y];

        var tileText = tile.tileText.text;
        if (tileText == "X") { crosses++; }
        else if (tileText == "O") { circles++; }
    }

    public void CheckWinCondition(int crosses, int circles)
    {
        if (crosses == 3)
        {
            winText.text = "Crosses won!";
            GameEnded.Invoke();
        }
        else if (circles == 3)
        {
            winText.text = "Circles won!";
            GameEnded.Invoke();
        }
    }

    public void CheckRowsAndColumns()
    {
        // CEL - dodanie sprawdzenia po przekątnej
        // Co na pewno musi być:
        // Zestaw zmiennych int do tego sprawdzania
        // Dobre przekazanie parametrów do funkcji CheckTile(...)
        int circlesDiag1 = 0, crossesDiag1 = 0;
        int circlesDiag2 = 0, crossesDiag2 = 0;
        for (int y = 0; y < 3; y++)
        {
            int circlesRow = 0, circlesCol = 0, crossesRow = 0, crossesCol = 0;
          
            CheckTile(y, y, ref crossesDiag1, ref circlesDiag1);

            CheckTile(y, 2 - y, ref crossesDiag2, ref circlesDiag2);

            for (int x = 0; x < 3; x++)
            {
                CheckTile(y, x, ref crossesRow, ref circlesRow);

                CheckTile(x, y, ref crossesCol, ref circlesCol);
            }

            CheckWinCondition(crossesRow, circlesRow);

            CheckWinCondition(crossesCol, circlesCol);
        }

        CheckWinCondition(crossesDiag1, circlesDiag1);

        CheckWinCondition(crossesDiag2, circlesDiag2);
    }

    private void CheckDiagonal()
    {
        int circles = 0;
        int crosses = 0;
        for (int i = 0; i < 3; i++)
        {
            var tile = Grid[i, i];
            var tileText = tile.tileText.text;
            if (tileText == "X")
            {
                crosses++;
            }
            else if (tileText == "O")
            {
                circles++;
            }

        }
        if (circles == 3)
        {
            Debug.LogWarning("Circles won!");
        }
        else if (crosses == 3)
        {
            Debug.LogWarning("Crosses won!");
        }
        circles = 0;
        crosses = 0;
        for (int i = 2; i >= 0; i--)
        {
            var tile = Grid[i, i];
            var tileText = tile.tileText.text;
            if (tileText == "X")
            {
                crosses++;
            }
            else if (tileText == "O")
            {
                circles++;
            }
        }
        if (circles == 3)
        {
            Debug.LogWarning("Circles won!");
        }
        else if (crosses == 3)
        {
            Debug.LogWarning("Crosses won!");
        }
    }

    void Start()
    {
        Grid = new TileController[3, 3];
        float x = -160;
        float y = -160;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                var p = Instantiate(prefab);
                p.transform.SetParent(canvasRef.transform, false);
                p.GetComponent<RectTransform>().anchoredPosition = new(x, y);
                Grid[i, j] = p.GetComponent<TileController>();
                x += 160;
            }
            y += 160;
            x = -160;
        }
    }

    public void ChangeTurn()
    {
        TurnCircle = !TurnCircle;
        TurnChanged.Invoke(TurnCircle);
    }

    public void ChangeString()
    {
        var str = turnString.text;

        if (str == "Tura - krzyżyk")
        {
            turnString.text = "Tura - kółko";
        }
        else
        {
            turnString.text = "Tura - krzyżyk";
        }
    }
}
