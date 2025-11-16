precision highp float;

// Provided Global Variables from Shader Toy
uniform vec3 iResolution;
uniform float iTime;
uniform float iTimeDelta;
uniform int iFrame;
uniform float iChannelTime[4];

#define PI 3.14159
#define dt iTime

const vec3
black=vec3(0.),
A=vec3(1.0784,.5,.5),
B=vec3(.2484,.3184,.5),
C=vec3(-.621,.8784,.6184),
D=vec3(.0,.33,.67);
vec3 palette(vec3 t){return A+B*cos(2.*PI*(C*t+D));}

float square(vec2 uv,vec2 p,vec2 s){
  return step(p.x,uv.x)
  *(1.-step(p.x+s.x,uv.x))
  *step(p.y,uv.y)
  *(1.-step(p.y+s.y,uv.y));
}

float sierpinski(vec2 uv){
  const float T=1./3.;
  float v=0.;
  for(int i=0;i<6;i++){
    v=max(v,square(uv,vec2(T),vec2(T)));
    uv=fract(uv*3.);
  }
  return v;
}

void mainImage(out vec4 fragColor,in vec2 fragCoord){
  vec2 uv=fragCoord/iResolution.xy;
  float v=sierpinski(uv);
  float t=dt*.3;
  vec3 c=palette(sin(uv.xyx+t)*cos(uv.yxy+t));
  vec3 col=mix(black,c,v);
  fragColor=vec4(col,1.);
}
