using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TileController : MonoBehaviour
{
    public bool IsCircle = false;

    public static Action TileClicked;

    public TextMeshProUGUI tileText;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Kliknąłem");
        }
    }

    public void OnClick()
    {
        if (!gameEnded)
        {
            GetComponent<Button>().interactable = false;
            PlaceSign();
            TileClicked.Invoke();
        }
    }

    public void PlaceSign()
    {
        if (IsCircle)
        {
            tileText.text = "O";
        }
        else
        {
            tileText.text = "X";
        }
    }

    private void OnEnable()
    {
        GameController.TurnChanged += OnTurnChanged;
        GameController.GameEnded += OnGameEnd;
    }

    private void OnDisable()
    {
        GameController.TurnChanged -= OnTurnChanged;
        GameController.GameEnded -= OnGameEnd;
    }

    public void OnTurnChanged(bool change)
    {
        IsCircle = change;
    }

    private bool gameEnded = false;

    public void OnGameEnd()
    {
        gameEnded = true;
    }
}
