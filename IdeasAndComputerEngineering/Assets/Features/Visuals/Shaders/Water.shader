// Stylizowana woda morska dla Built-in Render Pipeline.
// - fale Gerstnera w wierzchołkach (spokojniejsze pod planszami),
// - drobne zmarszczki z przesuwanej mapy normalnych,
// - odbicie nieba (Fresnel), odblask słońca, piana na grzbietach fal,
// - płynące cienie chmur, przyjmuje cienie (np. od statków) i mgłę.
Shader "ICE/Visuals/Water"
{
    Properties
    {
        [Header(Kolory)]
        _DeepColor ("Głęboka woda", Color) = (0.02, 0.11, 0.22, 1)
        _ShallowColor ("Rozproszenie na grzbietach", Color) = (0.06, 0.42, 0.50, 1)
        _SkyHorizonColor ("Odbicie: horyzont", Color) = (0.72, 0.82, 0.90, 1)
        _SkyZenithColor ("Odbicie: zenit", Color) = (0.28, 0.52, 0.82, 1)
        _FoamColor ("Piana", Color) = (0.93, 0.97, 1.0, 1)

        [Header(Detal powierzchni)]
        [NoScaleOffset][Normal] _NormalMap ("Mapa normalnych (kafelkowana)", 2D) = "bump" {}
        _NormalTiling1 ("Skala zmarszczek 1", Float) = 0.07
        _NormalTiling2 ("Skala zmarszczek 2", Float) = 0.19
        _NormalStrength ("Siła zmarszczek", Range(0, 2)) = 0.35
        _DetailFadeDistance ("Wygaszanie zmarszczek z odległością (m)", Float) = 70
        _NormalSpeed ("Ruch zmarszczek (xy, zw)", Vector) = (0.0115, 0.0075, -0.0069, 0.01265)

        [Header(Fale)]
        _WaveA ("Fala A (kierunek xy, stromość, długość)", Vector) = (1.0, 0.35, 0.10, 18)
        _WaveB ("Fala B", Vector) = (0.4, 1.0, 0.08, 11)
        _WaveC ("Fala C", Vector) = (-0.7, 0.6, 0.06, 7)
        _WaveD ("Fala D", Vector) = (0.2, -1.0, 0.05, 4.5)
        _WaveSpeed ("Prędkość fal", Float) = 0.345
        _CalmArea ("Spokojna strefa (środek xz, pół-rozmiar xz)", Vector) = (0, 0, 13, 6.5)
        _CalmFalloff ("Szerokość przejścia strefy", Float) = 8
        _CalmStrength ("Wyciszenie fal w strefie", Range(0, 1)) = 0.75

        [Header(Oswietlenie)]
        _ReflectionStrength ("Siła odbicia nieba", Range(0, 1)) = 0.85
        _FresnelPower ("Fresnel: wykładnik", Range(1, 10)) = 5
        _Glossiness ("Ostrość odblasku słońca", Range(16, 4096)) = 260
        _SpecularIntensity ("Siła odblasku słońca", Range(0, 10)) = 1.3
        _ScatterStrength ("Siła rozproszenia", Range(0, 2)) = 0.8
        _ShadowStrength ("Siła cieni na wodzie", Range(0, 1)) = 0.45

        [Header(Piana)]
        _FoamThreshold ("Próg piany (wysokość fali)", Range(0, 1)) = 0.55
        _FoamAmount ("Ilość piany", Range(0, 1)) = 0.5

        [Header(Cienie chmur)]
        _CloudShadowStrength ("Siła cieni chmur", Range(0, 1)) = 0.3
        _CloudScale ("Rozmiar chmur (1/m)", Float) = 0.035
        _CloudCoverage ("Zachmurzenie", Range(0, 1)) = 0.5
        _CloudSoftness ("Miękkość krawędzi chmur", Range(0.01, 0.5)) = 0.22
        _CloudSpeed ("Wiatr (m/s, xz)", Vector) = (0.9, 0.35, 0, 0)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        LOD 200

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode" = "ForwardBase" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            #pragma target 3.0

            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"
            #include "WaterCommon.cginc"

            fixed4 _DeepColor;
            fixed4 _ShallowColor;
            fixed4 _SkyHorizonColor;
            fixed4 _SkyZenithColor;
            fixed4 _FoamColor;

            sampler2D _NormalMap;
            float _NormalTiling1;
            float _NormalTiling2;
            float _NormalStrength;
            float _DetailFadeDistance;
            float4 _NormalSpeed;

            float _ReflectionStrength;
            float _FresnelPower;
            float _Glossiness;
            float _SpecularIntensity;
            float _ScatterStrength;
            float _ShadowStrength;
            float _FoamThreshold;
            float _FoamAmount;

            float _CloudShadowStrength;
            float _CloudScale;
            float _CloudCoverage;
            float _CloudSoftness;
            float4 _CloudSpeed;

            // Szum wartości 2D (bez tekstur) do miękkich cieni chmur.
            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float ValueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                float a = Hash21(i);
                float b = Hash21(i + float2(1, 0));
                float c = Hash21(i + float2(0, 1));
                float d = Hash21(i + float2(1, 1));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            // 1 = pełne słońce, (1 - _CloudShadowStrength) = środek cienia chmury.
            float CloudShadow(float2 worldXZ)
            {
                float2 p = (worldXZ - _Time.y * _CloudSpeed.xy) * _CloudScale;
                float n = ValueNoise(p) * 0.55 + ValueNoise(p * 2.03 + 17.1) * 0.3 + ValueNoise(p * 4.01 + 41.7) * 0.15;
                float cloud = smoothstep(1.0 - _CloudCoverage - _CloudSoftness, 1.0 - _CloudCoverage + _CloudSoftness, n);
                return 1.0 - cloud * _CloudShadowStrength;
            }

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float height : TEXCOORD2;
                SHADOW_COORDS(3)
                UNITY_FOG_COORDS(4)
            };

            // Maksymalna wysokość sumy fal (do normalizacji wysokości przy pianie).
            float MaxWaveHeight()
            {
                return _WaveA.z * _WaveA.w + _WaveB.z * _WaveB.w + _WaveC.z * _WaveC.w + _WaveD.z * _WaveD.w;
            }

            v2f vert(appdata v)
            {
                v2f o;
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                float3 n;
                float3 displaced = DisplaceWater(worldPos, n);

                // Przesunięty wierzchołek z powrotem do przestrzeni obiektu,
                // żeby makra cieni liczyły się dla wyświetlanej powierzchni.
                v.vertex = mul(unity_WorldToObject, float4(displaced, 1.0));

                o.pos = UnityWorldToClipPos(displaced);
                o.worldPos = displaced;
                o.normal = n;
                float maxH = max(MaxWaveHeight() / (2.0 * UNITY_PI), 0.001);
                o.height = (displaced.y - worldPos.y) / maxH * 0.5 + 0.5;
                TRANSFER_SHADOW(o);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            float3 SampleDetailNormal(float2 uv)
            {
                float3 n1 = UnpackNormal(tex2D(_NormalMap, uv * _NormalTiling1 + _Time.y * _NormalSpeed.xy));
                float3 n2 = UnpackNormal(tex2D(_NormalMap, uv * _NormalTiling2 + _Time.y * _NormalSpeed.zw));
                // Mieszanie "whiteout" dwóch warstw zmarszczek.
                return normalize(float3(n1.xy + n2.xy, n1.z * n2.z));
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 detail = SampleDetailNormal(i.worldPos.xz);
                float3 N = normalize(i.normal);
                // Daleko od kamery zmarszczki słabną – mniej migotania i aliasingu odblasku.
                float camDist = length(_WorldSpaceCameraPos - i.worldPos);
                float detailStrength = _NormalStrength * lerp(1.0, 0.3, saturate(camDist / max(_DetailFadeDistance, 1.0)));
                N = normalize(float3(N.x + detail.x * detailStrength, N.y, N.z + detail.y * detailStrength));

                float3 V = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 L = normalize(_WorldSpaceLightPos0.xyz);
                float3 H = normalize(L + V);

                float NdotV = saturate(dot(N, V));
                float NdotL = saturate(dot(N, L));
                // Cień statków (shadow map) i płynące cienie chmur.
                float shadow = SHADOW_ATTENUATION(i) * CloudShadow(i.worldPos.xz);
                float lightShadow = lerp(1.0 - _ShadowStrength, 1.0, shadow);

                // Odbicie nieba: gradient horyzont -> zenit (bez zależności od wypalonych sond).
                float3 R = reflect(-V, N);
                float skyT = pow(saturate(R.y), 0.45);
                float3 sky = lerp(_SkyHorizonColor.rgb, _SkyZenithColor.rgb, skyT);
                float fresnel = 0.02 + 0.98 * pow(1.0 - NdotV, _FresnelPower);
                fresnel *= _ReflectionStrength;

                // Kolor toni wodnej z rozproszeniem światła na grzbietach fal.
                float crest = saturate(i.height);
                float scatter = crest * crest * _ScatterStrength * (0.4 + 0.6 * saturate(dot(V, -L) * 0.5 + 0.5));
                float3 lightCol = _LightColor0.rgb;
                float3 body = lerp(_DeepColor.rgb, _ShallowColor.rgb, saturate(scatter));
                body *= (0.55 + 0.45 * NdotL) * lightCol * lightShadow + UNITY_LIGHTMODEL_AMBIENT.rgb * 0.25;

                float3 col = lerp(body, sky, fresnel);

                // Odblask słońca (znika w cieniu).
                float spec = pow(saturate(dot(N, H)), _Glossiness) * _SpecularIntensity;
                col += spec * lightCol * shadow;

                // Piana na najwyższych grzbietach, rozbita zmarszczkami.
                float foamMask = saturate((crest - _FoamThreshold) / max(1.0 - _FoamThreshold, 0.001));
                float foamNoise = saturate(detail.x * 2.5 + detail.y * 1.5 + 0.5);
                float foam = saturate(foamMask * foamNoise * 2.0) * _FoamAmount;
                col = lerp(col, _FoamColor.rgb * (0.6 + 0.4 * NdotL * lightShadow) * lightCol, foam);

                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, 1.0);
            }
            ENDCG
        }

        // Głębia i cienie liczone dla przesuniętej (falującej) powierzchni.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            CGPROGRAM
            #pragma vertex vertShadow
            #pragma fragment fragShadow
            #pragma multi_compile_shadowcaster
            #pragma target 3.0

            #include "UnityCG.cginc"
            #include "WaterCommon.cginc"

            struct v2fShadow
            {
                V2F_SHADOW_CASTER;
            };

            v2fShadow vertShadow(appdata_base v)
            {
                v2fShadow o;
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                float3 n;
                float3 displaced = DisplaceWater(worldPos, n);
                v.vertex = mul(unity_WorldToObject, float4(displaced, 1.0));
                v.normal = mul((float3x3)unity_WorldToObject, n);
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }

            float4 fragShadow(v2fShadow i) : SV_Target
            {
                SHADOW_CASTER_FRAGMENT(i)
            }
            ENDCG
        }
    }

    FallBack Off
}
