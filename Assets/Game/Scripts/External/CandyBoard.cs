using Core;
using System;
using System.Collections;
using UnityEngine;
using Views.World;

public class CandyBoard : IBoardView
{
    private readonly Views.World.Board _board;
    private readonly CandyDatabaseSO _candyDbSO;
    private readonly UniqueUnsortedList<Candy> _candyList = new();
    private readonly IObjectPool<Candy> _candyPool;

    public event Action<int, int, int, int> SwapRequested;
    public CandyBoard(
        Views.World.Board board,
        IObjectPool<Candy> candyPool,
        CandyDatabaseSO candyDbSO)
    {
        _board = board;
        _candyDbSO = candyDbSO;
        _candyPool = candyPool;
    }

    public void Reset()
    {
        _board.ForeachTile(OnEachTile);
    }

    private void OnEachTile(Vector3Int candyWorldCellPostition, Sprite candySprite)
    {
        Candy candy = _candyPool.Rent();
        candy.Sprite = candySprite;
        candy.transform.position = (Vector3)candyWorldCellPostition + new Vector3(0.5f, 0.5f, 0);
        candy.transform.SetParent(_board.transform);
        candy.Show();
        _candyList.Add(candy);
    }
    private void OnCandyRemoved(Candy candy)
    {
        candy.Hide();
        _candyPool.Return(candy);
    }
    public void Clear()
    {
        _candyList.RemoveAll(OnCandyRemoved);
    }

    public void Show()
    {
        _board.Show();
    }

    public void Hide()
    {
        _board.Hide();
    }
}