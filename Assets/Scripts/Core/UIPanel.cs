using UnityEngine;
using UnityEngine.UI;

namespace Core
{
    public abstract class UIPanel : MonoBehaviour
    {
        private Canvas _canvas;

        protected virtual void OnInit() { }
        protected virtual void OnOpen() { }
        protected virtual void OnClose() { }
        protected virtual void OnTick() { }

        private void Awake()
        {
            _canvas = GetComponent<Canvas>();
            if (_canvas == null)
            {
                _canvas = gameObject.AddComponent<Canvas>();
                _canvas.overrideSorting = true;
                gameObject.AddComponent<GraphicRaycaster>();
            }
            
            OnInit();
        }

        private void OnEnable() => OnOpen();
        private void OnDisable() => OnClose();
        private void Update() => OnTick();

        public void SetSortingOrder(int order)
        {
            if (_canvas != null) _canvas.sortingOrder = order;
        }
    }
}
