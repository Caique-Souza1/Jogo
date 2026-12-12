using UnityEngine;

namespace Exemplos2D
{
    /// <summary>
    /// Move os filhos deste objeto em loop (visual de esteira ou de vento).
    /// Se "esteira" for informada, a velocidade acompanha SurfaceEffector2D.speed.
    /// </summary>
    public class MarcasEmMovimento : MonoBehaviour
    {
        public Vector2 direcao = Vector2.right;
        public float velocidade = 1.6f;
        public Vector2 metadeDoLimite = new Vector2(3.5f, 0f);
        public SurfaceEffector2D esteira;

        void Update()
        {
            float v = esteira != null ? esteira.speed : velocidade;
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform m = transform.GetChild(i);
                Vector3 p = m.localPosition;
                p.x += direcao.x * v * Time.deltaTime;
                p.y += direcao.y * v * Time.deltaTime;
                if (metadeDoLimite.x > 0f)
                {
                    if (p.x > metadeDoLimite.x) p.x -= 2f * metadeDoLimite.x;
                    if (p.x < -metadeDoLimite.x) p.x += 2f * metadeDoLimite.x;
                }
                if (metadeDoLimite.y > 0f)
                {
                    if (p.y > metadeDoLimite.y) p.y -= 2f * metadeDoLimite.y;
                    if (p.y < -metadeDoLimite.y) p.y += 2f * metadeDoLimite.y;
                }
                m.localPosition = p;
            }
        }
    }
}
