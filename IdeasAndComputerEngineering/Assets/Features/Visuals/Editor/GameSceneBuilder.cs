using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Random = System.Random;

namespace Battleships.Visuals.EditorTools
{
    /// <summary>
    /// Narzędzia zadania E-1: budowa sceny Game.unity (morze, światło, niebo, kamera)
    /// oraz zrzuty ekranu sceny do podglądu i prezentacji.
    ///
    /// Menu: ICE → Visuals → ...
    /// Z linii poleceń: -executeMethod Battleships.Visuals.EditorTools.GameSceneBuilder.BuildFromCommandLine
    /// </summary>
    public static class GameSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Game.unity";
        private const string Root = "Assets/Features/Visuals";
        private const string NormalMapPath = Root + "/Textures/WaterNormal.png";
        private const string WaterMaterialPath = Root + "/Materials/Water.mat";
        private const string SkyboxMaterialPath = Root + "/Materials/Skybox.mat";

        // Wspólna paleta sceny – mgła i horyzont muszą do siebie pasować.
        private static readonly Color HorizonColor = new Color(0.70f, 0.80f, 0.88f);
        private static readonly Color ZenithColor = new Color(0.30f, 0.53f, 0.82f);

        [MenuItem("ICE/Visuals/Utwórz scenę Game (E-1)")]
        public static void BuildFromMenu()
        {
            if (File.Exists(ScenePath) &&
                !EditorUtility.DisplayDialog("Scena istnieje",
                    ScenePath + " już istnieje. Utworzyć ją od nowa? Wszystkie zmiany w scenie zostaną utracone.",
                    "Utwórz od nowa", "Anuluj"))
            {
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
        }

        public static void BuildFromCommandLine()
        {
            bool force = Array.IndexOf(Environment.GetCommandLineArgs(), "-force") >= 0;
            if (File.Exists(ScenePath) && !force)
            {
                Debug.LogError("[E-1] " + ScenePath + " już istnieje. Dodaj -force, żeby utworzyć ją od nowa.");
                EditorApplication.Exit(1);
                return;
            }

            Build();
        }

        /// <summary>
        /// Buduje scenę od nowa, robi zrzuty i zamyka edytor (kod wyjścia 0 = sukces).
        /// -executeMethod ...GameSceneBuilder.BuildAndScreenshotFromCommandLine -screenshotDir &lt;folder&gt;
        /// </summary>
        public static void BuildAndScreenshotFromCommandLine()
        {
            int exitCode = 0;
            try
            {
                Build();
                ScreenshotFromCommandLine();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                exitCode = 1;
            }

            EditorApplication.Exit(exitCode);
        }

        private static void Build()
        {
            Texture2D normalMap = EnsureNormalMap();
            Material water = EnsureWaterMaterial(normalMap);
            Material skybox = EnsureSkyboxMaterial();
            ReportShaderErrors(water.shader);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // --- Światło -------------------------------------------------------
            var sunGo = new GameObject("Słońce");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.94f, 0.84f);
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.75f;
            sun.shadowBias = 0.04f;
            sun.shadowNormalBias = 0.3f;
            // Słońce nisko z przodu-lewej: daje odblask na wodzie za planszami
            // i cienie statków padające w stronę gracza.
            sunGo.transform.rotation = Quaternion.Euler(32f, 155f, 0f);
            // Powolne, delikatne zmiany światła w trakcie gry.
            sunGo.AddComponent<SunDrift>();

            // --- Otoczenie -----------------------------------------------------
            RenderSettings.skybox = skybox;
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.66f, 0.80f);
            RenderSettings.ambientEquatorColor = new Color(0.47f, 0.55f, 0.60f);
            RenderSettings.ambientGroundColor = new Color(0.12f, 0.20f, 0.26f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = HorizonColor;
            RenderSettings.fogDensity = 0.0065f;

            // --- Morze ---------------------------------------------------------
            var sea = new GameObject("Morze");
            sea.transform.position = new Vector3(0f, -0.3f, 0f);
            sea.AddComponent<MeshFilter>();
            var seaRenderer = sea.AddComponent<MeshRenderer>();
            seaRenderer.sharedMaterial = water;
            seaRenderer.shadowCastingMode = ShadowCastingMode.Off;
            seaRenderer.receiveShadows = true;
            seaRenderer.lightProbeUsage = LightProbeUsage.Off;
            seaRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            sea.AddComponent<WaterSurface>();

            // --- Kamera --------------------------------------------------------
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 40f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 800f;
            cam.allowHDR = true;
            cam.allowMSAA = true;
            // Cienie na wodzie (screen-space) wymagają tekstury głębi.
            cam.depthTextureMode = DepthTextureMode.Depth;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<BoardCameraRig>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[E-1] Zapisano scenę " + ScenePath);
        }

