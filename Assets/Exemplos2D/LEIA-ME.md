# Exemplos 2D: Joints e Effectors (Unity 6000.6.4f1, 2D URP)

Como usar
1. Menu **Exemplos 2D > Criar cenas (Joints e Effectors)**. Cria `Cenas/Joints2D` e `Cenas/Effectors2D`.
2. Abra uma das cenas e aperte Play (aba Game).
3. Para gravar quadros (JPG em `Recordings/<cena>` na raiz do projeto): **Exemplos 2D > Gravar frames**. Cada cena grava 16 s a 50 fps; depois monte o vídeo com ffmpeg:
   `ffmpeg -framerate 50 -i Recordings/Joints2D/frame_%05d.jpg -c:v libx264 -pix_fmt yuv420p joints.mp4`

Cada cena tem 4 painéis. Os exemplos reiniciam sozinhos a cada 8 s.

## Joints (Joints2D)
| Painel | Componente | Parâmetros principais |
|---|---|---|
| Gangorra | HingeJoint2D | Use Limits, ângulo -15° a +15°, âncora no centro da tábua |
| Pêndulo | DistanceJoint2D | Distance 2,6, Max Distance Only desligado (haste rígida) |
| Trampolim | SpringJoint2D | Distance 1,1, Frequency 2 Hz, Damping Ratio 0,15 |
| Carrinho | WheelJoint2D (x2) | Suspension: 4 Hz, damping 0,7, ângulo 90°. Motor: -180°/s, torque máx. 30 |

## Effectors (Effectors2D)
| Painel | Componente | Parâmetros principais |
|---|---|---|
| Corrente de ar | AreaEffector2D | Collider trigger, Force Angle 90° (global), Magnitude 20, Linear Damping 3 |
| Água | BuoyancyEffector2D | Collider trigger, Density 2, Surface Level 0, Linear Damping 5 |
| Ímã e explosão | PointEffector2D | Collider trigger, Force Mode Constant. Magnitude -16 atrai, +40 repele (explosão) |
| Esteira | SurfaceEffector2D | Collider NÃO trigger, Used By Effector, Speed 1,6, Force Scale 0,5 |

Observações medidas na Unity 6000.6.4f1
- No PointEffector2D, Force Magnitude **positivo repele** e **negativo atrai**.
- No SurfaceEffector2D, Speed positivo move para a **direita**.
- Em Unity 6 o amortecimento usa `linearDamping` e `angularDamping` (antes: drag).
- No HingeJoint2D os limites são `JointAngleLimits2D.min` e `.max`.
- Joints com âncoras não devem ter Transform escalado: os colisores têm tamanho explícito e o sprite fica num filho "Visual".

## Arquivos
- `Scripts/Editor/CriarCenasExemplos2D.cs`: monta as duas cenas e importa os sprites.
- `Scripts/CicloDeReinicio.cs`, `RotuloNaTela.cs`, `LinhaEntre.cs`, `DesenhoMola.cs`, `MarcasEmMovimento.cs`, `PointEffectorCiclo.cs`, `GravadorDeFrames.cs`: apoio visual e gravação.
- `Sprites/Protagonista.png`: sprite do protagonista (Figura 6), com fundo transparente.
