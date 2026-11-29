
using UnityEngine;

namespace Views.World
{
    public class Candy : View
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        public Sprite Sprite
        {
            get => _spriteRenderer.sprite;
            set => _spriteRenderer.sprite = value;
        }
    }
}