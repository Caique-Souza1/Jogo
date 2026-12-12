using UnityEngine;

namespace Exemplos2D
{
    /// <summary>Desenha uma mola em zigue-zague entre dois pontos (só visual; a força vem do SpringJoint2D).</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class DesenhoMola : MonoBehaviour
    {
        public Transform baixo; public Vector2 localBaixo;
        public Transform cima; public Vector2 localCima;
        public int voltas = 8;
        public float amplitude = 0.2f;
        public float largura = 0.07f;
        public Color cor = new Color(0.15f, 0.15f, 0.2f);

        LineRenderer lr;

        void Awake()
        {
            lr = GetComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.startWidth = lr.endWidth = largura;
            lr.startColor = lr.endColor = cor;
            lr.sortingOrder = 5;
            if (lr.sharedMaterial == null) lr.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        }

        void LateUpdate()
        {
            if (baixo == null || cima == null) return;
            Vector3 a = baixo.TransformPoint(localBaixo);
            Vector3 b = cima.TransformPoint(localCima);
            Vector3 dir = b - a;
            float len = dir.magnitude;
            Vector3 n = len > 1e-4f ? new Vector3(-dir.y, dir.x, 0f) / len : Vector3.right;

            int pts = voltas * 2 + 2;
            lr.positionCount = pts;
            lr.SetPosition(0, a);
            for (int i = 1; i < pts - 1; i++)
            {
                float t = i / (float)(pts - 1);
                lr.SetPosition(i, a + dir * t + n * amplitude * ((i % 2 == 0) ? 1f : -1f));
            }
            lr.SetPosition(pts - 1, b);
        }
    }
}
