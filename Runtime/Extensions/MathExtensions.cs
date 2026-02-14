using UnityEngine;

namespace Tesseract.Core
{
    public static class MathExtensions
    {
        public static Vector2 GetRandomPointInCircle(this Vector2 center, float radius)
        {
            float theta = Random.value * 2 * Mathf.PI;
            float r = radius * Mathf.Sqrt(Random.value);
            float x = center.x + r * Mathf.Cos(theta);
            float y = center.y + r * Mathf.Sin(theta);
            return new Vector2(x, y);
        }

        public static Vector2 GetRandomPointInCircle_NotDown(this Vector2 center, float radius)
        {
            Vector2 circleVec = GetRandomPointInCircle(center, radius);

            if (circleVec.y - center.y < 0)
            {
                circleVec.y = center.y + Mathf.Abs(circleVec.y - center.y);
            }

            return circleVec;
        }

        public static float GetMirrorPosition(float y, float axis)
        {
            return axis * 2 - y;
        }
    }
}
