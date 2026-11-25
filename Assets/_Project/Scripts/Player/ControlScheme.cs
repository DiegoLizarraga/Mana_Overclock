namespace Grimorio
{
    // Cómo interpreta PlayerMotor las teclas WASD (GDD 6.6)
    public enum ControlScheme
    {
        // W avanza hacia donde mira el personaje, S retrocede, A/D lo giran.
        // Pensado para la cámara que sigue siempre por la espalda.
        CharacterRelative,

        // WASD se mueve respecto a la cámara y el personaje se gira hacia donde camina.
        // Pensado para una cámara orbital que se mueve con el ratón.
        CameraRelative,
    }
}
