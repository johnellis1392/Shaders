precision highp float;

// Provided Global Variables from Shader Toy
uniform vec3 iResolution;
uniform float iTime;
uniform float iTimeDelta;
uniform int iFrame;
uniform float iChannelTime[4];

#define PI 3.14159

const vec3 black=vec3(0.);
const vec3 white=vec3(1.);

const vec3 a=vec3(.5);
const vec3 b=vec3(.5);
const vec3 c=vec3(1.);
const vec3 d=vec3(0.,.33,.67);
vec3 palette(float t){
  return a+b*cos(2.*PI*(c*t+d));
}

float spiral(vec2 uv,float c){
  float r=distance(vec2(0.),uv);
  float alpha=atan(uv.y,uv.x);
  float n=round((r/c-alpha)/(2.*PI));
  float dr=r-c*(alpha+2.*PI*n);
  const float th=.01;
  return 1.-smoothstep(0.,th,abs(dr));
}

float singleSpiral(vec2 uv){
  float c=.02;
  float r=distance(vec2(0.),uv);
  float alpha=atan(uv.y,uv.x);
  float n=round((r/c-alpha)/(2.*PI));
  float dr=r-c*(alpha+2.*PI*n);
  dr=abs(dr);
  dr=.005/dr;
  dr=pow(dr,1.4);
  return dr;
}

mat2 rot2D(float angle){
  float s=sin(angle),c=cos(angle);
  return mat2(c,-s,s,c);
}

float tripleSpiral(vec2 uv){
  float v=0.;
  const float N=3.;
  const float dtheta=2.*PI/N;
  float dt=5.*iTime;
  mat2 rot=rot2D(dt);
  float c=.02;
  float r0=.75;
  for(float i=0.;i<N;i++){
    float r=r0*(((sin(iTime)+1.)/2.)+.5);
    float x=r*cos(dtheta*i);
    float y=r*sin(dtheta*i);
    v=max(v,spiral(rot*(uv+vec2(x,y)),c));
  }
  return v;
}

vec3 pretty(vec2 uv){
  vec2 uv0=uv;
  float d=distance(vec2(0.),uv);
  float v=max(
    singleSpiral(uv*rot2D(-iTime*2.)),
    singleSpiral(uv*vec2(-1.,1.)*rot2D(-iTime*2.))
  );
  vec2 col_uv=uv0*rot2D(-(d*10.-iTime));
  float t=atan(col_uv.y,col_uv.x)/(2.*PI);
  vec3 col=palette(sin(t*2.+d+iTime*.7)*.5+.5);
  col=mix(black,col,v);
  return col;
}

void mainImage(out vec4 fragColor,in vec2 fragCoord){
  vec2 uv0=(2.*fragCoord-iResolution.xy)/iResolution.y;
  vec2 uv=uv0;
  float d0=distance(vec2(0.),uv);
  vec3 col=vec3(0.);
  for(float i=0.;i<3.;i++){
    float d=distance(vec2(0.),uv);
    float v=max(
      singleSpiral(uv*rot2D(-iTime*2.)),
      singleSpiral(uv*vec2(-1.,1.)*rot2D(-iTime*2.))
    );
    vec2 col_uv=uv0*rot2D(-(d*10.-iTime));
    float t=atan(col_uv.y,col_uv.x)/(2.*PI);
    vec3 c=palette(sin(t*2.+d+iTime*.7)*cos(t*d0+iTime*.2));
    col+=mix(black,c,v);
    uv=fract(uv*.932)-.5;
  }
  
  fragColor=vec4(col,1.);
}
