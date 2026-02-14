using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tesseract.Core
{
    [Serializable]
    public class CustomDictionary<TKey, TValue> : ISerializationCallbackReceiver, IEnumerable<KeyValuePair<TKey, TValue>>
    {
        [SerializeField]
        private List<TKey> keys = new List<TKey>();
        [SerializeField]
        private List<TValue> values = new List<TValue>();

        private Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();

        public void OnBeforeSerialize()
        {
            keys.Clear();
            values.Clear();
            foreach (var kvp in dictionary)
            {
                keys.Add(kvp.Key);
                values.Add(kvp.Value);
            }
        }

        public void OnAfterDeserialize()
        {
            dictionary.Clear();

            if (keys.Count != values.Count)
            {
                Debug.LogWarning($"[CustomDictionary] Key/value count mismatch: {keys.Count} keys, {values.Count} values.");
                return;
            }

            HashSet<TKey> keySet = new HashSet<TKey>();
            for (int i = 0; i < keys.Count; i++)
            {
                if (!keySet.Add(keys[i]))
                {
                    Debug.LogWarning($"[CustomDictionary] Duplicate key skipped during deserialization: {keys[i]}");
                    continue;
                }
                dictionary.Add(keys[i], values[i]);
            }
        }

        public bool Add(TKey key, TValue value)
        {
            if (dictionary.ContainsKey(key))
            {
                Debug.LogWarning($"[CustomDictionary] Duplicate key ignored: {key}");
                return false;
            }

            dictionary.Add(key, value);
            return true;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            return dictionary.TryGetValue(key, out value);
        }

        public TValue this[TKey key]
        {
            get => dictionary[key];
            set => dictionary[key] = value;
        }

        public Dictionary<TKey, TValue> ToDictionary()
        {
            return new Dictionary<TKey, TValue>(dictionary);
        }

        public int Count => dictionary.Count;

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            return dictionary.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public bool ContainsKey(TKey key)
        {
            return dictionary.ContainsKey(key);
        }

        public ICollection<TKey> Keys => dictionary.Keys;

        public ICollection<TValue> Values => dictionary.Values;

        public bool Remove(TKey key)
        {
            return dictionary.Remove(key);
        }

        public void Clear()
        {
            dictionary.Clear();
            keys.Clear();
            values.Clear();
        }

        public CustomDictionary()
        {
            dictionary = new Dictionary<TKey, TValue>();
        }

        public CustomDictionary(Dictionary<TKey, TValue> source)
        {
            dictionary = new Dictionary<TKey, TValue>(source);
            keys = new List<TKey>(source.Keys);
            values = new List<TValue>(source.Values);
        }
    }
}
