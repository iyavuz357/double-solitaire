using System;
using UnityEngine;

namespace DoubleSolitaire.Visual
{
    /// <summary>Bomba/kalkan kartlarının gerçek görselleri. Atanmazsa CardView renkli gövdeyle gösterir.</summary>
    [Serializable]
    public sealed class AbilityArt
    {
        public Sprite bombSprite;
        public Sprite shieldSprite;
    }
}
