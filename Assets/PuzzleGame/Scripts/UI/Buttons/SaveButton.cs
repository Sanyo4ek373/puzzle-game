using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SaveButton : MonoBehaviour
{
    public event Action<string> OnButtonPressed;

    [SerializeField] private TextMeshProUGUI _buttonText;

    private Button _button;
    private string _saveName;

    public void Construct(string text)
    {
        _saveName = text;
        _buttonText.text = text;
    }

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        OnButtonPressed?.Invoke(_saveName);
    }
}