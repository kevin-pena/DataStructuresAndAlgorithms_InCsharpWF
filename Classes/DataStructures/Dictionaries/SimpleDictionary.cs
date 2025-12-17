using DataStructuresAndAlgorithms_InCSharp.Interfaces;
using System.Collections.Generic;

namespace DataStructuresAndAlgorithms_InCSharp.Classes.DataStructures.Dictionaries
{
    internal class SimpleDictionary : ImethodDictionaries
    {
        private SortedDictionary<object, object> dict = new SortedDictionary<object, object>();

        public void Add(object key, object value)
        {
            if (!dict.ContainsKey(key)) dict.Add(key, value);
        }

        public void Remove(object key)
        {
            if (dict.ContainsKey(key)) dict.Remove(key);
        }

        public bool Search(object key)
        {
            return dict.ContainsKey(key);
        }

        public bool IsEmpty()
        {
            return dict.Count == 0;
        }

        public void Clear()
        {
            dict.Clear();
        }

        public IEnumerable<string> Show()
        {
            foreach (var kv in dict)
            {
                yield return $"Key: {kv.Key} -> Value: {kv.Value}";
            }
        }
    }
}
