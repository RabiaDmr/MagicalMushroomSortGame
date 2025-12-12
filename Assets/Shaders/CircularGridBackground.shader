Shader "Custom/CircularGridBackground"
{
    Properties
    {
        // Renkleri script'ten göndereceğiz ama bir varsayılan renk belirleyebiliriz.
        _BackgroundColor ("Default Background Color", Color) = (0, 0, 0, 0) // Varsayılan olarak şeffaf
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha // Alfa blend'i aç
        ZWrite Off // Arkaplan olduğu için Z-buffer'a yazmasın

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            // Script'ten gönderilecek veriler
            // "uniform" anahtar kelimesi, bu değişkenlerin tüm pikseller için aynı olacağını
            // ve C# tarafından ayarlanacağını belirtir.
            uniform int _CircleCount;
            
            // Shader'da dinamik boyutlu diziler karmaşıktır.
            // Genellikle sabit, makul bir maksimum boyut belirleriz. 
            // 10 çemberden fazlasına ihtiyacınız olacağını sanmıyorum.
            uniform float _Radii[10];
            uniform fixed4 _Colors[10];
            uniform fixed4 _BackgroundColor;

// YENİ: Grid'in dünya merkezini C#'tan alacağız
            uniform float3 _GridCenter;

           struct appdata
            {
                float4 vertex : POSITION;
                // float2 uv : TEXCOORD0; // <- BU SATIRI SİLİN (veya yorum satırı yapın)
            };

            struct v2f
            {
                // float2 uv : TEXCOORD0; // <- BU SATIRI SİLİN (veya yorum satırı yapın)
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                // o.uv = v.texcoord; // <- BU SATIRI TAMAMEN SİLİN
              o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }
            fixed4 frag (v2f i) : SV_Target
            {
                // Objenin merkezi (0,0) kabul edilir.
                // Pikselin merkezden 2D (xy) uzaklığını hesapla.
                float dist = length(i.worldPos.xy - _GridCenter.xy);

                // Varsayılan renk, tüm çemberlerin dışındaki renktir (şeffaf olabilir).
                fixed4 finalColor = _BackgroundColor;

                // ÖNEMLİ: Halkaları doğru renklendirmek için DIŞTAN İÇE doğru döngü yaparız.
                // Böylece içteki çemberin rengi, dıştakinin üzerine "ezilerek" yazılır.
                for (int j = _CircleCount - 1; j >= 0; j--)
                {
                    // Eğer pikselin uzaklığı, j'inci çemberin yarıçapından küçükse...
                    if (dist < _Radii[j])
                    {
                        // ...o çembere ait rengi ata.
                        finalColor = _Colors[j];
                    }
                }
                
                return finalColor;
            }
            ENDCG
        }
    }
}