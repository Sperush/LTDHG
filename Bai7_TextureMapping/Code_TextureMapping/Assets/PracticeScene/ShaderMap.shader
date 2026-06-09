Shader "Unlit/ShaderMap"
{
    Properties
    {
        _GrassTex ("Grass Texture", 2D) = "white" {}
        _HeightTex ("Height Texture", 2D) = "white" {}
        _RockTex ("Rock Texture", 2D) = "white" {}
        _SnowTex ("Snow Texture", 2D) = "white" {}

        _Height ("Height", Range(0,3)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"


            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float h : TEXCOORD1;
                float4 vertex : SV_POSITION;
            };
            
            sampler2D _GrassTex;
            sampler2D _HeightTex;
            sampler2D _RockTex;
            sampler2D _SnowTex;
            sampler2D _MainTex;

            float4 _MainTex_ST;
            float4 _GrassTex_ST;
            float4 _HeightTex_ST;
            float4 _RockTex_ST;
            float4 _SnowTex_ST;
            
            float _Height;

            v2f vert (appdata v)
            {
                float4 height = tex2Dlod(_HeightTex, float4(v.uv, 0, 0));
                float4 a = v.vertex;
                a.y = a.y+height.x*_Height;
                v2f o;
                o.vertex = UnityObjectToClipPos(a);
                o.uv = v.uv;
                o.h = height.x;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 colGrass = tex2D(_GrassTex, i.uv);
                fixed4 colRock = tex2D(_RockTex, i.uv);
                fixed4 colSnow = tex2D(_SnowTex, i.uv);
                if(i.h < 0.3f){
                    return colGrass;
                } else if(i.h < 0.5f){
                    return lerp(colGrass, colRock, (i.h - 0.3f)*5);
                } else if(i.h < 0.7f){
                    return colRock;
                } else if(i.h < 0.9f){
                    return lerp(colRock, colSnow, (i.h-0.7f)*5);
                }
                return colSnow;
            }
            ENDCG
        }
    }
}
