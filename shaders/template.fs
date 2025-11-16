precision highp float;

// Provided Global Variables from Shader Toy
uniform vec3 iResolution;
uniform float iTime;
uniform float iTimeDelta;
uniform int iFrame;
uniform float iChannelTime[4];

// Basic template for new projects
#define PI 3.14159
#define R iResolution
#define dt iTime

const vec3
black=vec3(0.),
white=vec3(1.),
A=vec3(.5),
B=vec3(.5),
C=vec3(1.),
D=vec3(0,.2,.4);
vec3 palette(vec3 t){return A+B*cos(2.*PI*(C*t+D));}
vec3 palette(float t){return palette(vec3(t));}

mat2 rot2D(float a){float c=cos(a),s=sin(a);return mat2(c,-s,s,c);}

void mainImage(out vec4 C,in vec2 I){
  vec2 uv=(2.*I-R.xy)/R.y;
  vec3 col=.5+.5*cos(iTime+uv.xyx+vec3(0,2,4));
  C=vec4(col,1.);
}