        // ------------------------------------------------------------------------
        // Zasoby
        // ------------------------------------------------------------------------

        /// <summary>
        /// Generuje kafelkowaną (bezszwową) mapę normalnych zmarszczek wody: suma
        /// fal sinusoidalnych o całkowitych wektorach falowych, dzięki czemu brzegi
        /// tekstury idealnie do siebie pasują. Własna tekstura – bez licencji zewnętrznych.
        /// </summary>
        private static Texture2D EnsureNormalMap()
        {
            if (!File.Exists(NormalMapPath))
            {
                const int size = 256;
                const int waveCount = 56;
                const float strength = 0.035f;
                var rng = new Random(1337);

                var kx = new float[waveCount];
                var ky = new float[waveCount];
                var amp = new float[waveCount];
                var phase = new float[waveCount];
                for (int i = 0; i < waveCount; i++)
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
                    phase[i] = (float)(rng.NextDouble() * Math.PI * 2.0);
                }

                var pixels = new Color32[size * size];
                for (int py = 0; py < size; py++)
                {
                    for (int px = 0; px < size; px++)
                    {
                        float u = px / (float)size;
                        float v = py / (float)size;
                        float dx = 0f, dy = 0f;
                        for (int i = 0; i < waveCount; i++)
                        {
                            float a = 2f * Mathf.PI * (kx[i] * u + ky[i] * v) + phase[i];
                            float c = Mathf.Cos(a) * amp[i] * 2f * Mathf.PI;
                            dx += c * kx[i];
                            dy += c * ky[i];
                        }

                        Vector3 n = new Vector3(-dx * strength, -dy * strength, 1f).normalized;
                        pixels[py * size + px] = new Color32(
                            (byte)Mathf.RoundToInt((n.x * 0.5f + 0.5f) * 255f),
                            (byte)Mathf.RoundToInt((n.y * 0.5f + 0.5f) * 255f),
                            (byte)Mathf.RoundToInt((n.z * 0.5f + 0.5f) * 255f),
                            255);
                    }
                }

                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
                tex.SetPixels32(pixels);
                tex.Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(NormalMapPath));
                File.WriteAllBytes(NormalMapPath, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(NormalMapPath);
            }

