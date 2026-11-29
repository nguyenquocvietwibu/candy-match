using System;
using System.Collections;
using System.Collections.Generic;

namespace Core
{
    public class UniqueUnsortedList<T> : IEnumerable<T>
    {
        private List<T> _elementList= new();
        private Dictionary<T, int> _elementIndexDict  = new();
        public int Count => _elementList.Count;
        public void Add(T element)
        {
            _elementIndexDict.Add(element, _elementList.Count);
            _elementList.Add(element);
        }
        public void Remove(T element)
        {
            SwapBackToRemoveBy(element);
        }
        public IEnumerator<T> GetEnumerator()
        {
            return _elementList.GetEnumerator();
        }
        public void RemoveAll(Action<T> onElementRemoved = null)
        {
            for (int i = Count - 1; i >= 0; i--)
            {
                T elementToRemove = _elementList[i];
                _elementList.RemoveAt(i);
                _elementIndexDict.Remove(elementToRemove);
                onElementRemoved?.Invoke(elementToRemove);
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        private void SwapBackToRemoveBy(T element)
        {
            int lastIndex = Count - 1;
            int indexToRemove = _elementIndexDict[element];
            if (lastIndex != indexToRemove)
            {

                T lastElement = _elementList[lastIndex];
                _elementList[indexToRemove] = lastElement;
                _elementIndexDict[lastElement] = indexToRemove;
            }
            _elementList.RemoveAt(lastIndex);
            _elementIndexDict.Remove(element);
        }
    }
}