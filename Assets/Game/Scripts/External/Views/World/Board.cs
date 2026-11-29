using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Views.World
{
    public class Board : View
    {
        [SerializeField] private Tilemap _elementMap;
        [SerializeField] private Tilemap _cellMap;
        public event Action<int, int, int, int> SwapRequested;
        public Vector3Int Anchor => _elementMap.cellBounds.min;
        protected override void Awake()
        {
            _elementMap.gameObject.SetActive(false);
            _cellMap.CompressBounds();
            _elementMap.CompressBounds();
        }
        public void ForeachTile(Action<Vector3Int, Sprite> action)
        {
            BoundsInt candyMapBounds = _elementMap.cellBounds;
            BoundsInt cellMapBounds = _cellMap.cellBounds;

            foreach (Vector3Int cellPos in cellMapBounds.allPositionsWithin)
            {
                if (!_cellMap.HasTile(cellPos)) continue;
                Vector3Int tilePos = cellPos;
                Sprite candySprite = _elementMap.GetSprite(tilePos);
                action?.Invoke(tilePos, candySprite);
            }
        }
    }
}
