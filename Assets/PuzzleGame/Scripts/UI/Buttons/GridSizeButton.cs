using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
public class GridSizeButton : MonoBehaviour
{
    public event Action<int> OnButtonClick;

    [field: SerializeField] public int GridSize { get; private set; }
    [field: SerializeField] public bool IsDefault { get; private set; }

    private Button _button;
    private Image _image;

    public void ChangeState(int gridSize)
    {
        IsDefault = GridSize == gridSize;
        CheckIfDefault();
    }

    private void Awake()
    {
        _button = GetComponent<Button>();
        _image = GetComponent<Image>();

        _button.onClick.AddListener(ButtonClick);
        CheckIfDefault();
    }

    private void ButtonClick()
    {
        OnButtonClick?.Invoke(GridSize);
        IsDefault = true;
        CheckIfDefault();
    }

    private void CheckIfDefault()
    {
        _image.color = IsDefault ? Color.green : Color.white;
    }
}