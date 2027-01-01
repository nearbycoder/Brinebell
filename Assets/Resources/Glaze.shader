Shader "Brinebell/Glaze"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _CutCount ("Bites", Float) = 0
        _Glow ("Glow", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Tint, _Mist, _SunDir;
            float _CutCount, _Glow;
            float4 _Cuts[12];
            float _Route;
            float4 _Shadows[19];

            struct Vertex
            {
                float4 position : SV_POSITION;
                float3 world : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float3 local : TEXCOORD2;
                float3 pigment : COLOR;
            };

            Vertex vert(appdata_full v)
            {
                Vertex o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.local = v.vertex.xyz;
                o.pigment = v.color.rgb * _Tint.rgb;
                return o;
            }

            float4 frag(Vertex v, float front : VFACE) : SV_Target
            {
                float edge = 1;
                for (int i=0; i<(int)_CutCount; i++)
                {
                    float3 delta = v.local - _Cuts[i].xyz;
                    edge = min(edge, dot(delta,delta) - _Cuts[i].w);
                }
                clip(edge);
                float3 N = normalize(v.normal) * (front > 0 ? 1 : -1);
                float3 L = normalize(_SunDir.xyz);
                float3 V = normalize(_WorldSpaceCameraPos - v.world);
                float diffuse = saturate(dot(N,L) * .58 + .51);
                float spec = pow(saturate(dot(N,normalize(L+V))),36);
                float rim = pow(1 - saturate(dot(N,V)),3);
                float3 shade = lerp(float3(.45,.49,.68),float3(1.12,1.06,.99),diffuse);
                float3 c = v.pigment * shade + .23 * spec + rim * float3(.13,.22,.23);
                float depth = length(v.world - _WorldSpaceCameraPos);
                float leg = fmod(_Route,3);
                float3 light = leg < .5 ? float3(1,1,1) : leg < 1.5 ? float3(.74,.9,1.11) : float3(1.12,.81,.89);
                c *= light;
                if (_Route < 3 && depth > .3)
                {
                    float2 p = v.world.xz*1.8 + v.world.y*.61;
                    p += sin(p.yx*.93+_Time.y*.41) + sin(p*.77-_Time.y*.55)*.5;
                    float wave = abs(sin(p.x+_Time.y*.72)+cos(p.y*.94-_Time.y*.54));
                    c += float3(.16,.25,.21)*(1-smoothstep(.02,.18,wave))*diffuse;
                }
                if (v.world.y < .6 && depth > .3)
                {
                    float shadeMask = 0;
                    for(int j=0;j<19;j++)
                    {
                        float2 offset = v.world.xz - _Shadows[j].xy;
                        shadeMask += saturate(1-dot(offset,offset)*_Shadows[j].z)*_Shadows[j].w;
                    }
                    c *= 1-saturate(shadeMask)*float3(.52,.39,.18);
                }
                if (front < 0) c = lerp(c,float3(1,.46,.28),.45);
                c += _Glow * (.25 + rim) + float3(.9,.58,.23) * saturate(1-edge*25);
                c = lerp(c, _Mist.rgb, 1 - exp(-_Mist.a * max(0,depth - 4)));
                return float4(c,1);
            }
            ENDCG
        }
    }
}
