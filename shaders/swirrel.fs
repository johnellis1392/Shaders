precision highp float;

// Provided Global Variables from Shader Toy
uniform vec3 iResolution;
uniform float iTime;
uniform float iTimeDelta;
uniform int iFrame;
uniform float iChannelTime[4];

#define PI 3.14159
#define R iResolution

const vec3 black=vec3(0.);
float swirle(vec2 uv){
  uv*=2.;
  float a=atan(uv.y,uv.x);
  float d=length(uv);
  
  float v=0.;
  
  d=abs(sin(d*8.+iTime));
  float r=0.;
  r=.8*abs(cos(10.*a));
  v=.1/abs(d-r);
  return v;
}

void mainImage(out vec4 C,in vec2 I){
  vec2 uv=(2.*I-R.xy)/R.y;
  vec3 col=.5+.5*cos(iTime+uv.xyx+vec3(0,2,4));
  col=mix(black,col,swirle(uv));
  C=vec4(col,1.);
}
