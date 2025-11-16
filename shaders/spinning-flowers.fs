precision highp float;

// Provided Global Variables from Shader Toy
uniform vec3 iResolution;
uniform float iTime;
uniform float iTimeDelta;
uniform int iFrame;
uniform float iChannelTime[4];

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
vec3 palette(float t){return A+B*cos(2.*PI*(C*t+D));}
vec3 palette(vec3 t){return A+B*cos(2.*PI*(C*t+D));}

mat2 rot2D(float a){float c=cos(a),s=sin(a);return mat2(c,-s,s,c);}

float sun1(vec2 uv){
  float r,d,a,v;
  d=length(uv);
  a=atan(uv.y,uv.x);
  r=1.+cos(20.*a)/10.;
  v=r-d;
  return smoothstep(0.,.02,v);
}

float sun2(float d,float a,float c){
  float r,v;
  r=1.-abs(cos(c*a))/10.;
  v=r-d;
  return smoothstep(0.,.02,v);
}

float sun3(float d,float a,float c){
  float r,t,v;
  r=1.+abs(cos(c*a))/10.;
  v=r-d;
  return smoothstep(.0,.02,v);
}

float beads(float d,float a,float c){return-sun2(d*1.05,a,c)+sun3(d*.9,a,c);}
float flare(float d,float a,float c){return sun2(d*.85,a,c)-sun3(d*1.15,a,c);}

float f(vec2 uv0){
  uv0*=.6;
  float v,t,c,d,a,i;
  int N;
  c=10.;
  t=dt*.2;
  N=20;
  v=0.;
  i=1.;
  for(int j=1;j<=N;j++){
    vec2 uv=uv0*rot2D(3.*sin(dt+i*.09));
    d=length(uv);
    a=atan(uv.y,uv.x);
    if(j%2==0)v+=beads(d*i,a,c);
    else v+=flare(d*i,a,c);
    i*=1.6;
  }
  return v;
}

void mainImage(out vec4 C,in vec2 I){
  vec2 uv=(2.*I-R.xy)/R.y;
  vec3 col=.5+.5*cos(iTime+uv.xyx+vec3(0,2,4));
  col=mix(black,col,f(uv));
  C=vec4(col,1.);
}
