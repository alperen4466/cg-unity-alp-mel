Shader "Helio/Ceramic" {
 Properties { _Color("Tint",Color)=(1,.45,.08,1) _MainTex("Finish",2D)="white"{} }
 SubShader { Pass {
 Tags {"LightMode"="ForwardBase"}
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 #include "Lighting.cginc"
 struct V {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 norm:TEXCOORD1;float2 uv:TEXCOORD2;};
 sampler2D _MainTex;
 float4 _Color;
 V vert(appdata_base a){
 V o;o.pos=UnityObjectToClipPos(a.vertex);o.world=mul(unity_ObjectToWorld,a.vertex).xyz;
 o.norm=UnityObjectToWorldNormal(a.normal);o.uv=a.texcoord.xy;return o;}
 float4 frag(V i):SV_Target{
 float3 n=normalize(i.norm),l=normalize(UnityWorldSpaceLightDir(i.world)),v=normalize(UnityWorldSpaceViewDir(i.world));
 float lambert=saturate(dot(n,l));
 float highlight=pow(saturate(dot(n,normalize(l+v))),42)*step(.001,lambert);
 float3 pigment=_Color.rgb*(.48+tex2D(_MainTex,i.uv).rgb);
 return float4(pigment*(.52+lambert*_LightColor0.rgb)+highlight*_LightColor0.rgb+pow(1-saturate(dot(v,n)),3)*_Color.rgb,1);}
 ENDCG
 } }
 Fallback "Diffuse"
}
