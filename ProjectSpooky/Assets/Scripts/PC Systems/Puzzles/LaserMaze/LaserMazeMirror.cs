using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class LaserMazeMirror : LaserGridEntity, IPointerClickHandler
{
    public static readonly float[] Angles = { 0f, 45f, 90f, 135f };
    [SerializeField] int angleIndex;
    private RectTransform rect;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    public float CurrentAngle => Angles[angleIndex];

    public event Action<LaserMazeMirror> OnRotate;

    public void OnPointerClick(PointerEventData eventData)
    {
        angleIndex = (angleIndex + 1) % Angles.Length;
        SetRotation(angleIndex);
    }

    public void SetRotation(int index)
    {
        angleIndex = index;
        rect.eulerAngles = new Vector3(0, 0, Angles[angleIndex]);
        OnRotate?.Invoke(this);

    }

    public Vector2Int Reflect(Vector2Int dir)
    {
        float rad = CurrentAngle * Mathf.Deg2Rad;
        Vector2 normal = new Vector2(-Mathf.Sin(rad), Mathf.Cos(rad));

        Vector2 reflected = Vector2.Reflect(dir, normal);
        return Vector2Int.RoundToInt(reflected);
    }
    public void SetAngleIndex(int index)
    {
        angleIndex = index % Angles.Length;
        if (rect == null) rect = GetComponent<RectTransform>();  
        rect.eulerAngles = new Vector3(0, 0, Angles[angleIndex]);
    }



}
