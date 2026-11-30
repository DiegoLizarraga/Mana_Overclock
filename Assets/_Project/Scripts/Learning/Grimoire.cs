using System;
using System.Collections.Generic;
using UnityEngine;

namespace Grimorio
{
    // El grimorio (GDD 9): los hechizos aprendidos observando. Al aprender uno lo pone en el siguiente
    // espacio y lo guarda en el acto (autoguardado, PlayerPrefs en el MVP). Al empezar la partida
    // recupera los guardados, así que no se pierden al salir ni al ser capturado.
    public class Grimoire : MonoBehaviour
    {
        public const string SAVE_KEY = "Grimorio.LearnedSpells";
        private const char SEPARATOR = ';';

        [SerializeField] private StudyTracker _tracker;
        [SerializeField] private PlayerSpellcaster _spellcaster;
        [Tooltip("Todos los hechizos que se pueden aprender en la escena (para reconocerlos al cargar)")]
        [SerializeField] private SpellData[] _learnableSpells;

        private readonly List<SpellData> _learned = new List<SpellData>();

        // Hechizo aprendido y su espacio (0 = tecla 1)
        public event Action<SpellData, int> OnSpellLearned;

        public IReadOnlyList<SpellData> Learned => _learned;

        private void Awake()
        {
            if (_tracker == null || _spellcaster == null)
            {
                Debug.LogError($"{nameof(Grimoire)}: falta asignar StudyTracker o PlayerSpellcaster.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_tracker != null)
            {
                _tracker.OnSpellStudied += Learn;
            }
        }

        private void OnDisable()
        {
            if (_tracker != null)
            {
                _tracker.OnSpellStudied -= Learn;
            }
        }

        private void Start()
        {
            Load();
        }

        private void Learn(SpellData spell)
        {
            if (spell == null || _learned.Contains(spell))
            {
                return;
            }

            _learned.Add(spell);
            int slot = _spellcaster.AddSpell(spell);
            Save();
            Debug.Log($"Grimorio: {spell.DisplayName} aprendido y guardado (tecla {slot + 1}).");
            OnSpellLearned?.Invoke(spell, slot);
        }

        private void Load()
        {
            string saved = PlayerPrefs.GetString(SAVE_KEY, string.Empty);
            if (string.IsNullOrEmpty(saved))
            {
                return;
            }

            foreach (string id in saved.Split(SEPARATOR))
            {
                SpellData spell = FindLearnable(id);
                if (spell == null || _learned.Contains(spell))
                {
                    continue;
                }

                // Cargado en silencio: sin aviso de "aprendido"
                _learned.Add(spell);
                _tracker.MarkLearned(spell);
                _spellcaster.AddSpell(spell);
            }
        }

        private void Save()
        {
            List<string> ids = new List<string>();
            foreach (SpellData spell in _learned)
            {
                ids.Add(spell.name);
            }
            PlayerPrefs.SetString(SAVE_KEY, string.Join(SEPARATOR.ToString(), ids));
            PlayerPrefs.Save();
        }

        // Los hechizos se guardan por el nombre de su asset (Spell_Arco)
        private SpellData FindLearnable(string id)
        {
            if (_learnableSpells == null)
            {
                return null;
            }
            foreach (SpellData spell in _learnableSpells)
            {
                if (spell != null && spell.name == id)
                {
                    return spell;
                }
            }
            return null;
        }
    }
}
