using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tesseract.Core
{
    public static class ArrayExtensions
    {
        public static bool IsEmpty<T>(this T[,] array)
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (!EqualityComparer<T>.Default.Equals(array[i, j], default(T)))
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }

    public static class ListExtension
    {
        public static T GetRandom<T>(this IList<T> list)
        {
            if (list == null || list.Count == 0)
            {
                throw new InvalidOperationException("Cannot get a random item from an empty or null list.");
            }

            int index = UnityEngine.Random.Range(0, list.Count);
            return list[index];
        }

        public static int GetRandomIndex<T>(this IList<T> list)
        {
            if (list.Count == 0)
                return -1;

            return UnityEngine.Random.Range(0, list.Count);
        }

        public static T SelectByWeight<T>(this IList<T> elements, int weightSum, Func<T, int> getElementWeight)
        {
            int index = elements.SelectIndexByWeight(weightSum, getElementWeight);
            return elements[index];
        }

        public static int SelectIndexByWeight<T>(this IList<T> elements, int weightSum, Func<T, int> getElementWeight)
        {
            if (elements == null || elements.Count == 0)
                throw new InvalidOperationException("Cannot perform selection on an empty or null collection.");

            if (weightSum <= 0)
                throw new ArgumentException("weightSum must be a positive value.", nameof(weightSum));

            int selectionIndex = 0;
            int selectionWeightIndex = UnityEngine.Random.Range(0, weightSum);
            int elementCount = elements.Count;

            int itemWeight = getElementWeight(elements[selectionIndex]);
            while (selectionWeightIndex >= itemWeight)
            {
                selectionWeightIndex -= itemWeight;
                selectionIndex++;

                if (selectionIndex >= elementCount)
                {
                    Debug.LogError("[SelectIndexByWeight] Weighted selection exceeded indexable range. Returning last index.");
                    return elementCount - 1;
                }

                itemWeight = getElementWeight(elements[selectionIndex]);
            }

            return selectionIndex;
        }
    }
}
