using UnityEngine;

namespace Battleships.Visuals
{
    /// <summary>
    /// Delikatnie "ożywia" światło dzienne: jasność, odcień i kąt słońca oraz światło
    /// otoczenia powoli i płynnie się zmieniają (szum Perlina), jakby słońce chowało się
    /// za cienkimi chmurami. Zmiany są małe, żeby nie przeszkadzały w czytaniu planszy.
    ///
    /// Działa w trybie Play i w buildzie. Wartości z edytora są punktem wyjścia,
    /// a po wyłączeniu komponentu światło wraca do nich.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class SunDrift : MonoBehaviour
    {
        [Tooltip("Jak bardzo zmienia się jasność słońca (0.1 = ±10%).")]
        [Range(0f, 0.5f)]
        [SerializeField] private float intensityVariation = 0.12f;

        [Tooltip("Jak bardzo słońce przesuwa się po niebie (stopnie).")]
        [Range(0f, 10f)]
        [SerializeField] private float angleVariation = 2f;

        [Tooltip("Ocieplenie/ochłodzenie barwy słońca (0..1).")]
        [Range(0f, 1f)]
        [SerializeField] private float colorVariation = 0.35f;

        [Tooltip("Zmiana jasności światła otoczenia razem ze słońcem (0.05 = ±5%).")]
        [Range(0f, 0.3f)]
        [SerializeField] private float ambientVariation = 0.06f;

        [Tooltip("Tempo zmian. 1 = pełny cykl mniej więcej co 30–40 s.")]
        [Range(0.05f, 5f)]
        [SerializeField] private float speed = 1f;

        [SerializeField] private Color warmTint = new Color(1f, 0.86f, 0.70f);
        [SerializeField] private Color coolTint = new Color(0.86f, 0.92f, 1f);

        private Light sun;
        private float baseIntensity;
        private Color baseColor;
        private Quaternion baseRotation;
        private Color baseAmbientSky;
        private Color baseAmbientEquator;
        private Color baseAmbientGround;
        private float seed;
        private bool captured;

        private void Awake()
        {
            seed = Random.Range(0f, 100f);
        }

        private void OnEnable()
        {
            CaptureBase();
        }

        private void OnDisable()
        {
            Restore();
        }

        private void Update()
        {
            Apply(Time.time);
        }

        private void CaptureBase()
        {
            sun = GetComponent<Light>();
            baseIntensity = sun.intensity;
            baseColor = sun.color;
            baseRotation = transform.localRotation;
            baseAmbientSky = RenderSettings.ambientSkyColor;
            baseAmbientEquator = RenderSettings.ambientEquatorColor;
            baseAmbientGround = RenderSettings.ambientGroundColor;
            captured = true;
        }

        /// <summary>Przywraca światło do wartości wyjściowych.</summary>
        public void Restore()
        {
            if (!captured) return;
            captured = false;
            sun.intensity = baseIntensity;
            sun.color = baseColor;
            transform.localRotation = baseRotation;
            RenderSettings.ambientSkyColor = baseAmbientSky;
            RenderSettings.ambientEquatorColor = baseAmbientEquator;
            RenderSettings.ambientGroundColor = baseAmbientGround;
        }

        /// <summary>Ustawia światło dla podanej chwili (sekundy). Publiczne na potrzeby podglądu.</summary>
        public void Apply(float time)
        {
            if (!captured) CaptureBase();
            float t = time * speed * 0.03f;

            // Kilka niezależnych, wolnych przebiegów w zakresie [-1, 1].
            float brightness = Noise(t, 0f) * 0.7f + Noise(t * 3.1f, 11f) * 0.3f;
            float warmth = Noise(t * 0.7f, 23f);
            float pitch = Noise(t * 0.5f, 37f);
            float yaw = Noise(t * 0.5f, 51f);

            sun.intensity = baseIntensity * (1f + brightness * intensityVariation);

            Color tint = warmth >= 0f
                ? Color.Lerp(Color.white, warmTint, warmth * colorVariation)
                : Color.Lerp(Color.white, coolTint, -warmth * colorVariation);
            sun.color = baseColor * tint;

            transform.localRotation = baseRotation * Quaternion.Euler(pitch * angleVariation, yaw * angleVariation, 0f);

            float ambient = 1f + brightness * ambientVariation;
            RenderSettings.ambientSkyColor = baseAmbientSky * ambient;
            RenderSettings.ambientEquatorColor = baseAmbientEquator * ambient;
            RenderSettings.ambientGroundColor = baseAmbientGround * ambient;
        }

        private float Noise(float t, float offset)
        {
            return Mathf.PerlinNoise(t + seed + offset, seed * 0.37f + offset) * 2f - 1f;
        }
    }
}
