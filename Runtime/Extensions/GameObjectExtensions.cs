using UnityEngine;

namespace Tesseract.Core
{
    public static class GameObjectExtensions
    {
        public static T GetOrAddComponent<T>(this GameObject go) where T : Component
        {
            var comp = go.GetComponent<T>();
            if (comp != null)
                return comp;

            return go.AddComponent<T>();
        }
    }

    public static class ComponentExtensions
    {
        public static T GetComponentNoGarbage<T>(this Component c)
        {
            if (c.TryGetComponent(out T ret))
            {
                return ret;
            }
            return default(T);
        }

        public static T GetComponentNoGarbage<T>(this GameObject c)
        {
            if (c.TryGetComponent(out T ret))
            {
                return ret;
            }
            return default(T);
        }
    }
}
