using System;
using UnityEngine;
using UnityEngine.UI;

public class GamePanel : MonoBehaviour
{
    public event Action OnSaveButtonPressed;
    public event Action OnMainMenuButtonPressed;

    [SerializeField] private Button _mainMenuButton;
    [SerializeField] private Button _saveButton;

    private void Awake()
    {
        _saveButton.onClick.AddListener(SaveGame);
        _mainMenuButton.onClick.AddListener(BackToMenu);
    }

    private void SaveGame()
    {
        OnSaveButtonPressed?.Invoke();
    }

    private void BackToMenu()
    {
        OnMainMenuButtonPressed?.Invoke();
    }
}