using UnityEngine;
using Core.Menus;

public class InputRebindMenu : Menu
{
    [SerializeField]
    private MenuManager _menuManager;

    [SerializeField]
    private Canvas _inputRebindCanvas;

    protected override Canvas Canvas => _inputRebindCanvas;


    public void GoBack()
    {
        MenuManager.Instance.GoBack();
    }
}
