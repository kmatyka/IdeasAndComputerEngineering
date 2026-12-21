using UnityEngine;

namespace Battleships.Visuals
{
    /// <summary>
    /// Ustawia kamerę nad planszami tak, żeby obie plansze zawsze mieściły się w kadrze,
    /// niezależnie od proporcji ekranu. Kamera patrzy na środek obszaru gry pod stałym
    /// kątem, a odległość jest dobierana automatycznie.
    ///
    /// Domyślny obszar zakłada dwie plansze 10×10 (pole = 1 m) obok siebie wzdłuż osi X,
    /// rozdzielone przerwą 3 m. Gdy plansze (B-1) będą gotowe, wystarczy poprawić
    /// "Obszar gry" albo wywołać <see cref="Frame(Bounds)"/> z ich prawdziwymi granicami.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public class BoardCameraRig : MonoBehaviour
    {
        [Header("Obszar gry (świat)")]
        [Tooltip("Środek obszaru, który ma być widoczny (obie plansze).")]
        [SerializeField] private Vector3 areaCenter = Vector3.zero;

        [Tooltip("Rozmiar obszaru: X = szerokość obu plansz z przerwą, Y = wysokość statków, Z = głębokość planszy.")]
        [SerializeField] private Vector3 areaSize = new Vector3(23f, 1f, 10f);

        [Header("Ustawienie kamery")]
        [Tooltip("Pochylenie kamery w dół (90 = widok z góry).")]
        [Range(20f, 90f)]
        [SerializeField] private float pitch = 50f;

        [Tooltip("Obrót kamery wokół osi pionowej.")]
        [SerializeField] private float yaw = 0f;

        [Tooltip("Margines od krawędzi ekranu (część ekranu, 0.05 = 5%).")]
        [Range(0f, 0.3f)]
        [SerializeField] private float screenMargin = 0.06f;

        [Tooltip("Przesunięcie kadru w pionie (np. żeby zrobić miejsce na HUD u góry). W częściach ekranu.")]
        [Range(-0.3f, 0.3f)]
        [SerializeField] private float verticalOffset = 0.03f;

        private Camera cam;
        private float lastAspect = -1f;

        public Bounds Area => new Bounds(areaCenter, areaSize);

        private void OnEnable()
        {
            cam = GetComponent<Camera>();
            Apply();
        }

        private void LateUpdate()
        {
            if (cam != null && !Mathf.Approximately(cam.aspect, lastAspect))
            {
                Apply();
            }
        }

        private void OnValidate()
        {
            if (cam == null) cam = GetComponent<Camera>();
            if (isActiveAndEnabled) Apply();
        }

        /// <summary>Kadruje podany obszar świata (np. granice obu plansz).</summary>
        public void Frame(Bounds bounds)
        {
            areaCenter = bounds.center;
            areaSize = bounds.size;
            Apply();
        }

        /// <summary>Przelicza pozycję kamery dla bieżących proporcji ekranu.</summary>
        public void Apply()
        {
            if (cam == null) return;
            lastAspect = cam.aspect;

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 forward = rotation * Vector3.forward;
            transform.rotation = rotation;

            Vector3[] corners = GetCorners(Area);

            // Szukanie binarne najmniejszej odległości, przy której wszystkie narożniki są w kadrze.
            float near = 1f;
            float far = 500f;
            for (int i = 0; i < 32; i++)
            {
                float mid = (near + far) * 0.5f;
                transform.position = areaCenter - forward * mid;
                if (AllInView(corners)) far = mid;
                else near = mid;
            }

            transform.position = areaCenter - forward * far;

            // Przesunięcie kadru w pionie – wzdłuż osi "góra" kamery.
            if (!Mathf.Approximately(verticalOffset, 0f))
            {
                float halfHeight = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * far;
                transform.position += transform.up * (verticalOffset * 2f * halfHeight);
            }
        }

        private bool AllInView(Vector3[] corners)
        {
            float min = screenMargin;
            float max = 1f - screenMargin;
            foreach (Vector3 c in corners)
            {
                Vector3 v = cam.WorldToViewportPoint(c);
                if (v.z <= cam.nearClipPlane || v.x < min || v.x > max || v.y < min || v.y > max)
                {
                    return false;
                }
            }
            return true;
        }

        private static Vector3[] GetCorners(Bounds b)
        {
            Vector3 mn = b.min;
            Vector3 mx = b.max;
            return new[]
            {
                new Vector3(mn.x, mn.y, mn.z), new Vector3(mx.x, mn.y, mn.z),
                new Vector3(mn.x, mn.y, mx.z), new Vector3(mx.x, mn.y, mx.z),
                new Vector3(mn.x, mx.y, mn.z), new Vector3(mx.x, mx.y, mn.z),
                new Vector3(mn.x, mx.y, mx.z), new Vector3(mx.x, mx.y, mx.z),
            };
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.8f);
            Gizmos.DrawWireCube(areaCenter, areaSize);
        }
    }
}
