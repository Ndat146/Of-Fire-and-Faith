using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(SpriteRenderer), typeof(PolygonCollider2D))]
public class ColliderUpdater : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private PolygonCollider2D polygonCollider;
    private List<Vector2> points = new List<Vector2>();

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        polygonCollider = GetComponent<PolygonCollider2D>();
    }

    void LateUpdate()
    {
        // Lấy sprite hiện tại từ SpriteRenderer
        Sprite currentSprite = spriteRenderer.sprite;

        if (currentSprite != null)
        {
            // Lấy số lượng đường viền vật lý của sprite hiện tại
            int shapeCount = currentSprite.GetPhysicsShapeCount();

            // Đảm bảo có ít nhất một đường viền
            if (shapeCount > 0)
            {
                // Xóa các điểm cũ
                points.Clear();

                // Lấy các điểm của đường viền vật lý đầu tiên (index 0)
                currentSprite.GetPhysicsShape(0, points);

                // Cập nhật các điểm cho PolygonCollider2D
                polygonCollider.SetPath(0, points.ToArray());
            }
        }
    }
}