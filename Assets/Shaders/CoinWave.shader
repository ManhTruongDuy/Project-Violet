Shader "Custom/TravelingWave"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Speed ("Wave Speed (Time Weight)", Float) = 2.0
        _Freq ("Wave Frequency (Pos Weight)", Float) = 10.0
        _Amp ("Amplitude (Height)", Float) = 0.05
    }

    SubShader
    {
        // Thiết lập để Sprite có thể hiển thị trong suốt (Alpha)
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR; // Hỗ trợ Sprite Color từ Unity
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            float _Speed;
            float _Freq;
            float _Amp;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                // ĐÚNG CÔNG THỨC: y = sin(time + pos.x)
                // Trong đó: _Time.y là thời gian, i.uv.x là vị trí x của pixel
                float wave = sin((_Time.y * _Speed) + (i.uv.x * _Freq)) * _Amp;

                // Dịch chuyển tọa độ Y của pixel trước khi lấy màu
                float2 distortedUV = float2(i.uv.x, i.uv.y + wave);

                // Lấy màu từ texture gốc tại vị trí đã biến đổi
                fixed4 col = tex2D(_MainTex, distortedUV) * i.color;
                
                return col;
            }
            ENDCG
        }
    }
}