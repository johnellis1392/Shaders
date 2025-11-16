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
const vec3 d=vec3(.0,.33,.67);
vec3 palette(float t){
  return a+b*cos(2.*PI*(c*t+d));
}

mat2 rot2D(float a){
  float s=sin(a),c=cos(a);
  return mat2(c,-s,s,c);
}

vec2 imul(vec2 a,vec2 b){
  return vec2(
    a.x*b.x-a.y*b.y,
    a.x*b.y+a.y*b.x
  );
}

vec3 mandelbrot(vec2 uv){
  vec2 z=vec2(0.);
  vec2 c=uv;
  
  float i=0.;
  const float N=100.;
  for(;i<N;i++){
    z=imul(z,z)+c;
    if(abs(dot(z,z))>4.)break;
  }
  
  if(i>=N)return black;
  else return palette(i/N*5.);
}

void mainImage(out vec4 fragColor,in vec2 fragCoord){
  vec2 uv=(2.*fragCoord-iResolution.xy)/iResolution.y;
  uv*=rot2D(-PI/2.);
  uv.x-=.5;
  uv=uv/vec2(exp(iTime*.3))+vec2(.3,.0174962);
  
  vec3 col=mandelbrot(uv);
  
  fragColor=vec4(col,1.);
}
