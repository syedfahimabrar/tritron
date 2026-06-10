using System;
using System.Collections;

namespace AzureCompiler
{
    public class SynchronizedHashtable
    {
        private readonly Hashtable hashtable;

        public SynchronizedHashtable()
        {
            Hashtable unsynchronizedHashtable = new Hashtable();
            hashtable = Hashtable.Synchronized(unsynchronizedHashtable);
        }

        public bool Contains(object value)
        {
            return hashtable.ContainsKey(value);
        }

        public bool Add(object value)
        {
            if (hashtable.ContainsKey(value))
            {
                return false;
            }

            try
            {
                hashtable.Add(value, true);
                return true;
            }
            catch (ArgumentException)
            {
                // The item is already in the hashtable.
                return false;
            }
        }

        public void Remove(object value)
        {
            hashtable.Remove(value);
        }
    }
}
