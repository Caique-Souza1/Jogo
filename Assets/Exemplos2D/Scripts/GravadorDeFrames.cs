using System.Collections;
using System.IO;
using UnityEngine;

namespace Exemplos2D
{
    /// <summary>
    /// Grava a Game view em JPG quadro a quadro (tempo fixo de 1/fps) para montar um vídeo com ffmpeg.
    /// Ao terminar, sai do Play Mode. Deixe "gravar" desligado no uso normal.
    /// </summary>
    public class GravadorDeFrames : MonoBehaviour
    {
        public bool gravar = false;
        public float duracao = 24f;
        public int fps = 50;
        public string pasta = "Recordings/Cena";
        [Range(30, 100)] public int qualidadeJpg = 88;

        IEnumerator Start()
        {
            if (!gravar) yield break;
            Time.captureFramerate = fps;
            Directory.CreateDirectory(pasta);
            int total = Mathf.RoundToInt(duracao * fps);
            for (int n = 0; n < total; n++)
            {
                yield return new WaitForEndOfFrame();
                Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(pasta, "frame_" + n.ToString("00000") + ".jpg"), tex.EncodeToJPG(qualidadeJpg));
                Destroy(tex);
            }
            Time.captureFramerate = 0;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
