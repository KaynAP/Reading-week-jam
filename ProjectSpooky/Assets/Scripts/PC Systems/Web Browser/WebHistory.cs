using NUnit.Framework;
using System;
using System.Collections.Generic;

public class WebHistory
{
    private readonly List<string> history = new List<string>();
    private int currentIndex = -1;

    public string Current => currentIndex >= 0 ? history[currentIndex] : null;
    public event Action<int> OnHistoryChanged;
    public void AddToHistory(string url)
    {
        if (Current == url) return;

        if (currentIndex < history.Count - 1)
            history.RemoveRange(currentIndex + 1, history.Count - currentIndex - 1);

        history.Add(url);
        currentIndex = history.Count - 1;
        OnHistoryChanged?.Invoke(currentIndex);
    }

    public void ClearHistory()
    {
        history.Clear();
        currentIndex = -1;
    }

    public List<string> GetHistory() => history;

    public string MoveBack()
    {
        if (!CanMoveBackward()) return string.Empty;
        currentIndex--;
        OnHistoryChanged?.Invoke(currentIndex);
        return history[currentIndex];
    }

    public string MoveForward()
    {
        if (!CanMoveForward()) return string.Empty;
        currentIndex++;
        OnHistoryChanged?.Invoke(currentIndex);
        return history[currentIndex];
    }

    public bool CanMoveBackward() => currentIndex > 0;
    public bool CanMoveForward() => currentIndex < history.Count - 1;
}