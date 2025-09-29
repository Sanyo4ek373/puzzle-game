using UnityEngine;
using Zenject;

public class UIManager : MonoBehaviour
{
    [SerializeField] private MainMenuPanel _mainMenuPanel;
    [SerializeField] private GamePanel _gamePanel;
    [SerializeField] private SavesPanel _savesPanel;
    [SerializeField] private PuzzleCompletePanel _puzzleCompletePanel;
    [SerializeField] private GameObject _waitAnimationPanel;

    private ImagePicker _imagePicker;
    private PuzzleManager _puzzleManager;
    private SaveManager _saveManager;

    [Inject]
    public void Construct(ImagePicker imagePicker, SaveManager saveManager, PuzzleManager puzzleManager)
    {
        _imagePicker = imagePicker;
        _puzzleManager = puzzleManager;
        _saveManager = saveManager;
    }

    private void Awake()
    {
        _puzzleCompletePanel.OnMainMenuButtonPressed += ShowMainMenu;

        _gamePanel.OnMainMenuButtonPressed += ShowMainMenu;
        _gamePanel.OnSaveButtonPressed += _puzzleManager.SavePuzzle;

        _puzzleManager.OnPuzzleComplete += ShowPuzzleCompletePanel;
        _puzzleManager.OnPuzzleShuffleComplete += HideWaitAnimationPanel;

        _mainMenuPanel.OnPlayButtonPresses += ShowNewGame;
        _mainMenuPanel.OnLoadImageButtonPressed += LoadImage;
        _mainMenuPanel.OnLoadButtonPressed += ShowSaves;

        _savesPanel.OnSaveSLotButtonPressed += LoadGame;
    }

    private void ShowMainMenu()
    {
        _puzzleManager.ClearPuzzle();
        _mainMenuPanel.SetDefaultView();

        _gamePanel.gameObject.SetActive(false);
        _puzzleCompletePanel.gameObject.SetActive(false);
    }

    private void ShowGameView()
    {
        _gamePanel.gameObject.SetActive(true);
        _waitAnimationPanel.SetActive(true);
        _mainMenuPanel.gameObject.SetActive(false);
    }

    private void LoadImage()
    {
        _imagePicker.OnImageLoaded += ShowPlayButton;
        _imagePicker.OpenFilePicker();
    }

    private void ShowPlayButton()
    {
        _mainMenuPanel.ShowPlayButton();
        _imagePicker.OnImageLoaded -= ShowPlayButton;
    }

    private void ShowSavedGame()
    {
        ShowGameView();
        _puzzleManager.ShowSavedPuzzle();
    }

    private void ShowNewGame()
    {
        ShowGameView();
        _puzzleManager.ShowNewPuzzle(_mainMenuPanel.GetGridSize());
    }

    private void ShowPuzzleCompletePanel()
    {
        _puzzleCompletePanel.gameObject.SetActive(true);
        _gamePanel.gameObject.SetActive(false);
    }

    private void LoadGame(string name)
    {
        _puzzleManager.LoadPuzzle(name);
        ShowSavedGame();
    }

    private void ShowSaves()
    {
        if (_saveManager.GetAllSaves().Count == 0) return;
        _savesPanel.ShowSaves(_saveManager.GetAllSaves());
        _mainMenuPanel.OpenSavesPanel();
    }

    private void HideWaitAnimationPanel()
    {
        _waitAnimationPanel.SetActive(false);
    }
}