            var importer = (TextureImporter)AssetImporter.GetAtPath(NormalMapPath);
            if (importer.textureType != TextureImporterType.NormalMap || importer.wrapMode != TextureWrapMode.Repeat)
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.mipmapEnabled = true;
                importer.filterMode = FilterMode.Trilinear;
                importer.anisoLevel = 4;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(NormalMapPath);
        }

        private static Material EnsureWaterMaterial(Texture2D normalMap)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(WaterMaterialPath);
            if (mat == null)
            {
                var shader = Shader.Find("ICE/Visuals/Water");
                if (shader == null) throw new InvalidOperationException("Nie znaleziono shadera ICE/Visuals/Water.");
                mat = new Material(shader) { name = "Water" };
                Directory.CreateDirectory(Path.GetDirectoryName(WaterMaterialPath));
                AssetDatabase.CreateAsset(mat, WaterMaterialPath);
            }

            mat.SetTexture("_NormalMap", normalMap);
            mat.SetColor("_SkyHorizonColor", HorizonColor);
            mat.SetColor("_SkyZenithColor", ZenithColor);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material EnsureSkyboxMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(SkyboxMaterialPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Skybox/Procedural")) { name = "Skybox" };
                Directory.CreateDirectory(Path.GetDirectoryName(SkyboxMaterialPath));
                AssetDatabase.CreateAsset(mat, SkyboxMaterialPath);
            }

            mat.SetFloat("_SunDisk", 2f); // wysoka jakość tarczy słońca
            mat.SetFloat("_SunSize", 0.035f);
            mat.SetFloat("_SunSizeConvergence", 6f);
            mat.SetFloat("_AtmosphereThickness", 0.9f);
            mat.SetColor("_SkyTint", new Color(0.45f, 0.52f, 0.62f));
            mat.SetColor("_GroundColor", new Color(0.22f, 0.32f, 0.40f));
            mat.SetFloat("_Exposure", 1.2f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void ReportShaderErrors(Shader shader)
        {
            if (!ShaderUtil.ShaderHasError(shader)) return;
            foreach (var msg in ShaderUtil.GetShaderMessages(shader))
            {
                Debug.LogError("[E-1] Błąd shadera wody: " + msg.message + " (linia " + msg.line + ")");
            }
        }

        // ------------------------------------------------------------------------
        // Zrzuty ekranu
        // ------------------------------------------------------------------------

        [MenuItem("ICE/Visuals/Zrzut ekranu sceny Game")]
        public static void ScreenshotFromMenu()
        {
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Zrzuty"));
            RenderScreenshots(dir, withPreviewBoards: true);
            EditorUtility.RevealInFinder(dir);
        }

        /// <summary>
        /// -executeMethod ...GameSceneBuilder.ScreenshotFromCommandLine -screenshotDir &lt;folder&gt; [-noBoards]
        /// </summary>
        public static void ScreenshotFromCommandLine()
        {
            string[] args = Environment.GetCommandLineArgs();
            int idx = Array.IndexOf(args, "-screenshotDir");
            string dir = idx >= 0 && idx + 1 < args.Length
                ? args[idx + 1]
                : Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Zrzuty"));
            bool boards = Array.IndexOf(args, "-noBoards") < 0;
            RenderScreenshots(dir, boards);
        }

        private static void RenderScreenshots(string dir, bool withPreviewBoards)
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Directory.CreateDirectory(dir);

            // Tymczasowe plansze i statki (tylko do zrzutu, scena nie jest zapisywana).
            GameObject preview = withPreviewBoards ? CreatePreviewBoards() : null;

            var cam = Camera.main;
            var rig = cam.GetComponent<BoardCameraRig>();
            Render(cam, rig, 1920, 1080, Path.Combine(dir, "game_16x9.png"));
            Render(cam, rig, 1600, 1200, Path.Combine(dir, "game_4x3.png"));
            Render(cam, rig, 2560, 1080, Path.Combine(dir, "game_21x9.png"));

            if (preview != null) UnityEngine.Object.DestroyImmediate(preview);
            Debug.Log("[E-1] Zrzuty zapisane w " + dir);
        }

        // ------------------------------------------------------------------------
        // Podgląd animacji (seria klatek w odstępach czasu)
        // ------------------------------------------------------------------------

        /// <summary>
        /// -executeMethod ...GameSceneBuilder.CaptureAnimationFromCommandLine -screenshotDir &lt;folder&gt;
        /// Zapisuje klatki frame_00.jpg, frame_01.jpg, ... i zamyka edytor.
        /// Woda płynie w czasie rzeczywistym; zmiany światła (SunDrift) są przyspieszone,
        /// żeby było je widać na krótkim podglądzie.
        /// </summary>
        public static void CaptureAnimationFromCommandLine()
        {
            string[] args = Environment.GetCommandLineArgs();
            int idx = Array.IndexOf(args, "-screenshotDir");
            string dir = idx >= 0 && idx + 1 < args.Length
                ? args[idx + 1]
                : Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Zrzuty"));

            const int frameCount = 24;
            const double frameInterval = 0.25; // s czasu rzeczywistego między klatkami
            const float lightTimePerFrame = 3f; // s "czasu gry" dla SunDrift na klatkę

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Directory.CreateDirectory(dir);
            GameObject preview = CreatePreviewBoards();
            var cam = Camera.main;
            var rig = cam.GetComponent<BoardCameraRig>();
            var drift = UnityEngine.Object.FindObjectOfType<SunDrift>();

            int frame = 0;
            double next = EditorApplication.timeSinceStartup + 0.5;
            EditorApplication.CallbackFunction tick = null;
            tick = () =>
            {
                if (EditorApplication.timeSinceStartup < next) return;
                next += frameInterval;
                try
                {
                    if (drift != null) drift.Apply(frame * lightTimePerFrame);
                    Render(cam, rig, 1280, 720, Path.Combine(dir, $"frame_{frame:00}.jpg"));
                    frame++;
                    if (frame < frameCount) return;
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }

                EditorApplication.update -= tick;
                if (drift != null) drift.Restore();
                if (preview != null) UnityEngine.Object.DestroyImmediate(preview);
                Debug.Log("[E-1] Zapisano " + frame + " klatek animacji w " + dir);
                EditorApplication.Exit(frame == frameCount ? 0 : 1);
            };
            EditorApplication.update += tick;
        }

        private static void Render(Camera cam, BoardCameraRig rig, int width, int height, string path)
        {
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            var previousTarget = cam.targetTexture;
            cam.targetTexture = rt;
            cam.aspect = width / (float)height;
            if (rig != null) rig.Apply();

            cam.Render();

            var previousActive = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ? tex.EncodeToJPG(88) : tex.EncodeToPNG());

            RenderTexture.active = previousActive;
            cam.targetTexture = previousTarget;
            cam.ResetAspect();
            UnityEngine.Object.DestroyImmediate(tex);
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
        }

        private static GameObject CreatePreviewBoards()
        {
            var root = new GameObject("PODGLĄD (tymczasowy)");
            var cellA = new Material(Shader.Find("Standard")) { color = new Color(0.85f, 0.90f, 0.95f) };
            var cellB = new Material(Shader.Find("Standard")) { color = new Color(0.65f, 0.75f, 0.85f) };
            var hull = new Material(Shader.Find("Standard")) { color = new Color(0.35f, 0.38f, 0.42f) };

            // Dwie plansze 10×10, pole 1 m, przerwa 3 m – tak jak domyślny obszar kamery.
            float[] boardCenters = { -6.5f, 6.5f };
            foreach (float bx in boardCenters)
            {
                for (int z = 0; z < 10; z++)
                {
                    for (int x = 0; x < 10; x++)
                    {
                        var cell = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        cell.transform.SetParent(root.transform);
                        cell.transform.position = new Vector3(bx - 4.5f + x, -0.05f, -4.5f + z);
                        cell.transform.localScale = new Vector3(0.94f, 0.1f, 0.94f);
                        cell.GetComponent<Renderer>().sharedMaterial = (x + z) % 2 == 0 ? cellA : cellB;
                    }
                }
            }

            // Kilka statków-atrap na planszy gracza, żeby było widać cienie.
            (int x, int z, int len, bool horizontal)[] ships =
            {
                (1, 1, 5, true), (7, 2, 4, false), (2, 6, 3, true), (0, 8, 3, true), (6, 8, 2, true),
            };
            foreach (var s in ships)
            {
                var ship = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ship.transform.SetParent(root.transform);
                float cx = s.horizontal ? s.x + (s.len - 1) * 0.5f : s.x;
                float cz = s.horizontal ? s.z : s.z + (s.len - 1) * 0.5f;
                ship.transform.position = new Vector3(-6.5f - 4.5f + cx, 0.3f, -4.5f + cz);
                ship.transform.localScale = s.horizontal ? new Vector3(s.len - 0.2f, 0.5f, 0.7f) : new Vector3(0.7f, 0.5f, s.len - 0.2f);
                ship.GetComponent<Renderer>().sharedMaterial = hull;
            }

            return root;
        }
    }
}
