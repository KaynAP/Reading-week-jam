using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class WindowController:MonoBehaviour
{
    private readonly Dictionary<Type, Window> windows = new();
    private Stack<Window>[] layers;

    private Dictionary<IconSO, WindowSO> windowLibrary = new();
    public static WindowController Instance;
    [Header("Libraries")]
    [SerializeField] private IconLibrarySO iconLibarary;

    [Header("Defaults")]
    [SerializeField] private Vector2 defaultWindowSize;

    [Header("Desktop Icons")]
    [SerializeField] private Button recycleBinIcon;

    private bool windowsOpen;
    private bool uiActive;

    public static event Action<bool> OnUIActiveChanged;
    public Window Top
    {
        get
        {
            for (int i = layers.Length - 1; i >= 0; i--)
            {
                if (layers[i].Count > 0) return layers[i].Peek();
            }
            return null;
        }
    }
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        int layerCount = Enum.GetValues(typeof(WindowLayer)).Length;
        layers = new Stack<Window>[layerCount];
        for (int i = 0; i < layerCount; i++) layers[i] = new Stack<Window>();

        foreach(Window window in GetComponentsInChildren<Window>(true))
        {
            if(!windows.TryAdd(window.GetType(), window))
                Debug.LogError($"Duplicate window type {window.GetType().Name} on {window.name}", window);
            window.gameObject.SetActive(false);
        }

        recycleBinIcon.onClick.AddListener(() => Open<RecycleBinWindow>());
    }
    private void InitializeWindowLibrary()
    {
        windowLibrary.Clear();
        windowLibrary = iconLibarary.GetDictionary();
    }
    public T Open<T>(Action<T> setup = null) where T : Window
    {

        T window = Get<T>();
        if (window == null) return null;

        Stack<Window> layer = LayerOf(window);
        if (layer.Contains(window))
        {
            ReturnTo(window);
            return window;
        }


        setup?.Invoke(window);

        ChangeScreens(() =>
        {
            layer.Push(window);
            window.Open();
        });

        return window;
    }

    private void ReturnTo(Window target)
    {
        Stack<Window> layer = LayerOf(target);
        if (!layer.Contains(target) || layer.Peek() == target) return;
        ChangeScreens(() =>
        {
            while (layer.Peek() != target)
                layer.Pop().Close();
        });
    }

    private void CloseAllMenus()
    {
        Stack<Window> layer = layers[(int)WindowLayer.Menu];
        if (layer.Count == 0) return;

        ChangeScreens(() =>
        {
            while (layer.Count > 0)
                layer.Pop().Close();
        });
    }

    public T Get<T>() where T : Window
    {
        if (windows.TryGetValue(typeof(T), out Window window)) return (T)window;

        Debug.LogError($"No window of type {typeof(T).Name} found under {name}");
        return null;
    }

    private void ChangeScreens(Action change)
    {
        Window before = Top;
        change();
        Window after = Top;
        if (before != after && before != null) before.Unfocus();
        if (after != null) after.Focus();

        UpdateState();
    }

    public void Close(Window window)
    {
        if (window == null) return;

        Stack<Window> layer = LayerOf(window);
        if (!layer.Contains(window)) return;

        ChangeScreens(() =>
        {
            Window closed;
            do
            {
                closed = layer.Pop();
                closed.Close();
            }
            while (closed != window);
        });
    }

    private void UpdateState()
    {
        bool anyMenus = layers[(int)WindowLayer.Menu].Count > 0;
        if(anyMenus != windowsOpen)
        {
            windowsOpen = anyMenus;
        }

        bool active = Top != null;
        if(active != windowsOpen)
        {
            uiActive = active;
            OnUIActiveChanged?.Invoke(active);
        }
    }

    private Stack<Window> LayerOf(Window window) => layers[(int)window.Layer];

}
