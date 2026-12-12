using UnityEngine;

namespace Exemplos2D
{
    /// <summary>Desenha uma linha (corda/haste) entre dois pontos locais de dois objetos.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class LinhaEntre : MonoBehaviour
    {
        public Transform pontoA; public Vector2 localA;
        public Transform pontoB; public Vector2 localB;
        public float largura = 0.06f;
        public Color cor = new Color(0.25f, 0.18f, 0.1f);

        LineRenderer lr;

        void Awake()
        {
            lr = GetComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.positionCount = 2;
            lr.startWidth = lr.endWidth = largura;
            lr.startColor = lr.endColor = cor;
            lr.sortingOrder = 5;
            if (lr.sharedMaterial == null) lr.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        }

        void LateUpdate()
        {
            if (pontoA == null || pontoB == null) return;
            lr.SetPosition(0, pontoA.TransformPoint(localA));
            lr.SetPosition(1, pontoB.TransformPoint(localB));
        }
    }
}
