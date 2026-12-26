using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 맵의 플레이어 아이콘. 바라보는 방향에 맞춰 왼쪽, 중앙, 오른쪽 그림으로 바꾼다.
/// 그림 한 벌은 겹쳐 놓은 Image 여러 장(머리, 눈, 링, 눈 글로우)으로 되어 있다.
/// </summary>
[DisallowMultipleComponent]
public sealed class PlayerIconView : MonoBehaviour
{
    [Serializable]
    private struct Look
    {
        public Sprite head;
        public Sprite eye;
        public Sprite ring;
        public Sprite eyeGlow;
    }

    [Header("그릴 곳")]
    [SerializeField] private Image headImage;
    [SerializeField] private Image eyeImage;
    [SerializeField] private Image ringImage;
    [SerializeField] private Image eyeGlowImage;

    [Header("방향별 그림")]
    [SerializeField] private Look left;
    [SerializeField] private Look front;
    [SerializeField] private Look right;

    [Tooltip("위쪽에서 이 각도 안쪽이면 중앙 그림을 쓴다")]
    [SerializeField, Range(0f, 90f)] private float frontAngle = 15f;

    /// <param name="angle">바라볼 방향. 위쪽이 0, 왼쪽이 +</param>
    public void Face(float angle)
    {
        if (Mathf.Abs(angle) <= frontAngle) Show(front);
        else Show(angle > 0f ? left : right);
    }

    private void Show(Look look)
    {
        SetSprite(headImage, look.head);
        SetSprite(eyeImage, look.eye);
        SetSprite(ringImage, look.ring);
        SetSprite(eyeGlowImage, look.eyeGlow);
    }

    private static void SetSprite(Image image, Sprite sprite)
    {
        if (image != null && sprite != null) image.sprite = sprite;
    }
}
