using DataStructuresAndAlgorithms_InCSharp.Interfaces;
using System;
using System.Collections.Generic;

namespace DataStructuresAndAlgorithms_InCSharp.Classes.DataStructures.Dictionaries
{
    internal class HashTable : ImethodDictionaries
    {
        private LinkedList<KeyValuePair<object, object>>[] buckets;
        private int capacity;
        private int count;

        public HashTable(int capacity = 16)
        {
            if (capacity <= 0) capacity = 16;
            this.capacity = capacity;
            buckets = new LinkedList<KeyValuePair<object, object>>[capacity];
            count = 0;
        }

        // me esclaviza
        private int GetBucketIndex(object key)
        {
            int hash = key?.GetHashCode() ?? 0;
            int idx = Math.Abs(hash) % capacity;
            return idx;
        }

        public void Add(object key, object value)
        {
            int idx = GetBucketIndex(key);
            if (buckets[idx] == null)
            {
                buckets[idx] = new LinkedList<KeyValuePair<object, object>>();
            }

            var list = buckets[idx];
            var node = list.First;
            while (node != null)
            {
                if (Equals(node.Value.Key, key))
                {
                    // update
                    var newPair = new KeyValuePair<object, object>(key, value);
                    var next = node.Next;
                    list.Remove(node);
                    if (next != null)
                        list.AddBefore(next, newPair);
                    else
                        list.AddLast(newPair);
                    return;
                }
                node = node.Next;
            }

            list.AddLast(new KeyValuePair<object, object>(key, value));
            count++;
        }

        public void Remove(object key)
        {
            int idx = GetBucketIndex(key);
            var list = buckets[idx];
            if (list == null) return;

            var node = list.First;
            while (node != null)
            {
                if (Equals(node.Value.Key, key))
                {
                    list.Remove(node);
                    count--;
                    return;
                }
                node = node.Next;
            }
        }

        public bool Search(object key)
        {
            int idx = GetBucketIndex(key);
            var list = buckets[idx];
            if (list == null) return false;

            foreach (var kv in list)
            {
                if (Equals(kv.Key, key)) return true;
            }
            return false;
        }

        public bool IsEmpty()
        {
            return count == 0;
        }

        public void Clear()
        {
            for (int i = 0; i < capacity; i++) buckets[i] = null;
            count = 0;
        }

        public IEnumerable<string> Show()
        {
            for (int i = 0; i < capacity; i++)
            {
                var list = buckets[i];
                if (list == null || list.Count == 0)
                {
                    yield return $"Bucket {i}: (empty)";
                    continue;
                }

                List<string> items = new List<string>();
                foreach (var kv in list)
                {
                    items.Add($"{kv.Key}->{kv.Value}");
                }

                yield return $"Bucket {i}: " + string.Join(", ", items);
            }
        }
    }
}
