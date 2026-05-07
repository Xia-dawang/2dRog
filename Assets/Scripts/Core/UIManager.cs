using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }
        private readonly Dictionary<string, GameObject> _openPanels = new Dictionary<string, GameObject>();
        private readonly Stack<UIPanel> _panelStack = new Stack<UIPanel>();
        [SerializeField] private Transform uiRoot;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

        }

        public T Open<T>(string panelName) where T : UIPanel
        {
            if (_openPanels.TryGetValue(panelName, out GameObject existing))
            {
                existing.SetActive(true);
                SetSortingOrder(existing, _panelStack.Count * 10);
                _panelStack.Push(existing.GetComponent<UIPanel>());
                return existing.GetComponent<T>();
            }

            GameObject prefab = Resources.Load<GameObject>($"UI/{panelName}");
            if (prefab == null)
            {
                Debug.Log($"[UIManager]找不到预制体：Resources/UI/{panelName}");
                return null;
            }

            GameObject panel = Instantiate(prefab, uiRoot);
            var uiPanel = panel.GetComponent<T>();
            SetSortingOrder(panel, _panelStack.Count * 10);
            _openPanels.Add(panelName, panel);
            _panelStack.Push(uiPanel);
            return uiPanel;
        }

        public void Close(string panelName)
        {
            if (_openPanels.TryGetValue(panelName, out GameObject existing))
            {
                UIPanel uiPanel = existing.GetComponent<UIPanel>();
                Stack<UIPanel> currentStack = new Stack<UIPanel>();
                int total = _panelStack.Count;
                for (int i = 0; i < total; i++)
                {
                    if (_panelStack.Peek() == uiPanel)
                    {
                        _panelStack.Pop();
                        for (int j = currentStack.Count; j > 0; j--)
                        {
                            _panelStack.Push(currentStack.Pop());
                        }
                        break;
                    }
                    else
                    {
                        currentStack.Push(_panelStack.Pop());
                    }
                }
                existing.SetActive(false);
            }
        }

        private void SetSortingOrder(GameObject panel, int count)
        {
            Canvas canvas = panel.GetComponent<Canvas>();
            if (canvas == null)
            {
                Debug.LogWarning($"[UIManager]找不到Canvas：{panel}");
                return;
            }
            canvas.overrideSorting = true;
            canvas.sortingOrder = count;
        }
    }
}

