using UnityEngine;

namespace Exemplos2D
{
    /// <summary>Escreve o nome do componente e seus parâmetros no canto do painel (IMGUI, sem depender de fontes).</summary>
    public class RotuloNaTela : MonoBehaviour
    {
        public string titulo;
        [TextArea(2, 6)] public string detalhes;
        public Vector2 cantoLocal = new Vector2(-4.85f, 2.7f);

        GUIStyle estTitulo, estTexto;

        void OnGUI()
        {
            var cam = Camera.main;
            if (cam == null) return;
            Vector3 sp = cam.WorldToScreenPoint(transform.TransformPoint(cantoLocal));
            float escala = Screen.height / 1080f;

            if (estTitulo == null)
            {
                estTitulo = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, wordWrap = false };
                estTexto = new GUIStyle(GUI.skin.label) { wordWrap = false };
                estTitulo.normal.textColor = new Color(0.08f, 0.1f, 0.2f);
                estTexto.normal.textColor = new Color(0.2f, 0.22f, 0.3f);
            }
            estTitulo.fontSize = Mathf.Max(8, Mathf.RoundToInt(26 * escala));
            estTexto.fontSize = Mathf.Max(8, Mathf.RoundToInt(17 * escala));

            float x = sp.x;
            float y = Screen.height - sp.y;
            GUI.Label(new Rect(x, y, 930 * escala, 38 * escala), titulo, estTitulo);
            GUI.Label(new Rect(x, y + 34 * escala, 930 * escala, 120 * escala), detalhes, estTexto);
        }
    }
}
