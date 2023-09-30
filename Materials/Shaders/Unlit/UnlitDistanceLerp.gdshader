shader_type spatial;
render_mode unshaded;

// #define WORLDSPACE
#define VERTEXCOLORED

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform vec4 Point = vec4(0);
uniform float Distance = 1;
uniform float Transition = 0.1;
uniform float Cutoff : hint_range(0, 1) = 0.5;

uniform sampler2D NearTexture : hint_default_white;
uniform sampler2D FarTexture : hint_default_white;

uniform vec4 NearColor = vec4(1);
uniform vec4 FarColor = vec4(1);

varying vec4 position;
#ifdef VERTEXCOLORED
varying vec3 vertexColors;
#endif

void vertex()
{
	position = POSITION;
	
	#ifdef VERTEXCOLORED
	vertexColors = COLOR.rgb;
	#endif
}


void fragment()
{
	// TODO Setup Stereo
	
	float _dist = distance(Point.xyz, position.xyz);
	_dist -= Distance;
	
	float _lerp = clamp((_dist / Transition) + (Transition * 0.5), 0, 1);
	
	vec4 cNear = texture(NearTexture, UV) * NearColor;
	vec4 cFar = texture(FarTexture, UV) * FarColor;
	vec4 c = mix(cNear, cFar, _lerp);
	
	#ifdef VERTEXCOLORED
	c.rgb *= vertexColors;
	#endif
	
	ALBEDO = c.rgb;
}