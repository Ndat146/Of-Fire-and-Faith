// File: CameraShaker.cs
using UnityEngine;
using DG.Tweening;

public class CameraShaker : MonoBehaviour
{
    public static CameraShaker Instance { get; private set; }

    private Transform cameraTransform;

    private void Awake()
    {
        Instance = this;
        cameraTransform = this.transform;
    }

    public void ShakeCamera(float duration, float strength)
    {
        cameraTransform.DOKill(); // Dừng hiệu ứng cũ nếu có
        cameraTransform.DOShakePosition(duration, strength, 10, 90, false, true);
    }
}