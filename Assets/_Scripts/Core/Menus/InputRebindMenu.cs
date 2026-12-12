using UnityEngine;
using UnityEngine.InputSystem;

namespace Core.Menus
{
    public class InputRebindMenu : Menu
    {
        private InputActionAsset ActionsAsset => InputManager.Instance.ActionsAsset;

        [SerializeField]
        private MenuManager _menuManager;

        [SerializeField]
        private Canvas _inputRebindCanvas;

        protected override Canvas Canvas => _inputRebindCanvas;


        public void Initialize()
        {

        }


        public void GoBack()
        {
            MenuManager.Instance.GoBack();
        }
    }
}