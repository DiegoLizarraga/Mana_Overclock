namespace Grimorio
{
    // Banda de luz en la que está el jugador (GDD 6.2). Decide el alcance de visión enemigo (6.1).
    public enum LightBand
    {
        Dark,   // oscuridad: te ven a 3 m
        Dim,    // penumbra: a 9 m
        Lit,    // iluminado: a 16 m
    }
}
