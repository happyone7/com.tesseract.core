using System.Collections.Generic;
using UnityEngine;

namespace Tesseract.Core
{
    public static class StringFormatExtensions
    {
        /// <summary>
        /// Convert integer seconds to MM:SS format string.
        /// </summary>
        public static string FormatTime(int timeInSeconds)
        {
            if (timeInSeconds < 0)
                timeInSeconds = 0;

            int minutes = timeInSeconds / 60;
            int seconds = timeInSeconds % 60;

            return $"{minutes:D2}:{seconds:D2}";
        }
    }

    public static class ColorExtensions
    {
        public static string ToHex(this Color color)
        {
            return ColorUtility.ToHtmlStringRGBA(color);
        }
    }

    public static class RandomExtension
    {
        /// <summary>
        /// Weighted random selection. Returns index into the probability array.
        /// Probabilities do not need to sum to 100 - they are treated as relative weights.
        /// </summary>
        public static int WeightRandom(float[] probs)
        {
            if (probs == null || probs.Length == 0)
            {
                Debug.LogError("[WeightRandom] Empty or null probability array.");
                return -1;
            }

            float total = 0;
            for (int i = 0; i < probs.Length; i++)
            {
                total += probs[i];
            }

            if (total <= 0f)
            {
                Debug.LogError("[WeightRandom] Total weight is zero or negative.");
                return -1;
            }

            float randomPoint = Random.value * total;

            for (int i = 0; i < probs.Length; i++)
            {
                randomPoint -= probs[i];
                if (randomPoint <= 0f)
                {
                    return i;
                }
            }

            // Float precision fallback - return last element
            return probs.Length - 1;
        }

        public static int WeightRandom(List<float> probs)
        {
            if (probs == null || probs.Count == 0)
            {
                Debug.LogError("[WeightRandom] Empty or null probability list.");
                return -1;
            }

            float total = 0;
            for (int i = 0; i < probs.Count; i++)
            {
                total += probs[i];
            }

            if (total <= 0f)
            {
                Debug.LogError("[WeightRandom] Total weight is zero or negative.");
                return -1;
            }

            float randomPoint = Random.value * total;

            for (int i = 0; i < probs.Count; i++)
            {
                randomPoint -= probs[i];
                if (randomPoint <= 0f)
                {
                    return i;
                }
            }

            return probs.Count - 1;
        }

        /// <summary>
        /// Returns a random int between minValue and maxValue (inclusive),
        /// snapped to the given interval.
        /// </summary>
        public static int GetRandomWithInterval(int minValue, int maxValue, int interval)
        {
            if (interval <= 0)
            {
                Debug.LogError("[GetRandomWithInterval] Interval must be positive.");
                return minValue;
            }

            int stepCount = (maxValue - minValue) / interval;
            int randomStep = Random.Range(0, stepCount + 1);

            int result = minValue + (randomStep * interval);
            return Mathf.Clamp(result, minValue, maxValue);
        }
    }
}
