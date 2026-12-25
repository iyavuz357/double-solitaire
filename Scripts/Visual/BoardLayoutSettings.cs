using System;
using UnityEngine;

namespace DoubleSolitaire.Visual
{
    /// <summary>Kendi tahtanın yerleşim sabitleri. Dikey mobil ekran varsayımıyla tasarlandı.</summary>
    [Serializable]
    public sealed class BoardLayoutSettings
    {
        public Vector2 cardSize = new Vector2(1f, 1.4f);
        public float tableauColumnSpacingX = 1.15f;
        public float tableauFaceDownOffsetY = 0.28f;
        public float tableauFaceUpOffsetY = 0.4f;

        public Vector2 stockPosition = new Vector2(-3f, 3.2f);
        public Vector2 wastePosition = new Vector2(-1.7f, 3.2f);
        public Vector2 foundationStartPosition = new Vector2(0.5f, 3.2f);
        public float foundationSpacingX = 1.15f;

        public Vector2 tableauStartPosition = new Vector2(-3.45f, 1.6f);
    }
}
