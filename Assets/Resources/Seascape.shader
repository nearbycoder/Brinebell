Shader "Brinebell/Seascape"
{
    Properties
    {
        _Stage ("Stage", Float) = 0
        _Horizon ("Horizon", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Stage;
            float _Route;
            sampler2D _Horizon;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 ray : TEXCOORD0;
            };

            Varyings vert(float4 vertex : POSITION)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(vertex);
                o.ray = vertex.xyz;
                return o;
            }

            // Interpolate four lattice values together, without a noise texture.
            float swell(float2 p)
            {
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float cell = dot(floor(p), float2(1.0, 157.0));
                float4 h = frac((cell + float4(0, 1, 157, 158)) * 0.1031);
                h *= h + 33.33;
                h = frac(h * (h + h));
                float2 rows = lerp(h.xz, h.yw, f.x);
                return lerp(rows.x, rows.y, f.y);
            }

            float3 lagoon(float3 d, float t)
            {
                float up = saturate(d.y);
                float3 water = lerp(float3(0.018, 0.083, 0.19), float3(0.03, 0.68, 0.75),
                                    smoothstep(-0.94, 0.23, d.y));
                water = lerp(water, float3(0.46, 0.96, 0.83), up * up);

                // Project the ripples onto a ceiling that fades before the horizon.
                float2 p = d.xz * (7.0 / (0.16 + up));
                float2 drift = t * float2(0.18, -0.14);
                p += 0.8 * sin(p.yx * 1.31 + drift) + 0.37 * sin(p * 2.03 - drift.yx);
                float2 wave = sin(p + drift + 0.6 * sin(p.yx - drift));
                float net = 1.0 - smoothstep(0.0, 0.24, abs(wave.x + wave.y * 0.86));
                water += float3(0.29, 0.16, 0.11) * net * smoothstep(0.16, 0.81, up);

                // The beam pattern spreads out from the sun along the viewing sphere.
                float3 sun = normalize(float3(0.38, 0.92, 0.22));
                float2 delta = d.xz - sun.xz * (d.y / sun.y);
                float2 fan = delta * rsqrt(0.008 + dot(delta, delta));
                float beams = swell(fan * 12.0 + drift) * swell(fan * 31.0 - drift);
                float light = saturate(dot(d, sun));
                water += float3(0.32, 0.28, 0.18) * beams * smoothstep(-0.55, 0.67, d.y);
                water += float3(0.57, 0.21, 0.15) * pow(light, 18.0);
                return water;
            }

            float3 tradeWinds(float3 d, float t)
            {
                float3 sky = lerp(float3(0.24, 0.24, 0.53), float3(1.0, 0.64, 0.47),
                                  smoothstep(-1.0, -0.03, d.y));
                sky = lerp(sky, float3(0.47, 0.43, 0.85), smoothstep(0.0, 0.87, d.y));
                float sun = saturate(dot(d, normalize(float3(-0.62, 0.34, 0.76))));
                sky += float3(0.34, 0.26, 0.075) * pow(sun, 13.0);
                sky = lerp(sky, float3(1.0, 0.985, 0.78), smoothstep(0.9915, 0.9923, sun));

                float2 p = d.xz * 3.2 + float2(0.031 * t, 0.0) + d.y * float2(1.9, 3.1);
                float curl = swell(p) + 0.36 * swell(p * 2.7 + 0.02 * t);
                float height = d.y + 0.13 * d.x - 0.18 * curl;
                float bands = sin(18.0 * height + d.z * 3.5) * 0.28 + curl;
                float clouds = smoothstep(0.67, 1.09, bands) * (1.0 - smoothstep(0.54, 0.95, abs(d.y)));
                float3 cream = lerp(float3(1.0, 0.77, 0.70), float3(1.0, 0.96, 0.81),
                                    smoothstep(0.67, 0.98, bands));
                return lerp(sky, cream, clouds * 0.82);
            }

            // Sample a spherical slice of a 3D star field so the poles stay seamless.
            float stars(float3 p, float t)
            {
                float3 h = frac(floor(p) * float3(0.1031, 0.1030, 0.0973));
                h += dot(h, h.yzx + 33.33);
                h = frac((h.xxy + h.yzz) * h.zyx);
                float3 offset = frac(p) - 0.20 - h * 0.60;
                float intensity = saturate(1.0 - dot(offset, offset) * 32.0);
                return intensity * intensity * (0.78 + 0.22 * sin(t * 1.45 + h.y * 15.0));
            }

            float3 starTide(float3 d, float t)
            {
                float3 sky = lerp(float3(0.035, 0.035, 0.15), float3(0.20, 0.09, 0.36),
                                  1.0 - d.y * d.y);
                float2 p = d.xz * 3.6 + float2(0.014 * t, d.y);
                float billow = swell(p);
                float mist = billow + 0.42 * swell(p * 3.4 - t * 0.009);
                float arc = d.y - 0.38 * d.x + 0.18 * sin(d.z * 5.0 + t * 0.062)
                            + 0.22 * (billow - 0.5);
                float veil = 1.0 - smoothstep(0.0, 0.49, abs(arc));
                float crest = 1.0 - smoothstep(0.0, 0.11, abs(arc + 0.13 * billow));
                float wake = 1.0 - smoothstep(0.0, 0.20, abs(arc - 0.41 + 0.46 * mist));
                sky += float3(0.39, 0.09, 0.42) * veil * mist;
                sky += float3(0.32, 0.08, 0.23) * wake * mist;
                sky += float3(0.08, 0.46, 0.49) * crest * (1.15 - 0.6 * mist);
                sky += float3(0.76, 0.91, 1.0) * stars(d * 61.0, t);
                sky += float3(1.0, 0.87, 0.57) * stars(d * 24.0 + 8.3, t * 0.7);
                return sky;
            }

            float4 frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.ray);
                float t = _Time.y;
                float3 sky;
                UNITY_BRANCH if (_Stage < .5) sky = lagoon(d,t);
                else if (_Stage < 1.5) sky = tradeWinds(d,t);
                else sky = starTide(d,t);
                float2 uv = float2(.46 + atan2(d.x,d.z)*.159155 + .173*_Route, .5+asin(d.y)*.31831);
                float3 horizon = tex2D(_Horizon,uv).rgb;
                float blend = .85*(1-smoothstep(.78,1,abs(d.y)));
                return float4(lerp(sky,horizon,blend),1);
            }
            ENDCG
        }
    }
    Fallback Off
}
