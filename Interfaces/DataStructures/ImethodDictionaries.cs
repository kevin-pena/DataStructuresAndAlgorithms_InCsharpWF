using System.Collections.Generic;

namespace DataStructuresAndAlgorithms_InCSharp.Interfaces
{
    internal interface ImethodDictionaries
    {
        void Add(object key, object value);
        void Remove(object key);
        bool Search(object key);
        bool IsEmpty();
        void Clear();
        IEnumerable<string> Show();
    }
}
