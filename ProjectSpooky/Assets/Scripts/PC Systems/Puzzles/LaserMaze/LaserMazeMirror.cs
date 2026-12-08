using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class LaserMazeMirror : LaserGridEntity, IPointerClickHandler
{
    public static readonly float[] Angles = { 0f, 45f, 90f, 135f };
    [SerializeField] int angleIndex;

    public float CurrentAngle => Angles[angleIndex];

    public event Action<LaserMazeMirror> OnRotate;

    public void OnPointerClick(PointerEventData eventData)
    {
        angleIndex = (angleIndex + 1) % Angles.Length;
        // rotate here
        OnRotate?.Invoke(this);
    }

    public Vector2Int Reflect(Vector2Int dir)
    {
        float rad = CurrentAngle * Mathf.Deg2Rad;
        Vector2 normal = new Vector2(-Mathf.Sin(rad), Mathf.Cos(rad));

        Vector2 reflected = Vector2.Reflect(dir, normal);
        return Vector2Int.RoundToInt(reflected);
    }




}
