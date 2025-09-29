using System;
using System.Collections.Generic;
using UnityEngine;

public class SavesPanel : MonoBehaviour
{
    public event Action<string> OnSaveSLotButtonPressed;

    [SerializeField] GameObject _savesContainer;
    [SerializeField] SaveButton _buttonPrefab;

    private int _savesButtonsCount = 0;

    public void ShowSaves(List<string> saves)
    {
        for (int i = _savesButtonsCount; i < saves.Count; i++)
        {
            var button = Instantiate(_buttonPrefab, _savesContainer.transform);
            button.Construct($"{saves[i]}");
            button.OnButtonPressed += HandleSaveButtonPressed;
            _savesButtonsCount += 1;
        }
    }

    private void HandleSaveButtonPressed(string name)
    {
        OnSaveSLotButtonPressed?.Invoke(name);
    }
}