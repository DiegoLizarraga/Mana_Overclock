using UnityEngine;

namespace Grimorio
{
    // Datos de un hechizo (GDD 7): un asset por hechizo. Solo datos; el comportamiento está en SpellCaster.
    [CreateAssetMenu(fileName = "Spell", menuName = "Grimorio/Spell")]
    public class SpellData : ScriptableObject
    {
        [SerializeField] private string _displayName = "Hechizo";
        [SerializeField] private SpellEffect _effect;
        [Tooltip("Maná que cuesta lanzarlo")]
        [SerializeField, Min(0f)] private float _cost = 10f;
        [Tooltip("Alcance máximo (m) desde el jugador")]
        [SerializeField, Min(0f)] private float _range = 15f;

        public string DisplayName => _displayName;
        public SpellEffect Effect => _effect;
        public float Cost => _cost;
        public float Range => _range;
    }
}
