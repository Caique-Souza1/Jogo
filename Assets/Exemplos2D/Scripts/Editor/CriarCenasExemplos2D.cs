using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Exemplos2D.EditorTools
{
    /// <summary>
    /// Menu "Exemplos 2D": cria as cenas Joints2D e Effectors2D com 4 exemplos cada (grade 2x2).
    /// Usa o sprite Assets/Exemplos2D/Sprites/Protagonista.png como personagem.
    /// </summary>
    public static class CriarCenasExemplos2D
    {
        const string Raiz = "Assets/Exemplos2D";
        const float LarguraCel = 10f, AlturaCel = 5.625f;

        static Sprite spQuad, spCirc, spProt;
        static Material matSprite;
        static PhysicsMaterial2D matAderente;

        // ---------------------------------------------------------------- menu
        [MenuItem("Exemplos 2D/Criar cenas (Joints e Effectors)")]
        public static void CriarTudo()
        {
            PrepararAssets();
            CriarCenaJoints();
            CriarCenaEffectors();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Exemplos 2D] Cenas criadas em " + Raiz + "/Cenas (Joints2D e Effectors2D).");
        }

        [MenuItem("Exemplos 2D/Gravar frames - Joints2D")]
        public static void GravarJoints() { Gravar("Joints2D"); }

        [MenuItem("Exemplos 2D/Gravar frames - Effectors2D")]
        public static void GravarEffectors() { Gravar("Effectors2D"); }

        static void Gravar(string cena)
        {
            EditorSceneManager.OpenScene(Raiz + "/Cenas/" + cena + ".unity", OpenSceneMode.Single);
            var g = Object.FindAnyObjectByType<GravadorDeFrames>();
            if (g == null) { Debug.LogError("GravadorDeFrames não encontrado."); return; }
            g.gravar = true;
            g.duracao = 16f;
            g.pasta = "Recordings/" + cena;
            EditorApplication.isPlaying = true;
        }

        // ---------------------------------------------------------------- assets
        static void PrepararAssets()
        {
            Directory.CreateDirectory(Raiz + "/Sprites");
            Directory.CreateDirectory(Raiz + "/Cenas");
            Directory.CreateDirectory(Raiz + "/Fisica");

            spQuad = SpritePng("Quadrado", 16, 16, 16f, (x, y) => 1f);
            spCirc = SpritePng("Circulo", 128, 128, 128f, (x, y) =>
            {
                float dx = x - 63.5f, dy = y - 63.5f;
                return Mathf.Clamp01(63.5f - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
            });

            string pp = Raiz + "/Sprites/Protagonista.png";
            if (File.Exists(pp))
            {
                AssetDatabase.ImportAsset(pp, ImportAssetOptions.ForceSynchronousImport);
                var ti = (TextureImporter)AssetImporter.GetAtPath(pp);
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.spritePixelsPerUnit = 278f / 1.1f;      // protagonista com 1,1 unidade de altura
                ti.filterMode = FilterMode.Bilinear;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
                spProt = AssetDatabase.LoadAssetAtPath<Sprite>(pp);
            }
            if (spProt == null) Debug.LogWarning("Protagonista.png não encontrado: usando quadrado no lugar.");

            matSprite = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");

            string mp = Raiz + "/Fisica/Aderente.physicsMaterial2D";
            matAderente = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(mp);
            if (matAderente == null)
            {
                matAderente = new PhysicsMaterial2D("Aderente") { friction = 0.9f, bounciness = 0f };
                AssetDatabase.CreateAsset(matAderente, mp);
            }
        }

        static Sprite SpritePng(string nome, int w, int h, float ppu, System.Func<int, int, float> alfa)
        {
            string path = Raiz + "/Sprites/" + nome + ".png";
            if (!File.Exists(path))
            {
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                var px = new Color[w * h];
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        px[y * w + x] = new Color(1f, 1f, 1f, alfa(x, y));
                tex.SetPixels(px);
                tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
            }
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = ppu;
            ti.filterMode = FilterMode.Bilinear;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // ---------------------------------------------------------------- helpers de construção
        static Color C(float r, float g, float b, float a = 1f) { return new Color(r, g, b, a); }
        static readonly Color Cinza = new Color(0.35f, 0.37f, 0.42f);
        static readonly Color Madeira = new Color(0.72f, 0.5f, 0.28f);
        static readonly Color Laranja = new Color(0.95f, 0.55f, 0.15f);
        static readonly Color Vermelho = new Color(0.8f, 0.22f, 0.2f);
        static readonly Color Escuro = new Color(0.15f, 0.16f, 0.2f);

        static Scene NovaCena(out Transform camTransform)
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = AlturaCel;            // 2 células de altura (2 x 5,625 = 11,25 => meia altura 5,625)
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.1f, 0.11f, 0.14f);
            cam.transform.position = new Vector3(0f, 0f, -10f);
            go.AddComponent<AudioListener>();
            go.AddComponent<GravadorDeFrames>();
            camTransform = go.transform;
            return cena;
        }

        static Transform NovaCelula(string nome, int coluna, int linha, string titulo, string detalhes)
        {
            var go = new GameObject(nome);
            go.transform.position = new Vector3((coluna == 0 ? -1 : 1) * LarguraCel / 2f, (linha == 0 ? 1 : -1) * AlturaCel / 2f, 0f);
            // fundo do painel
            Visual("Fundo", go.transform, Vector2.zero, new Vector2(LarguraCel - 0.1f, AlturaCel - 0.1f), new Color(0.93f, 0.95f, 0.98f), -10);
            // chão + paredes invisíveis + teto
            Caixa("Chao", go.transform, new Vector2(0f, -2.45f), new Vector2(9.8f, 0.3f), Cinza, RigidbodyType2D.Static, 1f, 0f, true, 0, null, true, false);
            Caixa("ParedeE", go.transform, new Vector2(-4.95f, 0f), new Vector2(0.1f, 5.6f), Cinza, null, 1f, 0f, true, 0, null, false);
            Caixa("ParedeD", go.transform, new Vector2(4.95f, 0f), new Vector2(0.1f, 5.6f), Cinza, null, 1f, 0f, true, 0, null, false);
            Caixa("Teto", go.transform, new Vector2(0f, 2.8f), new Vector2(9.8f, 0.1f), Cinza, null, 1f, 0f, true, 0, null, false);

            var r = go.AddComponent<RotuloNaTela>();
            r.titulo = titulo;
            r.detalhes = detalhes;
            var ciclo = go.AddComponent<CicloDeReinicio>();
            ciclo.intervalo = 8f;
            return go.transform;
        }

        static GameObject Visual(string nome, Transform pai, Vector2 pos, Vector2 tam, Color cor, int ordem)
        {
            var go = new GameObject(nome);
            go.transform.SetParent(pai, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(tam.x, tam.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spQuad; sr.color = cor; sr.sortingOrder = ordem; sr.sharedMaterial = matSprite;
            return go;
        }

        static GameObject VisualCirculo(string nome, Transform pai, Vector2 pos, float diametro, Color cor, int ordem)
        {
            var go = new GameObject(nome);
            go.transform.SetParent(pai, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(diametro, diametro, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spCirc; sr.color = cor; sr.sortingOrder = ordem; sr.sharedMaterial = matSprite;
            return go;
        }

        /// Cria um corpo retangular. tipo == null => sem Rigidbody2D (colisor estático puro).
        static GameObject Caixa(string nome, Transform pai, Vector2 pos, Vector2 tam, Color cor, RigidbodyType2D? tipo,
                                float massa = 1f, float rotZ = 0f, bool colisor = true, int ordem = 1,
                                PhysicsMaterial2D mat = null, bool visivel = true, bool _unused = false)
        {
            var go = new GameObject(nome);
            go.transform.SetParent(pai, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, 0f, rotZ);
            if (colisor)
            {
                var bc = go.AddComponent<BoxCollider2D>();
                bc.size = tam;
                if (mat != null) bc.sharedMaterial = mat;
            }
            if (tipo.HasValue) ConfigurarCorpo(go, tipo.Value, massa);
            if (visivel) Visual("Visual", go.transform, Vector2.zero, tam, cor, ordem);
            return go;
        }

        static GameObject Bola(string nome, Transform pai, Vector2 pos, float diametro, Color cor, RigidbodyType2D tipo,
                               float massa = 1f, int ordem = 2, PhysicsMaterial2D mat = null)
        {
            var go = new GameObject(nome);
            go.transform.SetParent(pai, false);
            go.transform.localPosition = pos;
            var cc = go.AddComponent<CircleCollider2D>();
            cc.radius = diametro / 2f;
            if (mat != null) cc.sharedMaterial = mat;
            ConfigurarCorpo(go, tipo, massa);
            VisualCirculo("Visual", go.transform, Vector2.zero, diametro, cor, ordem);
            return go;
        }

        static void ConfigurarCorpo(GameObject go, RigidbodyType2D tipo, float massa)
        {
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = tipo;
            if (tipo == RigidbodyType2D.Dynamic)
            {
                rb.mass = massa;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            }
        }

        static GameObject Protagonista(Transform pai, Vector2 pos, float massa)
        {
            var go = new GameObject("Protagonista");
            go.transform.SetParent(pai, false);
            go.transform.localPosition = pos;
            var cap = go.AddComponent<CapsuleCollider2D>();
            cap.size = new Vector2(0.30f, 1.04f);
            cap.direction = CapsuleDirection2D.Vertical;
            cap.sharedMaterial = matAderente;
            ConfigurarCorpo(go, RigidbodyType2D.Dynamic, massa);
            Rb(go).constraints = RigidbodyConstraints2D.FreezeRotation;   // mantém o personagem em pé

            var v = new GameObject("Visual");
            v.transform.SetParent(go.transform, false);
            var sr = v.AddComponent<SpriteRenderer>();
            sr.sprite = spProt != null ? spProt : spQuad;
            if (spProt == null) v.transform.localScale = new Vector3(0.35f, 1.1f, 1f);
            sr.sortingOrder = 10;
            sr.sharedMaterial = matSprite;
            return go;
        }

        static Rigidbody2D Rb(GameObject go) { return go.GetComponent<Rigidbody2D>(); }

        static LineRenderer NovaLinha(string nome, Transform pai)
        {
            var go = new GameObject(nome);
            go.transform.SetParent(pai, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = matSprite;
            lr.useWorldSpace = true;
            lr.sortingOrder = 5;
            return lr;
        }

        static void Salvar(Scene cena, string nome)
        {
            EditorSceneManager.SaveScene(cena, Raiz + "/Cenas/" + nome + ".unity");
        }

        // ================================================================ JOINTS
        static void CriarCenaJoints()
        {
            Transform cam;
            var cena = NovaCena(out cam);

            // ---------- 1) HingeJoint2D : gangorra (limites de ângulo)
            var c = NovaCelula("Joint_Hinge_Gangorra", 0, 0, "HingeJoint2D - Gangorra",
                "Prende a tábua num ponto e deixa girar (dobradiça).\nUse Limits: ângulo -15° a +15°. Âncora no centro da tábua.\nO peso do protagonista inclina a tábua até o limite.");
            Caixa("Apoio", c, new Vector2(0f, -1.9f), new Vector2(0.5f, 0.8f), new Color(0.45f, 0.3f, 0.2f), null, 1f, 0f, false, 0);
            var tabua = Caixa("Tabua", c, new Vector2(0f, -1.4f), new Vector2(6f, 0.2f), Madeira, RigidbodyType2D.Dynamic, 2f, 0f, true, 1, matAderente);
            var hinge = tabua.AddComponent<HingeJoint2D>();
            hinge.anchor = Vector2.zero;
            hinge.autoConfigureConnectedAnchor = true;
            hinge.useLimits = true;
            hinge.limits = new JointAngleLimits2D { min = -15f, max = 15f };
            Protagonista(c, new Vector2(-2.6f, 0.9f), 1.5f);
            Caixa("Caixa", c, new Vector2(2.4f, -1.0f), new Vector2(0.6f, 0.6f), Laranja, RigidbodyType2D.Dynamic, 0.8f, 0f, true, 2, matAderente);

            // ---------- 2) DistanceJoint2D : pêndulo (distância fixa)
            c = NovaCelula("Joint_Distance_Pendulo", 1, 0, "DistanceJoint2D - Pêndulo",
                "Mantém dois pontos a uma distância fixa (haste/corda).\nDistance = 2,6 | Max Distance Only desligado (haste rígida).\nO protagonista balança e derruba as caixas.");
            var viga = Caixa("Viga", c, new Vector2(0f, 2.55f), new Vector2(3f, 0.15f), Cinza, RigidbodyType2D.Static, 1f, 0f, false, 1);
            Visual("VigaVisual", viga.transform, Vector2.zero, new Vector2(3f, 0.15f), Cinza, 1);
            var pend = Protagonista(c, new Vector2(-3.19f, 0.53f), 1.5f);
            var dist = pend.AddComponent<DistanceJoint2D>();
            dist.connectedBody = Rb(viga);
            dist.autoConfigureConnectedAnchor = false;
            dist.anchor = new Vector2(0f, 0.35f);
            dist.connectedAnchor = Vector2.zero;
            dist.autoConfigureDistance = false;
            dist.distance = 2.6f;
            dist.maxDistanceOnly = false;
            var corda = NovaLinha("Corda", c).gameObject.AddComponent<LinhaEntre>();
            corda.pontoA = viga.transform; corda.localA = Vector2.zero;
            corda.pontoB = pend.transform; corda.localB = new Vector2(0f, 0.35f);
            Caixa("Prateleira", c, new Vector2(2.4f, -0.6f), new Vector2(2.3f, 0.2f), new Color(0.45f, 0.3f, 0.2f), RigidbodyType2D.Static, 1f, 0f, true, 1);
            Caixa("PernaPrateleira", c, new Vector2(3.3f, -1.5f), new Vector2(0.25f, 1.6f), new Color(0.45f, 0.3f, 0.2f), null, 1f, 0f, true, 0);
            Caixa("Caixa1", c, new Vector2(1.6f, -0.25f), new Vector2(0.5f, 0.5f), Laranja, RigidbodyType2D.Dynamic, 0.6f, 0f, true, 2, matAderente);
            Caixa("Caixa2", c, new Vector2(1.6f, 0.25f), new Vector2(0.5f, 0.5f), Laranja, RigidbodyType2D.Dynamic, 0.6f, 0f, true, 2, matAderente);
            Caixa("Caixa3", c, new Vector2(2.2f, -0.25f), new Vector2(0.5f, 0.5f), Laranja, RigidbodyType2D.Dynamic, 0.6f, 0f, true, 2, matAderente);

            // ---------- 3) SpringJoint2D : trampolim (mola)
            c = NovaCelula("Joint_Spring_Trampolim", 0, 1, "SpringJoint2D - Trampolim",
                "Liga dois pontos por uma mola elástica.\nDistance = 1,1 | Frequency = 2 Hz | Damping Ratio = 0,15\nA plataforma só sobe e desce (X e rotação congelados).");
            var baseT = Caixa("Base", c, new Vector2(0f, -2.2f), new Vector2(2.6f, 0.2f), Cinza, RigidbodyType2D.Static, 1f, 0f, true, 1);
            var plat = Caixa("Plataforma", c, new Vector2(0f, -1.0f), new Vector2(2.4f, 0.2f), Laranja, RigidbodyType2D.Dynamic, 1f, 0f, true, 1, matAderente);
            Rb(plat).constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
            var mola = plat.AddComponent<SpringJoint2D>();
            mola.connectedBody = Rb(baseT);
            mola.autoConfigureConnectedAnchor = false;
            mola.anchor = new Vector2(0f, -0.1f);
            mola.connectedAnchor = new Vector2(0f, 0.1f);
            mola.autoConfigureDistance = false;
            mola.distance = 1.1f;
            mola.frequency = 2f;
            mola.dampingRatio = 0.15f;
            var desenho = NovaLinha("DesenhoDaMola", c).gameObject.AddComponent<DesenhoMola>();
            desenho.baixo = baseT.transform; desenho.localBaixo = new Vector2(0f, 0.1f);
            desenho.cima = plat.transform; desenho.localCima = new Vector2(0f, -0.1f);
            Protagonista(c, new Vector2(0.3f, 1.4f), 1.5f);

            // ---------- 4) WheelJoint2D : carrinho com suspensão e motor
            c = NovaCelula("Joint_Wheel_Carrinho", 1, 1, "WheelJoint2D - Carrinho",
                "Roda com suspensão (mola) e motor.\nSuspension: Frequency 4 Hz, Damping Ratio 0,7, Angle 90°\nMotor: Speed -180°/s, Max Torque 30 (nas duas rodas).");
            Caixa("Lombada1", c, new Vector2(-1.5f, -2.3f), new Vector2(0.5f, 0.5f), Cinza, null, 1f, 45f, true, 1);
            Caixa("Rampa", c, new Vector2(1.6f, -2.2f), new Vector2(1.8f, 0.15f), Cinza, null, 1f, 12f, true, 1);
            Caixa("Lombada2", c, new Vector2(3.1f, -2.3f), new Vector2(0.5f, 0.5f), Cinza, null, 1f, 45f, true, 1);
            var chassi = Caixa("Chassi", c, new Vector2(-4f, -1.7f), new Vector2(1.8f, 0.3f), Vermelho, RigidbodyType2D.Dynamic, 2f, 0f, true, 3, matAderente);
            float[] rx = { -0.65f, 0.65f };
            for (int i = 0; i < 2; i++)
            {
                var roda = Bola(i == 0 ? "RodaTras" : "RodaFrente", c, new Vector2(-4f + rx[i], -1.98f), 0.64f, Escuro, RigidbodyType2D.Dynamic, 0.5f, 3, matAderente);
                Visual("Raio", roda.transform, Vector2.zero, new Vector2(0.5f, 0.07f), new Color(0.85f, 0.85f, 0.9f), 4);
                var w = chassi.AddComponent<WheelJoint2D>();
                w.connectedBody = Rb(roda);
                w.autoConfigureConnectedAnchor = false;
                w.anchor = new Vector2(rx[i], -0.28f);
                w.connectedAnchor = Vector2.zero;
                w.suspension = new JointSuspension2D { frequency = 4f, dampingRatio = 0.7f, angle = 90f };
                w.useMotor = true;
                w.motor = new JointMotor2D { motorSpeed = -180f, maxMotorTorque = 30f };
            }
            Protagonista(c, new Vector2(-4f, -1.0f), 1.5f);

            // câmera: sem nada a ajustar
            Salvar(cena, "Joints2D");
        }

        // ================================================================ EFFECTORS
        static void CriarCenaEffectors()
        {
            Transform cam;
            var cena = NovaCena(out cam);

            // ---------- 1) AreaEffector2D : corrente de ar
            var c = NovaCelula("Effector_Area_Vento", 0, 0, "AreaEffector2D - Corrente de ar",
                "Aplica uma força numa direção dentro da área (trigger).\nForce Angle = 90° (global) | Force Magnitude = 20 | Linear Damping = 3\nO protagonista e as bolas pairam na borda da área; a caixa pesada não sobe.");
            var zona = new GameObject("ZonaDeVento");
            zona.transform.SetParent(c, false);
            zona.transform.localPosition = new Vector2(0f, -0.65f);
            var zc = zona.AddComponent<BoxCollider2D>();
            zc.size = new Vector2(2.4f, 3.3f);
            zc.isTrigger = true;
            zc.usedByEffector = true;
            var area = zona.AddComponent<AreaEffector2D>();
            area.useGlobalAngle = true;
            area.forceAngle = 90f;
            area.forceMagnitude = 20f;
            area.forceVariation = 0f;
            area.linearDamping = 3f;
            area.angularDamping = 1f;
            Visual("Visual", zona.transform, Vector2.zero, new Vector2(2.4f, 3.3f), new Color(0.45f, 0.8f, 1f, 0.28f), 20);
            var fluxo = new GameObject("FluxoVisual");
            fluxo.transform.SetParent(zona.transform, false);
            for (int i = 0; i < 8; i++)
                Visual("Marca" + i, fluxo.transform, new Vector2(((i % 3) - 1) * 0.7f, -1.65f + i * 0.4f), new Vector2(0.08f, 0.3f), new Color(1f, 1f, 1f, 0.8f), 21);
            var mov = fluxo.AddComponent<MarcasEmMovimento>();
            mov.direcao = Vector2.up; mov.velocidade = 2.5f; mov.metadeDoLimite = new Vector2(0f, 1.65f);
            Protagonista(c, new Vector2(0f, -1.7f), 1.5f);
            Bola("Balao1", c, new Vector2(-0.6f, -2.0f), 0.45f, new Color(0.9f, 0.3f, 0.5f), RigidbodyType2D.Dynamic, 1.0f);
            Bola("Balao2", c, new Vector2(0.7f, -2.0f), 0.45f, new Color(0.3f, 0.7f, 0.4f), RigidbodyType2D.Dynamic, 1.0f);
            Caixa("CaixaPesada", c, new Vector2(0.2f, -1.2f), new Vector2(0.5f, 0.5f), Cinza, RigidbodyType2D.Dynamic, 3.5f, 0f, true, 2, matAderente);

            // ---------- 2) BuoyancyEffector2D : água
            c = NovaCelula("Effector_Buoyancy_Agua", 1, 0, "BuoyancyEffector2D - Água",
                "Simula um fluido: o que é menos denso que a água flutua.\nDensity = 2 | Surface Level = 0 | Linear Damping = 5\nProtagonista e caixa de madeira boiam; a caixa de metal afunda.");
            Caixa("ParedePiscinaE", c, new Vector2(-3.1f, -1.2f), new Vector2(0.2f, 2.2f), Cinza, null, 1f, 0f, true, 1);
            Caixa("ParedePiscinaD", c, new Vector2(3.1f, -1.2f), new Vector2(0.2f, 2.2f), Cinza, null, 1f, 0f, true, 1);
            var agua = new GameObject("Agua");
            agua.transform.SetParent(c, false);
            agua.transform.localPosition = new Vector2(0f, -0.1f);        // superfície da água
            var ac = agua.AddComponent<BoxCollider2D>();
            ac.size = new Vector2(6f, 2.2f);
            ac.offset = new Vector2(0f, -1.1f);
            ac.isTrigger = true;
            ac.usedByEffector = true;
            var boia = agua.AddComponent<BuoyancyEffector2D>();
            boia.density = 2f;
            boia.surfaceLevel = 0f;
            boia.linearDamping = 5f;
            boia.angularDamping = 2f;
            boia.flowMagnitude = 0f;
            boia.flowAngle = 0f;
            boia.flowVariation = 0f;
            Visual("Visual", agua.transform, new Vector2(0f, -1.1f), new Vector2(6f, 2.2f), new Color(0.2f, 0.5f, 0.9f, 0.45f), 20);
            Protagonista(c, new Vector2(-1.0f, 0.9f), 0.45f);
            Caixa("CaixaMadeira", c, new Vector2(1.2f, 0.9f), new Vector2(0.6f, 0.6f), Madeira, RigidbodyType2D.Dynamic, 0.4f, 0f, true, 2, matAderente);
            Caixa("CaixaMetal", c, new Vector2(0.2f, 1.6f), new Vector2(0.5f, 0.5f), Cinza, RigidbodyType2D.Dynamic, 2.5f, 0f, true, 2, matAderente);
            Bola("Bola", c, new Vector2(-2.0f, 1.2f), 0.5f, new Color(0.9f, 0.3f, 0.5f), RigidbodyType2D.Dynamic, 0.15f);

            // ---------- 3) PointEffector2D : atrair / explodir
            c = NovaCelula("Effector_Point_Explosao", 0, 1, "PointEffector2D - Imã e explosão",
                "Atrai ou repele objetos a partir de um ponto.\nForce Mode = Constant | Magnitude: -16 (atrai) e +40 (explode)\nUm script alterna: atrai 3,5 s, explode 0,25 s, desliga.");
            var bomba = Bola("Bomba", c, new Vector2(0f, -2.0f), 0.6f, new Color(0.3f, 0.3f, 0.35f), RigidbodyType2D.Static, 1f, 3);
            Object.DestroyImmediate(bomba.GetComponent<CircleCollider2D>());
            var zp = new GameObject("ZonaPonto");
            zp.transform.SetParent(c, false);
            zp.transform.localPosition = new Vector2(0f, -1.9f);
            var pc = zp.AddComponent<CircleCollider2D>();
            pc.radius = 3.4f;
            pc.isTrigger = true;
            pc.usedByEffector = true;
            var ponto = zp.AddComponent<PointEffector2D>();
            ponto.forceSource = EffectorSelection2D.Collider;
            ponto.forceTarget = EffectorSelection2D.Rigidbody;
            ponto.forceMode = EffectorForceMode2D.Constant;
            ponto.forceMagnitude = -16f;
            ponto.forceVariation = 0f;
            ponto.distanceScale = 1f;
            ponto.linearDamping = 0.8f;
            ponto.angularDamping = 0.5f;
            VisualCirculo("Visual", zp.transform, Vector2.zero, 6.8f, new Color(1f, 0.4f, 0.3f, 0.12f), -5);
            var ciclo = zp.AddComponent<PointEffectorCiclo>();
            ciclo.efeito = ponto;
            ciclo.visualDaBomba = bomba.GetComponentInChildren<SpriteRenderer>();
            Protagonista(c, new Vector2(-2.3f, -1.7f), 1.5f);
            Caixa("Caixa1", c, new Vector2(1.5f, -2.0f), new Vector2(0.5f, 0.5f), Laranja, RigidbodyType2D.Dynamic, 0.8f, 0f, true, 2, matAderente);
            Caixa("Caixa2", c, new Vector2(2.3f, -2.0f), new Vector2(0.5f, 0.5f), Madeira, RigidbodyType2D.Dynamic, 0.8f, 0f, true, 2, matAderente);
            Caixa("Caixa3", c, new Vector2(2.3f, -1.5f), new Vector2(0.5f, 0.5f), Laranja, RigidbodyType2D.Dynamic, 0.8f, 0f, true, 2, matAderente);
            Bola("Bola1", c, new Vector2(-1.0f, -2.0f), 0.5f, new Color(0.9f, 0.3f, 0.5f), RigidbodyType2D.Dynamic, 0.8f);
            Bola("Bola2", c, new Vector2(-0.4f, -1.6f), 0.5f, new Color(0.3f, 0.7f, 0.4f), RigidbodyType2D.Dynamic, 0.8f);

            // ---------- 4) SurfaceEffector2D : esteira
            c = NovaCelula("Effector_Surface_Esteira", 1, 1, "SurfaceEffector2D - Esteira",
                "Faz a superfície do colisor puxar quem está em cima.\nSpeed = 1,6 | Force Scale = 0,5 | Use Friction ligado\nO colisor NÃO é trigger (Used By Effector ligado).");
            var esteira = Caixa("Esteira", c, new Vector2(0f, -1.3f), new Vector2(7f, 0.35f), Cinza, null, 1f, 0f, true, 1);
            esteira.GetComponent<BoxCollider2D>().usedByEffector = true;
            var surf = esteira.AddComponent<SurfaceEffector2D>();
            surf.speed = 1.6f;
            surf.speedVariation = 0f;
            surf.forceScale = 0.5f;
            surf.useContactForce = false;
            surf.useFriction = true;
            surf.useBounce = false;
            var marcas = new GameObject("Marcas");
            marcas.transform.SetParent(esteira.transform, false);
            for (int i = 0; i < 14; i++)
                Visual("Marca" + i, marcas.transform, new Vector2(-3.5f + 0.25f + i * 0.5f, 0.06f), new Vector2(0.18f, 0.06f), new Color(0.9f, 0.9f, 0.3f), 3);
            var mm = marcas.AddComponent<MarcasEmMovimento>();
            mm.direcao = Vector2.right; mm.metadeDoLimite = new Vector2(3.5f, 0f); mm.esteira = surf;
            VisualCirculo("RoloE", c, new Vector2(-3.5f, -1.3f), 0.4f, Escuro, 2);
            VisualCirculo("RoloD", c, new Vector2(3.5f, -1.3f), 0.4f, Escuro, 2);
            Protagonista(c, new Vector2(-3.0f, -0.5f), 1.5f);
            Caixa("Caixa1", c, new Vector2(-2.0f, -0.7f), new Vector2(0.5f, 0.5f), Laranja, RigidbodyType2D.Dynamic, 0.6f, 0f, true, 2, matAderente);
            Bola("Bola", c, new Vector2(-0.8f, -0.8f), 0.4f, new Color(0.9f, 0.3f, 0.5f), RigidbodyType2D.Dynamic, 0.4f);
            Caixa("Caixa2", c, new Vector2(0.5f, -0.7f), new Vector2(0.5f, 0.5f), Madeira, RigidbodyType2D.Dynamic, 0.6f, 0f, true, 2, matAderente);

            Salvar(cena, "Effectors2D");
        }
    }
}
