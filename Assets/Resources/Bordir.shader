Shader "Hidden/Bordir"
{
    Properties { _MainTex ("Seragam", 2D) = "white" {} }
    SubShader
    {
        Pass
        {
            ZTest Always ZWrite Off Cull Off
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment lambang
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _Bahu0,_Bahu1,_Bahu2,_Bahu3,_Bahu4,_Bahu5;
            float _Tingkat;

            float4 lambang(v2f_img masuk) : SV_Target
            {
                float4 asli=tex2D(_MainTex,masuk.uv);
                float2 piksel=float2(masuk.uv.x,1-masuk.uv.y)*float2(1536,1024);
                float indeks=floor(piksel.x/512)+3*floor(piksel.y/512);
                float4 pusat=indeks<1?_Bahu0:indeks<2?_Bahu1:indeks<3?_Bahu2:indeks<4?_Bahu3:indeks<5?_Bahu4:_Bahu5;
                float2 p=fmod(piksel,512);
                float sisi=p.x<256?-1:1;
                float2 v=p-(sisi<0?pusat.xy:pusat.zw);
                float2 q=float2(.917*v.x+sisi*.399*v.y,.917*v.y-sisi*.399*v.x);
                float2 tepi=abs(q);
                if(tepi.x>19 || tepi.y>13)return asli;
                // Pertahankan tepi, jahitan, tulisan dan kancing papan bahu.
                float3 kain=GammaToLinearSpace(float3(.115,.105,.122)+q.y*.001);
                float bersih=(1-smoothstep(12,18,tepi.x))*(1-smoothstep(10.7,13,tepi.y));
                float3 dasar=lerp(asli.rgb,kain,bersih);
                float jarak;
                float kilap;
                if(_Tingkat>2.5)
                {
                    // Melati emas dengan lima kelopak, garis lipatan dan putik.
                    float r=length(q);
                    float lipat=cos(5*atan2(q.x,-q.y+.0001));
                    jarak=r-(9.65+1.8*lipat);
                    kilap=.65+.2*lipat-.17*sin(r*1.3)+.08*q.x/11;
                    if(r<3.4)kilap=r>2.3?.16:1;
                }
                else
                {
                    float x=_Tingkat>1.5?min(tepi.x,abs(tepi.x-10)):abs(tepi.x-5);
                    jarak=max(x-3.65,tepi.y-10.7);
                    kilap=.74+.2*cos(q.y*.7)+.09*sin(q.y*1.4)-.045*x;
                }
                float3 emas=lerp(float3(.49,.26,.055),float3(1,.88,.48),saturate(kilap*1.22));
                emas=lerp(emas,float3(1,.99,.86),smoothstep(.8,1,kilap));
                float3 pinggir=lerp(dasar,GammaToLinearSpace(float3(.3,.15,.03)),1-smoothstep(0,1.1,jarak));
                float3 akhir=lerp(pinggir,GammaToLinearSpace(emas),1-smoothstep(-.9,.1,jarak));
                #ifdef UNITY_COLORSPACE_GAMMA
                akhir=LinearToGammaSpace(akhir);
                if(bersih<.99 && jarak>1)akhir=lerp(asli.rgb,LinearToGammaSpace(kain),bersih);
                #endif
                return float4(akhir,asli.a);
            }
            ENDCG
        }
    }
}
