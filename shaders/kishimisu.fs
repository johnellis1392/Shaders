precision highp float;

// Provided Global Variables from Shader Toy
uniform vec3 iResolution;
uniform float iTime;
uniform float iTimeDelta;
uniform int iFrame;
uniform float iChannelTime[4];

// Based on the Kishimisu Shader Art tutorial for 2D.
#define PI 3.14159625269

float circle(in vec2 uv,const float r){
  vec2 center=vec2(0.);
  return step(r,distance(center,uv));
}

vec3 palette(const float t){
  vec3 a=vec3(.5);
  vec3 b=vec3(.5);
  vec3 c=vec3(1.);
  vec3 d=vec3(.263,.416,.557);
  return a+b*cos(6.28318*(c*t+d));
}

void mainImage(out vec4 fragColor,in vec2 fragCoord){
  vec2 uv=(fragCoord*2.-iResolution.xy)/iResolution.y;
  vec2 uv0=uv;
  vec3 finalColor=vec3(0.);
  
  for(float i=0.;i<4.;i+=1.){
    uv=fract(uv*1.5)-.5;
    
    float d=length(uv)*exp(-length(uv0));
    vec3 color=palette(length(uv0)+i*.4+iTime*.4);
    
    d=sin(d*8.+iTime);
    d=abs(d);
    d=.1/d;
    d=pow(d,1.2);
    d=smoothstep(.1,1.,d);
    finalColor+=color*d;
  }
  
  fragColor=vec4(finalColor,1.);
}
