precision highp float;

// Provided Global Variables from Shader Toy
uniform vec3 iResolution;
uniform float iTime;
uniform float iTimeDelta;
uniform int iFrame;
uniform float iChannelTime[4];

// Basic template for new 3D projects with RayMarching,
// Based on the Kishimisu 3D tutorial.
#define PI 3.14159
#define R iResolution
#define dt iTime

const vec3
black=vec3(0.),
white=vec3(1.),
origin=vec3(0.),
A=vec3(.5),
B=vec3(.5),
C=vec3(1.),
D=vec3(0,.2,.4);
vec3 palette(float t){return A+B*cos(2.*PI*(C*t+D));}
vec3 palette(vec3 t){return A+B*cos(2.*PI*(C*t+D));}

mat2 rot2D(float a){float c=cos(a),s=sin(a);return mat2(c,-s,s,c);}
vec3 rot3D(vec3 p,vec3 axis,float a){return mix(dot(axis,p)*axis,p,cos(a))+cross(axis,p)*sin(a);}

float smin(float a,float b,float k){float h=max(k-abs(a-b),0.)/k;return min(a,b)-h*h*h*k*(1./6.);}

float Sphere(vec3 p,float r){return length(p)-r;}
float Box(vec3 p,vec3 b){vec3 q=abs(p)-b;return length(max(q,0.))+min(0.,max(q.x,max(q.y,q.z)));}
float Union(float a,float b){return min(a,b);}

float map(vec3 p){
  vec3 q;
  float v,s,b,g;
  s=Sphere(p-vec3(3.*sin(dt),0.,0.),1.);
  q=p;q-=vec3(1.,0.,0.);q.xy*=rot2D(iTime);//Translate->Rotate->Scale
  b=Box(q*4.,vec3(1.))/4.;
  g=p.y+.75;
  v=smin(s,b,2.);
  v=smin(v,g,1.);
  return v;
}

void mainImage(out vec4 C,in vec2 I){
  vec2 uv=(2.*I-R.xy)/R.y;
  vec3 col,ro,rd,p;
  float t,d,N;
  
  ro=vec3(0.,0.,-3);
  rd=normalize(vec3(uv,1.));
  col=black;
  t=0.;N=80.;
  
  for(float i=0.;i<N;i++){
    p=ro+rd*t;
    d=map(p);
    t+=d;
    if(d<.001||d>100.)break;
  }
  
  col=vec3(t*.2);
  C=vec4(col,1.);
}
