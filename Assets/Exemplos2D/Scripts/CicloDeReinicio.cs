using System.Collections.Generic;
using UnityEngine;

namespace Exemplos2D
{
    /// <summary>
    /// Guarda a pose inicial de todos os Rigidbody2D dinâmicos (filhos deste objeto)
    /// e repete o exemplo a cada "intervalo" segundos.
    /// </summary>
    public class CicloDeReinicio : MonoBehaviour
    {
        public float intervalo = 8f;

        struct Pose { public Rigidbody2D rb; public Vector2 pos; public float rot; }
        readonly List<Pose> poses = new List<Pose>();
        float tempo;

        void Start()
        {
            foreach (var rb in GetComponentsInChildren<Rigidbody2D>())
            {
                if (rb.bodyType == RigidbodyType2D.Dynamic)
                    poses.Add(new Pose { rb = rb, pos = rb.position, rot = rb.rotation });
            }
        }

        void FixedUpdate()
        {
            tempo += Time.fixedDeltaTime;
            if (tempo >= intervalo - 1e-4f)
            {
                tempo = 0f;
                Reiniciar();
            }
        }

        public void Reiniciar()
        {
            foreach (var p in poses)
            {
                p.rb.position = p.pos;
                p.rb.rotation = p.rot;
                p.rb.linearVelocity = Vector2.zero;
                p.rb.angularVelocity = 0f;
            }
            Physics2D.SyncTransforms();
        }
    }
}
