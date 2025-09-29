using UnityEngine;
using Zenject;

public class ServicesInstaller : MonoInstaller
{
    [SerializeField] private UIManager _uiManager;
    [SerializeField] private ImagePicker _imagePicker;
    [SerializeField] private PuzzleManager _puzzleManager;

    [SerializeField] private GameObject _piecePrefab;
    [SerializeField] private Transform _puzzleParent;

    public override void InstallBindings()
    {
        Container.Bind<SaveManager>().AsSingle();

        Container.Bind<UIManager>().FromInstance(_uiManager).AsSingle();
        Container.Bind<ImagePicker>().FromInstance(_imagePicker).AsSingle();
        Container.Bind<PuzzleManager>().FromInstance(_puzzleManager).AsSingle();

        Container.Bind<GameObject>().FromInstance(_piecePrefab).WhenInjectedInto<PuzzleManager>();
        Container.Bind<Transform>().FromInstance(_puzzleParent).WhenInjectedInto<PuzzleManager>();
    }
}