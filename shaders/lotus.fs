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

float lotus(vec2 uv){
  uv*=2.4;
  float v=0.;
  float d=length(uv);
  d=sin(d*8.);
  float a=atan(uv.y,uv.x);
  float r=cos(8.*a);
  v=abs(d-r);
  v=.05/v;
  return v;
}

void mainImage(out vec4 C,in vec2 I){
  vec2 uv=(2.*I-R.xy)/R.y;
  vec3 col=.5+.5*cos(iTime+uv.xyx+vec3(0,2,4));
  col=mix(black,col,lotus(uv));
  C=vec4(col,1.);
}
