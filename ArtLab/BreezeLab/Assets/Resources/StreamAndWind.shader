Shader "TanTu/StreamAndWind" {
 Properties {
  [PerRendererData] _MainTex("Sprite",2D)="white"{}
  _Color("Tint",Color)=(1,1,1,1)
  [HideInInspector] _RendererColor("Sprite tint",Color)=(1,1,1,1)
  [HideInInspector] _Flip("Flip",Vector)=(1,1,1,1)
  _Mask("River",2D)="black"{}
  _Layer("Layer",Float)=0
 }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="False" "DisableBatching"="True" }
 Cull Off Lighting Off ZWrite Off Blend One OneMinusSrcAlpha
 Pass {
  CGPROGRAM
  #pragma target 3.0
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  struct inputData {float4 vertex:POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR;};
  struct interpolated {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 scene:TEXCOORD1; fixed4 color:COLOR;};
  sampler2D _MainTex, _Mask;
  float4 _MainTex_TexelSize,_Flip;
  fixed4 _RendererColor,_Color;
  float _Layer,_BreezeClock;
  float4 _BreezeHero;
  interpolated vert(inputData i){
   interpolated o;
   i.vertex.xy*=_Flip.xy;
   float4 w=mul(unity_ObjectToWorld,i.vertex);
   float2 scene=float2(w.x,-w.y);
   float t=_BreezeClock;
   o.color=i.color*_RendererColor*_Color;
   if(_Layer>=2){
    float u=i.uv.x,v=i.uv.y;
    float phase=dot(scene,float2(-.008,.0031));
    float gust=.27+.73*smoothstep(-.55,.92,sin(.83*t+phase*.56)+.42*sin(1.31*t+phase*.83));
    float air=gust*(.66+.79*sin(1.91*t+phase)+.29*sin(3.12*t+phase*1.38));
    float flutter=sin(4.32*t+scene.x*.069+scene.y*.027);
    float weight=smoothstep(.36,.98,v)*(1-.72*(1-smoothstep(.02,.24,abs(u-.5))));
    float flex=2.4;
    if(_Layer>2.5&&_Layer<3.5){
     weight=max(weight*.74,smoothstep(.06,.35,abs(u-.5))*smoothstep(.04,.2,v)*(.98-.42*v));
     flex=4.9;
    }
    if(_Layer>3.5&&_Layer<4.5){
     weight=v*v;flex=1.4+min(1,_MainTex_TexelSize.w/320.0);
     float2 nearFoot=scene-_BreezeHero.xy;
     float local=1-smoothstep(9,57,length(nearFoot));
     w.x+=v*local*clamp(nearFoot.x*.18,-4,4)*_BreezeHero.z;
    }
    if(_Layer>4.5&&_Layer<5.5){weight=sin(v*3.14159)*smoothstep(.03,.25,abs(u-.5));flex=3.6;}
    if(_Layer>5.5){weight=smoothstep(.09,.96,v);flex=3.7;}
    w.x+=flex*weight*(air+.27*flutter);
    w.y+=weight*(.43*flutter-.26*air*air);
    o.color.rgb*=1+.035*weight*flutter;
   }
   o.pos=mul(UNITY_MATRIX_VP,w);
   o.uv=i.uv;o.scene=scene;
   return o;
  }
  fixed4 frag(interpolated i):SV_Target{
   float t=_BreezeClock;
   float2 x=i.scene;
   float2 uv=i.uv;
   fixed4 c=tex2D(_MainTex,uv);
   if(_Layer<.5){
    float river=tex2D(_Mask,float2(x.x/4096,1-x.y/2432)).r;
    float wav=sin(x.y*.121+sin(x.x*.048)-t*3.7);
    float ripple=sin(x.y*.24+1.13*sin(x.x*.091+t*.7)-t*6.7);
    float coverage=smoothstep(.42,1,river);
    float edge=saturate(min(min(uv.y,1-uv.y),min(uv.x,1-uv.x))*80);
    float2 d=float2(1.18*wav,2.6*ripple+1.8*wav)*_MainTex_TexelSize.xy;
    fixed3 water=tex2D(_MainTex,uv+d*edge*coverage).rgb;
    float bright=smoothstep(1.48,1.97,wav+ripple)*(.48+.32*sin(x.x*.118+x.y*.044-t*.76));
    float foam=0;
    for(int b=0;b<2;b++){
     float2 a=x-float2(2395-121*b,1360+660*b+94);
     float spread=abs(a.x)*.11;
     float z=a.y-spread;
     foam+=smoothstep(0,11,z)*(1-smoothstep(23,62,z))*(1-smoothstep(68,119,abs(a.x)))*saturate(.27+.37*wav+.36*ripple);
    }
    water+=fixed3(.17,.155,.126)*bright+.021*wav+.019*ripple;
    water=lerp(water,fixed3(.83,.98,.94),foam*.85);
    c.rgb=lerp(c.rgb,water,coverage);
    // Slowly travelling cloud shadows anchored in world space, never in the camera.
    float sun=sin(x.x*.0061+x.y*.0039-.34*t)+.7*sin(x.y*.0128-.0057*x.x+.21*t);
    c.rgb*=lerp(float3(.91,.94,.965),float3(1.023,1.019,1),smoothstep(-1.6,.47,sun));
   }else if(_Layer<1.5){
    // Restrict current to the stream itself. Stone silhouettes stay locked.
    // Geometry mask in the rock-free core of Cascade. No colour-based deformation.
    float run=smoothstep(.331,.377,uv.x)*(1-smoothstep(.594,.632,uv.x));
    float f=run*smoothstep(.088,.237,uv.y)*(1-smoothstep(.714,.883,uv.y));
    float lane=sin(x.x*.27)+sin(x.x*.079)*.87;
    float v=x.y*.088+lane-t*13.1;
    float2 drift=float2(sin(v)*.92,5.5*sin(v*.78)+2.3*sin(v*1.49+lane))*_MainTex_TexelSize.xy;
    fixed3 falling=tex2D(_MainTex,uv+f*drift).rgb;
    c.rgb=lerp(c.rgb,falling+.059*sin(v)+.033*sin(v*2.23+lane)+.024*lane,f*.91);
    c.rgb+=run*smoothstep(.055,.11,uv.y)*.076*(.5+.5*sin(x.y*.19-t*8.2+lane))*(1-smoothstep(.01,.20,uv.y));
   }
   c*=i.color;c.rgb*=c.a;return c;
  }
  ENDCG
 }
 }
}
