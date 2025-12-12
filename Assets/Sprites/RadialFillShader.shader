Shader "Custom/RadialFillShader"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Angle ("Angle", Range(0, 360)) = 360
        _StartAngle ("Start Angle", Range(0, 360)) = 0
        _Color ("Tint", Color) = (1,1,1,1)
        
        // Sprite Renderer ile düzgün çalışması için
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _Angle;
            float _StartAngle;

            // PI sabitleri
            #define PI 3.14159265359
            #define TWO_PI 6.28318530718

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                // 1. Ana doku rengini al
                fixed4 col = tex2D(_MainTex, IN.texcoord) * IN.color;

                // 2. UV koordinatlarını merkeze (-0.5, +0.5 aralığına) taşı
                float2 centeredUV = IN.texcoord - 0.5;

                // 3. Pikselin açısını atan2(y, x) ile hesapla
                // Bu, -PI (-180) ile +PI (+180) arasında bir değer verir. 0 derece "sağda" başlar.
                float pixelAngleRad = atan2(centeredUV.y, centeredUV.x);

                // 4. Başlangıç açısını ayarla (0 dereceyi "yukarı" almak için 90 derece (PI/2) kaydır)
                float startAngleRad = (_StartAngle + 90.0) * (PI / 180.0);
                
                // 5. Açıyı 0 - 2PI aralığına normalize et
                pixelAngleRad = (pixelAngleRad + PI) - startAngleRad;
                pixelAngleRad = fmod(pixelAngleRad, TWO_PI);
                if (pixelAngleRad < 0.0)
                {
                    pixelAngleRad += TWO_PI;
                }

                // 6. Normalize edilmiş açıyı 0-1 aralığına getir
                float pixelAngleNorm = pixelAngleRad / TWO_PI;

                // 7. Hedef açıyı 0-1 aralığına getir
                float targetAngleNorm = _Angle / 360.0;

                // 8. Maskeyi oluştur:
                // Eğer pikselin açısı, hedef açıdan küçükse 1 (görünür), büyükse 0 (görünmez)
                float alphaMask = step(pixelAngleNorm, targetAngleNorm);

                // 9. Maskeyi orijinal alfaya uygula
                col.a *= alphaMask;

                // Görünmez pikselleri atla (clipping)
                clip(col.a - 0.001);

                return col;
            }
            ENDCG
        }
    }
}