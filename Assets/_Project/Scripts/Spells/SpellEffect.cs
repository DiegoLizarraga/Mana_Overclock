namespace Grimorio
{
    // Qué hace un hechizo al lanzarse (GDD 7). SpellCaster elige la implementación según esto.
    public enum SpellEffect
    {
        Spark,     // Chispa: proyectil de luz y ruido
        Whisper,   // Susurro: ruido en un punto exacto
        Arc,       // Arco: descarga que aturde (efecto del jugador en M4, iteración 5)
    }
}
