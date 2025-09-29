using System;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleCompletePanel : MonoBehaviour
{
    public event Action OnMainMenuButtonPressed;

    [SerializeField] private Button _mainMenuButton;

    private void Awake()
    {
        _mainMenuButton.onClick.AddListener(BackToMenu);
    }

    private void BackToMenu()
    {
        OnMainMenuButtonPressed?.Invoke();
    }
}