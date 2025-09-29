using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

[RequireComponent(typeof(BoxCollider2D))]
public class PuzzlePiece : MonoBehaviour, IDragHandler, IEndDragHandler
{
    public Vector3 CurrentPosition { get; set; }
    public Vector3 CorrectPosition { get; private set; }

    private Camera _mainCamera;
    private PuzzleManager _puzzleManager;

    public void Init(Vector3 correctPosition, PuzzleManager manager)
    {
        CorrectPosition = correctPosition;
        _puzzleManager = manager;
        CurrentPosition = transform.position;
        _mainCamera = Camera.main;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 worldPosition = _mainCamera.ScreenToWorldPoint(eventData.position);
        transform.position = new Vector3(worldPosition.x, worldPosition.y, -0.1f);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        BoxCollider2D collider = GetComponent<BoxCollider2D>();
        Collider2D[] hits = Physics2D.OverlapBoxAll(collider.bounds.center, collider.bounds.size * 0.5f, 0f);

        foreach (var hit in hits)
        {
            if (hit.gameObject == gameObject) continue;

            if (hit.TryGetComponent<PuzzlePiece>(out var otherPiece))
            {
                Vector3 otherPosition = otherPiece.transform.position;
                otherPiece.SwapTo(CurrentPosition);
                SwapTo(otherPosition);
                _puzzleManager.CheckCompletion();
                return;
            }
        }
        transform.DOMove(CurrentPosition, 0.25f).SetEase(Ease.OutBack)
            .OnComplete(() => _puzzleManager.CheckCompletion());
    }

    public void SwapTo(Vector3 newPosition)
    {
        transform.DOMove(newPosition, 0.25f).SetEase(Ease.OutBack)
            .OnComplete(() => _puzzleManager.CheckCompletion());

        CurrentPosition = newPosition;
    }
}