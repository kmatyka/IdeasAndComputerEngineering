using UnityEngine;

namespace Battleships.Visuals
{
    /// <summary>
    /// Kafelkowana (bezszwowa) mapa normalnych zmarszczek wody, generowana w kodzie
    /// zamiast trzymania pliku PNG w repozytorium (bez Git LFS i bez licencji).
    /// Suma fal sinusoidalnych o całkowitych wektorach falowych, dzięki czemu brzegi
    /// tekstury idealnie do siebie pasują. Stałe ziarno = zawsze ta sama tekstura.
    /// </summary>
    public static class WaterNormalMap
    {
        private const int Size = 256;
        private const int WaveCount = 56;
        private const float Strength = 0.035f;
        private const int Seed = 1337;

        private static Texture2D cached;

        /// <summary>Zwraca wspólną teksturę (tworzy ją przy pierwszym użyciu).</summary>
        public static Texture2D Get()
        {
            if (cached == null) cached = Generate();
            return cached;
        }

        private static Texture2D Generate()
        {
            var rng = new System.Random(Seed);
            var kx = new float[WaveCount];
            var ky = new float[WaveCount];
            var amp = new float[WaveCount];
            var phase = new float[WaveCount];
            for (int i = 0; i < WaveCount; i++)
            {
                int x, y;
                do
                {
                    x = rng.Next(-14, 15);
                    y = rng.Next(-14, 15);
                } while (x * x + y * y < 4);

                kx[i] = x;
                ky[i] = y;
                float len = Mathf.Sqrt(x * x + y * y);
                amp[i] = (float)(0.5 + rng.NextDouble()) / Mathf.Pow(len, 1.6f);
                phase[i] = (float)(rng.NextDouble() * System.Math.PI * 2.0);
            }

            var pixels = new Color32[Size * Size];
            for (int py = 0; py < Size; py++)
            {
                for (int px = 0; px < Size; px++)
                {
                    float u = px / (float)Size;
                    float v = py / (float)Size;
                    float dx = 0f, dy = 0f;
                    for (int i = 0; i < WaveCount; i++)
                    {
                        float a = 2f * Mathf.PI * (kx[i] * u + ky[i] * v) + phase[i];
                        float c = Mathf.Cos(a) * amp[i] * 2f * Mathf.PI;
                        dx += c * kx[i];
                        dy += c * ky[i];
                    }

                    Vector3 n = new Vector3(-dx * Strength, -dy * Strength, 1f).normalized;
                    pixels[py * Size + px] = new Color32(
                        (byte)Mathf.RoundToInt((n.x * 0.5f + 0.5f) * 255f),
                        (byte)Mathf.RoundToInt((n.y * 0.5f + 0.5f) * 255f),
                        (byte)Mathf.RoundToInt((n.z * 0.5f + 0.5f) * 255f),
                        255); // alfa = 1, żeby UnpackNormal czytał normalną z kanałów RGB
                }
            }

            // Mapa normalnych musi być liniowa (bez korekcji sRGB).
            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, true, true)
            {
                name = "Zmarszczki wody (generowane)",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear,
                anisoLevel = 4,
                hideFlags = HideFlags.DontSave,
            };
            tex.SetPixels32(pixels);
            tex.Apply(true, true);
            return tex;
        }
    }
}
