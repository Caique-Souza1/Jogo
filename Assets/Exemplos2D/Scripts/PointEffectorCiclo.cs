using UnityEngine;

namespace Exemplos2D
{
    /// <summary>
    /// Alterna o PointEffector2D entre ATRAIR, EXPLODIR (repelir) e DESLIGADO.
    /// Medido na Unity 6 (6000.6): forceMagnitude POSITIVO repele e NEGATIVO atrai.
    /// Por isso "inverterSinal" já vem ligado: forcaAtracao e forcaExplosao são lidas como
    /// valores positivos e o script aplica o sinal certo.
    /// </summary>
    public class PointEffectorCiclo : MonoBehaviour
    {
        public PointEffector2D efeito;
        public SpriteRenderer visualDaBomba;
        public float forcaAtracao = 16f;
        public float forcaExplosao = 40f;
        public float tempoAtraindo = 3.5f;
        public float tempoExplodindo = 0.25f;
        public float tempoTotal = 8f;
        public bool inverterSinal = true;

        float t;

        void FixedUpdate()
        {
            if (efeito == null) return;
            t += Time.fixedDeltaTime;
            if (t >= tempoTotal - 1e-4f) t = 0f;
            float s = inverterSinal ? -1f : 1f;

            if (t < tempoAtraindo)
            {
                efeito.enabled = true;
                efeito.forceMagnitude = forcaAtracao * s;
                Pintar(Color.Lerp(new Color(0.2f, 0.5f, 1f), new Color(1f, 0.85f, 0.2f), t / tempoAtraindo));
            }
            else if (t < tempoAtraindo + tempoExplodindo)
            {
                efeito.enabled = true;
                efeito.forceMagnitude = -forcaExplosao * s;
                Pintar(new Color(1f, 0.15f, 0.1f));
            }
            else
            {
                efeito.enabled = false;
                Pintar(new Color(0.3f, 0.3f, 0.35f));
            }
        }

        void Pintar(Color c)
        {
            if (visualDaBomba != null) visualDaBomba.color = c;
        }
    }
}
