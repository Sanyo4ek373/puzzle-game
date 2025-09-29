using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuPanel : MonoBehaviour
{
    public event Action<int> OnGridSizeChanged;

    public event Action OnLoadImageButtonPressed;
    public event Action OnPlayButtonPresses;
    public event Action OnLoadButtonPressed;

    [SerializeField] private Button _loadGameButton;
    [SerializeField] private Button _startNewGameButton;
    [SerializeField] private Button _loadImageButton;
    [SerializeField] private Button _playButton;
    [SerializeField] private GridSizeButton[] _gridSizeButtons;

    [SerializeField] private GameObject _savesPanel;
    [SerializeField] private GameObject _gameSettingsPanel;

    [SerializeField] private TextMeshProUGUI _errorLabel;

    public void SetDefaultView()
    {
        _savesPanel.SetActive(false);
        _gameSettingsPanel.SetActive(false);
        _errorLabel.gameObject.SetActive(false);
        _playButton.gameObject.SetActive(false);

        _loadGameButton.gameObject.SetActive(true);
        _startNewGameButton.gameObject.SetActive(true);
        gameObject.SetActive(true);
    }

    public void ShowPlayButton()
    {
        _playButton.gameObject.SetActive(true);
    }

    public void HidePlayButton()
    {
        _playButton.gameObject.SetActive(false);
    }

    public void ShowErrorMessage(string message)
    {
        _errorLabel.text = message;
        _errorLabel.gameObject.SetActive(true);
    }

    public int GetGridSize()
    {
        foreach (var button in _gridSizeButtons)
        {
            if (button.IsDefault) return button.GridSize;
        }
        return 0;
    }

    public void OpenSavesPanel()
    {
        _savesPanel.SetActive(true);
        HideButtons();
    }

    private void Awake()
    {
        _loadGameButton.onClick.AddListener(HandleLoadButton);
        _startNewGameButton.onClick.AddListener(OpenSettingsPanel);
        _loadImageButton.onClick.AddListener(HandleLoadImageButton);
        _playButton.onClick.AddListener(HandlePlayButton);

        foreach (var button in _gridSizeButtons) button.OnButtonClick += ChangeGridSize;
    }

    private void OpenSettingsPanel()
    {
        _gameSettingsPanel.SetActive(true);
        HideButtons();
    }

    private void HandleLoadButton()
    {
        OnLoadButtonPressed?.Invoke();
    }

    private void ChangeGridSize(int size)
    {
        OnGridSizeChanged?.Invoke(size);
        foreach (var button in _gridSizeButtons)
            button.ChangeState(size);
    }

    private void HandleLoadImageButton()
    {
        OnLoadImageButtonPressed?.Invoke();
    }

    private void HandlePlayButton()
    {
        OnPlayButtonPresses?.Invoke();
    }

    private void HideButtons()
    {
        _loadGameButton.gameObject.SetActive(false);
        _startNewGameButton.gameObject.SetActive(false);
    }
}