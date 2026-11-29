using UnityEngine;
using UnityEngine.EventSystems;
using Views.UI;
using Views.World;

[CreateAssetMenu(fileName = "Prefab Provider SO", menuName = "Scriptable Objects/Prefab Provider")]
public class PrefabProviderSO : ScriptableObject
{
    [SerializeField] private Candy _candy;
    [SerializeField] private Board _board;
    public Candy Candy => _candy;
    public Board Board => _board;
}