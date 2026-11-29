
using System;
namespace Models
{
    public class Grid
    {
        private readonly int _collumnCount;
        private readonly int[] _idArray;
        private int _idCount = 0;
        public int IdCount => _idCount;

        public Grid(int intitialRowCount = 10, int initialCollumnCount = 10)
        {
            _idArray = new int[intitialRowCount * initialCollumnCount];
            _collumnCount = initialCollumnCount;
        }
        public ReadOnlySpan<int> AsReadOnlySpan()
        {
            return _idArray.AsSpan(0, _collumnCount);
        }
        public bool TryGetId(int row, int collumn, out int result)
        {
            result = _idArray[GetIdIndex(row, collumn)];
            return result != 0;
        }
        public void SetId(int row, int column, int newId)
        {
            int idIndex = GetIdIndex(row, column);
            int oldId = _idArray[idIndex];

            if (oldId == newId) return;

            _idArray[idIndex] = newId;

            bool isOldIdEmpty = oldId == 0;
            bool isNewIdEmpty = newId == 0;

            if (isOldIdEmpty && !isNewIdEmpty)
            {
                _idCount++;
                return;
            }
            if (!isOldIdEmpty && isNewIdEmpty)
            {
                _idCount--;
                return;
            }
        }
        public void SwapPairIdAt(int rowA, int collumnA, int rowB, int collumnB)
        {
            int idIndexA = GetIdIndex(rowA, collumnA);
            int idIndexB = GetIdIndex(rowB, collumnB);

            int cachedIdIndexA = _idArray[idIndexA];
            _idArray[idIndexA] = _idArray[idIndexB];
            _idArray[idIndexB] = cachedIdIndexA;
        }
        private int GetIdIndex(int row, int collumn)
        {
            return row * _collumnCount + collumn;
        }
        public void RemoveAll(Action<int> onEachRemovedId = null)
        {
            for (int i = _idCount - 1; i >= 0; i--)
            {
                int removedId = _idArray[i];
                _idArray[i] = 0;
                onEachRemovedId?.Invoke(removedId);
                _idCount--;
            }

        }
    }
}

