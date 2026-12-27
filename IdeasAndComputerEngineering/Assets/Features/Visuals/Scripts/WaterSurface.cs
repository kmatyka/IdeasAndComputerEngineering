using UnityEngine;
using UnityEngine.Rendering;

namespace Battleships.Visuals
{
    /// <summary>
    /// Generuje siatkę powierzchni morza dla shadera "ICE/Visuals/Water".
    /// Wierzchołki są gęste w środku (pod planszami, gdzie fale są dobrze widoczne)
    /// i coraz rzadsze w stronę horyzontu. Siatka nie jest zapisywana w projekcie –
    /// powstaje przy włączeniu obiektu, także w edytorze.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class WaterSurface : MonoBehaviour
    {
        [Tooltip("Rozmiar morza w metrach (bok kwadratu).")]
        [SerializeField] private float size = 600f;

        [Tooltip("Liczba podziałów na bok. 200 daje ok. 40 tys. wierzchołków.")]
        [Range(16, 254)]
        [SerializeField] private int resolution = 200;

        [Tooltip("Jak gęsta jest siatka w środku względem brzegów (0 = bardzo gęsta, 1 = równomierna).")]
        [Range(0.02f, 1f)]
        [SerializeField] private float centerDensity = 0.08f;

        [Tooltip("Zapas granic siatki na wysokość fal (żeby kamera nie odrzucała falującej wody).")]
        [SerializeField] private float boundsPadding = 3f;

        private static readonly int NormalMapId = Shader.PropertyToID("_NormalMap");

        private Mesh mesh;
        private bool needsRebuild;

        private void OnEnable()
        {
            Rebuild();
            ApplyNormalMap();
        }

        // Tekstura zmarszczek jest generowana w kodzie (WaterNormalMap) i podawana
        // rendererowi przez MaterialPropertyBlock – bez zmieniania pliku materiału.
        private void ApplyNormalMap()
        {
            var meshRenderer = GetComponent<MeshRenderer>();
            var block = new MaterialPropertyBlock();
            meshRenderer.GetPropertyBlock(block);
            block.SetTexture(NormalMapId, WaterNormalMap.Get());
            meshRenderer.SetPropertyBlock(block);
        }

        private void OnDisable()
        {
            if (mesh != null)
            {
                if (Application.isPlaying) Destroy(mesh);
                else DestroyImmediate(mesh);
                mesh = null;
            }
        }

        private void OnValidate()
        {
            // Przypisywanie siatki w OnValidate powoduje ostrzeżenia – przebudowa w Update.
            needsRebuild = true;
        }

        private void Update()
        {
            if (needsRebuild)
            {
                needsRebuild = false;
                Rebuild();
            }
        }

        /// <summary>Buduje siatkę od nowa (np. po zmianie parametrów).</summary>
        public void Rebuild()
        {
            if (mesh == null)
            {
                mesh = new Mesh { name = "Morze (generowane)", hideFlags = HideFlags.DontSave };
                mesh.indexFormat = IndexFormat.UInt32;
            }
            else
            {
                mesh.Clear();
            }

            int vertsPerSide = resolution + 1;
            var vertices = new Vector3[vertsPerSide * vertsPerSide];
            var normals = new Vector3[vertices.Length];
            var uvs = new Vector2[vertices.Length];
            float half = size * 0.5f;

            for (int z = 0; z < vertsPerSide; z++)
            {
                float pz = Remap(z / (float)resolution) * half;
                for (int x = 0; x < vertsPerSide; x++)
                {
                    float px = Remap(x / (float)resolution) * half;
                    int i = z * vertsPerSide + x;
                    vertices[i] = new Vector3(px, 0f, pz);
                    normals[i] = Vector3.up;
                    uvs[i] = new Vector2(px, pz);
                }
            }

            var triangles = new int[resolution * resolution * 6];
            int t = 0;
            for (int z = 0; z < resolution; z++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    int i = z * vertsPerSide + x;
                    triangles[t++] = i;
                    triangles[t++] = i + vertsPerSide;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + vertsPerSide;
                    triangles[t++] = i + vertsPerSide + 1;
                }
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.bounds = new Bounds(Vector3.zero, new Vector3(size + boundsPadding * 2f, boundsPadding * 2f, size + boundsPadding * 2f));

            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        // [0,1] -> [-1,1], z zagęszczeniem w okolicy zera: f(s) = a*s + (1-a)*s^3.
        private float Remap(float t)
        {
            float s = t * 2f - 1f;
            float a = centerDensity;
            return a * s + (1f - a) * s * s * s;
        }
    }
}
