using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Zenject;

public class PuzzleManager : MonoBehaviour
{
    public event Action OnPuzzleComplete;
    public event Action OnPuzzleShuffleComplete;

    private ImagePicker _imagePicker;
    private SaveManager _saveManager;

    private List<PuzzlePiece> _pieces = new();
    private Texture2D _puzzleTexture;
    private PuzzleSaveData _saveData = new();
    private GameObject _piecePrefab;
    private Transform _puzzleParent;

    [Inject]
    public void Construct(ImagePicker imagePicker, SaveManager saveManager, GameObject piecePrefab, Transform puzzleParent)
    {
        _imagePicker = imagePicker;
        _saveManager = saveManager;
        _piecePrefab = piecePrefab;
        _puzzleParent = puzzleParent;
    }

    public void CheckCompletion()
    {
        foreach (var piece in _pieces)
        {
            if (piece.CurrentPosition != piece.CorrectPosition)
                return;
        }
        DeletePuzzleSave();
        OnPuzzleComplete?.Invoke();
    }

    public void ClearPuzzle()
    {
        foreach (var piece in _pieces)
            Destroy(piece.gameObject);

        _pieces.Clear();
        _saveData = new();
        _puzzleTexture = null;
    }

    public void SavePuzzle()
    {
        foreach (var piece in _pieces)
        {
            PuzzlePieceData pieceData = new()
            {
                Position = piece.transform.position,
            };
            _saveData.Pieces.Add(pieceData);
        }
        _saveData.ImagePath ??= _saveManager.SaveTextureAsPNGToPersistent(_puzzleTexture);
        _saveData.Name ??= $"Save{_saveManager.GetAllSaves().Count + 1}";
        _saveManager.Save(_saveData, _saveData.Name);
    }

    public void LoadPuzzle(string saveName)
    {
        _saveData = _saveManager.Load<PuzzleSaveData>(saveName);
    }

    public void DeletePuzzleSave()
    {
        _saveManager.DeleteSave(_saveData.Name);
        _saveManager.DeleteImage(_saveData.ImagePath);
    }

    public void ShowNewPuzzle(int gridSize)
    {
        _puzzleTexture = _imagePicker.PuzzleTexture;
        if (_puzzleTexture == null)
        {
            _imagePicker.LoadFromPath(_saveData.ImagePath);
            _imagePicker.OnImageLoaded += HandleImageLoad;
        }
        else GeneratePuzzle(gridSize);
    }

    public void ShowSavedPuzzle()
    {
        _imagePicker.LoadFromPath(_saveData.ImagePath);
        _imagePicker.OnImageLoaded += HandleImageLoad;
    }

    private void HandleImageLoad()
    {
        _imagePicker.OnImageLoaded -= HandleImageLoad;
        _puzzleTexture = _imagePicker.PuzzleTexture;
        GeneratePuzzle(_saveData.GridSize);
    }

    private void GeneratePuzzle(int gridSize)
    {
        _saveData.GridSize = gridSize;

        int pieceWidth = _puzzleTexture.width / gridSize;
        int pieceHeight = _puzzleTexture.height / gridSize;
        float pixelsPerUnit = 100f;

        float pieceWorldWidth = pieceWidth / pixelsPerUnit;
        float pieceWorldHeight = pieceHeight / pixelsPerUnit;

        float puzzleWorldW = pieceWorldWidth * gridSize;
        float puzzleWorldH = pieceWorldHeight * gridSize;

        float screenWorldHeight = Camera.main.orthographicSize * 2f;
        float screenWorldWidth = screenWorldHeight * Screen.width / Screen.height;

        float targetWidth = screenWorldWidth * 0.8f;
        float targetHeight = screenWorldHeight * 0.8f;

        float scale = Mathf.Min(targetWidth / puzzleWorldW, targetHeight / puzzleWorldH);

        pieceWorldWidth *= scale;
        pieceWorldHeight *= scale;

        float startX = -(gridSize * pieceWorldWidth) / 2f + pieceWorldWidth / 2f;
        float startY = gridSize * pieceWorldHeight / 2f - pieceWorldHeight / 2f;

        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                Rect rect = new(x * pieceWidth, (gridSize - 1 - y) * pieceHeight, pieceWidth, pieceHeight);
                Sprite pieceSprite = Sprite.Create(_puzzleTexture, rect, new Vector2(0.5f, 0.5f), pixelsPerUnit);

                GameObject piece = Instantiate(_piecePrefab, _puzzleParent);
                var sr = piece.GetComponent<SpriteRenderer>();
                sr.sprite = pieceSprite;

                var collider = piece.GetComponent<BoxCollider2D>();
                collider.size = sr.sprite.bounds.size;
                collider.offset = Vector2.zero;

                float posX = startX + x * pieceWorldWidth;
                float posY = startY - y * pieceWorldHeight;
                piece.transform.localPosition = new Vector3(posX, posY, 0f);
                piece.transform.localScale = new Vector3(scale, scale, 1f);

                RegisterPiece(piece.GetComponent<PuzzlePiece>(), new Vector3(posX, posY, 0f));
            }
        }

        if (_saveData.Pieces.Count > 0)
            PlacePiecesFromSave();
        else
            ShuffleWithSwaps();
    }

    private void RegisterPiece(PuzzlePiece piece, Vector3 correctPos)
    {
        piece.Init(correctPos, this);
        _pieces.Add(piece);
    }

    private void ShuffleWithSwaps(int swapCountMultiplier = 6, float swapDuration = 0.2f)
    {
        StartCoroutine(ShuffleCoroutine(swapCountMultiplier * _saveData.GridSize, swapDuration));
    }

    private IEnumerator ShuffleCoroutine(int swapCount, float swapDuration)
    {
        System.Random rng = new();

        for (int i = 0; i < swapCount; i++)
        {
            int indexA = rng.Next(_pieces.Count);
            int indexB;
            do
            {
                indexB = rng.Next(_pieces.Count);
            } while (indexA == indexB);

            var pieceA = _pieces[indexA];
            var pieceB = _pieces[indexB];

            Vector3 posA = pieceA.transform.localPosition;
            Vector3 posB = pieceB.transform.localPosition;

            Sequence sequence = DOTween.Sequence();
            sequence.Join(pieceA.transform.DOLocalMove(posB, swapDuration).SetEase(Ease.InOutQuad));
            sequence.Join(pieceB.transform.DOLocalMove(posA, swapDuration).SetEase(Ease.InOutQuad));

            (pieceA.CurrentPosition, pieceB.CurrentPosition) = (pieceB.CurrentPosition, pieceA.CurrentPosition);

            yield return sequence.WaitForCompletion();
        }
        OnPuzzleShuffleComplete?.Invoke();
    }

    private void PlacePiecesFromSave()
    {
        for (int i = 0; i < _pieces.Count; i++)
        {
            if (i < _saveData.Pieces.Count)
            {
                Vector3 savedPosition = _saveData.Pieces[i].Position;
                _pieces[i].transform.localPosition = savedPosition;
                _pieces[i].CurrentPosition = savedPosition;
            }
        }
        OnPuzzleShuffleComplete?.Invoke();
    }
}