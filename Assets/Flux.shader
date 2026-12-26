Shader "Helio/Flux" {
 Properties { [HDR]_Color("Energy",Color)=(0,2,3,1) _Warp("Ripple",Float)=0 }
 SubShader {Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Pass {Blend SrcAlpha One ZWrite Off Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 _Color;float _Warp;
 struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(appdata_base a){
 V o;a.vertex.xyz+=a.normal*(_Warp*sin(12*a.vertex.y+4*_Time.y));
 o.pos=UnityObjectToClipPos(a.vertex);o.uv=a.texcoord.xy+float2(0,-.36*_Time.y);return o;}
 float4 frag(V i):SV_Target{
 float pulse=pow(.5+.5*cos(i.uv.y*37.699),5);
 return float4(_Color.rgb,.22+.55*pulse);}
 ENDCG
 } }
}
