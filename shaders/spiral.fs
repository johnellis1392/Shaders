precision highp float;

// Provided Global Variables from Shader Toy
uniform vec3 iResolution;
uniform float iTime;
uniform float iTimeDelta;
uniform int iFrame;
uniform float iChannelTime[4];

#define PI 3.14159

vec3 black=vec3(0.);
vec3 white=vec3(1.);
vec3 red=vec3(1.,0.,0.);

float circle(vec2 uv,vec2 pos,float r){
  float margin=r*.01;
  return 1.-smoothstep(r,r+margin,distance(uv,pos));
}

float circleBorder(vec2 uv,vec2 pos,float r,float t){
  float d=distance(uv,pos);
  return 1.-(smoothstep(r,r+t,d)
  +(1.-smoothstep(r-t,r,d)));
}

vec3 hsb2rgb(in vec3 c){
  vec3 rgb=clamp(abs(mod(c.x*6.+vec3(0.,4.,2.),6.)-3.)-1.,0.,1.);
  rgb=rgb*rgb*(3.-2.*rgb);
  return c.z*mix(vec3(1.),rgb,c.y);
}

// Color experiemnts
void ex1(out vec4 fragColor,in vec2 fragCoord){
  vec2 uv=(2.*fragCoord-iResolution.xy)/iResolution.y;
  vec2 uv0=uv;
  uv=fract(uv)*2.-1.;
  
  vec3 color=black;
  vec2 center=vec2(0.);
  color=mix(color,red,circle(uv,center,1.));
  for(float i;i<=1.;i+=.1){
    float r=i*(sin(iTime)+1.)/2.;
    float t=.1;
    
    vec3 c=hsb2rgb(vec3(360.*i/60.,1.,1.));
    color=mix(
      color,
      c,
      circleBorder(uv,center,r,t)
    );
  }
  
  fragColor=vec4(color,1.);
}

// Hypnosis circles
void ex2(out vec4 fragColor,in vec2 fragCoord){
  vec2 uv=(2.*fragCoord-iResolution.xy)/iResolution.y;
  vec3 color=black;
  
  float d=fract(distance(uv,vec2(0.))*5.+iTime);
  float r=.8*(sin(iTime)+1.)/2.+.1;
  float pct=smoothstep(r,r+.1,d);
  color=vec3(pct);
  
  fragColor=vec4(color,1.);
}

void ex3(out vec4 fragColor,in vec2 fragCoord){
  vec2 uv=(2.*fragCoord-iResolution.xy)/iResolution.y;
  vec3 color=black;
  
  float r=distance(uv,vec2(0.));
  //float a = atan(uv.y, uv.x);
  float a=atan(abs(uv.y),abs(uv.x))*(sin(iTime)+1.)/2.;
  float pct=1.-step(1.,r);
  color=vec3(pct*a);
  
  fragColor=vec4(color,1.);
}

// Working Spiral, shamelessly stolen from here: https://www.shadertoy.com/view/WtjSWt
void ex4(out vec4 fragColor,in vec2 fragCoord){
  vec2 uv=(2.*fragCoord-iResolution.xy)/iResolution.y;
  vec3 color=vec3(0.);
  
  float dis=.5;
  float t=.05;
  float b=.01;
  float w=.1;
  float r=distance(uv,vec2(0.));
  //float r = length(uv);
  float a=atan(uv.y,uv.x);
  float n=3.;
  float offset=r+a/(1./pow(2.,n)*PI)*dis;
  float c=mod(offset-iTime,dis);
  
  float pct=smoothstep(c-t-b,c-t,w)
  -smoothstep(c+t,c+t+b,w);
  
  color=vec3(pct);
  fragColor=vec4(color,1.);
}

void mainImage(out vec4 fragColor,in vec2 fragCoord){
  //ex1(fragColor, fragCoord);
  //ex2(fragColor, fragCoord);
  //ex3(fragColor, fragCoord);
  ex4(fragColor,fragCoord);
}
