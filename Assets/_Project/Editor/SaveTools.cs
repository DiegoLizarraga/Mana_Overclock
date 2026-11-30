using UnityEditor;
using UnityEngine;

namespace Grimorio.EditorTools
{
    // Utilidades de guardado para probar (menú Grimorio → Borrar hechizos aprendidos).
    public static class SaveTools
    {
        [MenuItem("Grimorio/Borrar hechizos aprendidos")]
        public static void ClearLearnedSpells()
        {
            PlayerPrefs.DeleteKey(Grimoire.SAVE_KEY);
            PlayerPrefs.Save();
            Debug.Log("Grimorio: hechizos aprendidos borrados. La próxima partida empieza solo con Chispa y Susurro.");
        }
    }
}
