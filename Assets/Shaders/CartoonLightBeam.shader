Shader "Custom/CartoonLightBeam"
{
    Properties
    {
        _MainColor ("Main Color", Color) = (0, 1, 1, 1)
        [HDR] _EmissionColor ("Emission Color", Color) = (0, 2, 2, 1)
        _EmissionIntensity ("Emission Intensity", Range(0, 5)) = 2
        _RimPower ("Rim Power", Range(0.1, 8.0)) = 3.0
        _RimIntensity ("Rim Intensity", Range(0, 5)) = 2
        _FresnelPower ("Fresnel Power", Range(0.1, 5.0)) = 2.0
        _Alpha ("Alpha", Range(0, 1)) = 0.8
        _PulseSpeed ("Pulse Speed", Range(0, 10)) = 2.0
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.3
        _BeamWidth ("Beam Width", Range(0.1, 2.0)) = 1.0
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType"="Transparent" 
            "Queue"="Transparent"
            "IgnoreProjector"="True"
        }
        
        LOD 200
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma multi_compile __ UNITY_SINGLE_PASS_STEREO STEREO_INSTANCING_ON STEREO_MULTIVIEW_ON
            
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            
            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 viewDir : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float2 uv : TEXCOORD2;
                UNITY_FOG_COORDS(3)
                UNITY_VERTEX_OUTPUT_STEREO
            };
            
            fixed4 _MainColor;
            fixed4 _EmissionColor;
            float _EmissionIntensity;
            float _RimPower;
            float _RimIntensity;
            float _FresnelPower;
            float _Alpha;
            float _PulseSpeed;
            float _PulseAmount;
            float _BeamWidth;
            
            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(WorldSpaceViewDir(v.vertex));
                o.uv = v.uv;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                // Normalize vectors
                float3 normal = normalize(i.normal);
                float3 viewDir = normalize(i.viewDir);
                
                // Cartoon-style rim lighting
                float rimDot = 1.0 - saturate(dot(viewDir, normal));
                float rim = pow(rimDot, _RimPower) * _RimIntensity;
                
                // Fresnel effect for glow
                float fresnel = pow(1.0 - saturate(dot(viewDir, normal)), _FresnelPower);
                
                // Pulsing effect
                float pulse = sin(_Time.y * _PulseSpeed) * _PulseAmount + 1.0;
                
                // Gradient from center to edges (using UV coordinates)
                float gradient = 1.0 - abs(i.uv.x - 0.5) * 2.0 / _BeamWidth;
                gradient = saturate(pow(gradient, 2.0));
                
                // Combine effects
                float glow = (rim + fresnel) * pulse * gradient;
                
                // Base color with emission
                fixed4 col = _MainColor;
                col.rgb += _EmissionColor.rgb * _EmissionIntensity * glow;
                
                // Apply alpha with fresnel for softer edges
                col.a = _Alpha * (fresnel + 0.3) * gradient;
                
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
        
        // Additional pass for stronger glow
        Pass
        {
            Blend One One
            ZWrite Off
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma multi_compile __ UNITY_SINGLE_PASS_STEREO STEREO_INSTANCING_ON STEREO_MULTIVIEW_ON
            
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            
            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 viewDir : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float2 uv : TEXCOORD2;
                UNITY_FOG_COORDS(3)
                UNITY_VERTEX_OUTPUT_STEREO
            };
            
            fixed4 _EmissionColor;
            float _EmissionIntensity;
            float _FresnelPower;
            float _PulseSpeed;
            float _PulseAmount;
            float _BeamWidth;
            
            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(WorldSpaceViewDir(v.vertex));
                o.uv = v.uv;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                float3 normal = normalize(i.normal);
                float3 viewDir = normalize(i.viewDir);
                
                // Strong fresnel for outer glow
                float fresnel = pow(1.0 - saturate(dot(viewDir, normal)), _FresnelPower * 0.5);
                
                // Pulse
                float pulse = sin(_Time.y * _PulseSpeed) * _PulseAmount + 1.0;
                
                // Gradient
                float gradient = saturate(1.0 - abs(i.uv.x - 0.5) * 2.0 / _BeamWidth);
                
                fixed4 col = _EmissionColor * _EmissionIntensity * fresnel * pulse * gradient * 0.5;
                
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
    
    FallBack "Transparent/Diffuse"
}
