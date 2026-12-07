Shader "Hidden/CaptchaDistort"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Seed ("Seed", Float) = 0
        _WarpStrength ("Warp Strength", Range(0, 0.1)) = 0.02
        _WarpScale ("Warp Scale", Float) = 5
        _WaveAmp ("Wave Amplitude", Range(0, 0.1)) = 0.015
        _WaveFreq ("Wave Frequency", Float) = 12
        _Grain ("Grain", Range(0, 1)) = 0.25
        _LineCount ("Line Count", Int) = 3
        _LineThickness ("Line Thickness", Range(0.001, 0.02)) = 0.004
        _LineColor ("Line Color", Color) = (0.1, 0.1, 0.1, 1)
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Seed, _WarpStrength, _WarpScale, _WaveAmp, _WaveFreq, _Grain;
            int _LineCount;
            float _LineThickness;
            fixed4 _LineColor;

            float hash(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float vnoise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash(i);
                float b = hash(i + float2(1, 0));
                float c = hash(i + float2(0, 1));
                float d = hash(i + float2(1, 1));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;

                // noise warp
                float2 n = float2(
                    vnoise(uv * _WarpScale + _Seed),
                    vnoise(uv * _WarpScale + _Seed + 17.3)) - 0.5;
                uv += n * _WarpStrength * 2.0;

                // sin wave
                uv.y += sin(uv.x * _WaveFreq + _Seed) * _WaveAmp;

                fixed4 col = tex2D(_MainTex, uv);

                // background blotches
                col.rgb *= 0.85 + 0.15 * vnoise(i.uv * 8.0 + _Seed * 3.1);

                // grain
                col.rgb += (hash(i.uv * 1024.0 + _Seed) - 0.5) * _Grain;

                // strike thru
                for (int k = 0; k < _LineCount; k++)
                {
                    float a = lerp(0.2, 0.8, hash(float2(k, _Seed)));
                    float s = lerp(-0.4, 0.4, hash(float2(k + 10, _Seed)));
                    float y = a + s * (i.uv.x - 0.5);
                    float d = abs(i.uv.y - y);
                    col.rgb = lerp(col.rgb, _LineColor.rgb, step(d, _LineThickness));
                }
                return col;
            }
            ENDCG
        }
    }
}