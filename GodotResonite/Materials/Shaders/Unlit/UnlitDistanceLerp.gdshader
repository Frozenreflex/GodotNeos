shader_type spatial;
render_mode unshaded;

//#define WORLD_SPACE
//#define VERTEXCOLORED
//#define ALPHA_TEST

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform vec4 Point = vec4(0);
uniform float Distance = 1;
uniform float Transition = 0.1;
uniform float Cutoff : hint_range(0, 1) = 0.5;

uniform sampler2D NearTexture : hint_default_white;
uniform sampler2D FarTexture : hint_default_white;

uniform vec4 NearColor : source_color = vec4(1);
uniform vec4 FarColor : source_color = vec4(1);

varying vec4 position;

#ifdef VERTEXCOLORED
varying vec3 vertexColors;
#endif

void vertex()
{
	
#ifdef WORLD_SPACE
	position = MODELVIEW_MATRIX * vec4(VERTEX, 1);
#else
	position = vec4(VERTEX, 1);
#endif

#ifdef VERTEXCOLORED
	vertexColors = COLOR.rgb;
#endif
}


void fragment()
{
	float _dist = distance(Point.xyz, position.xyz);
	_dist -= Distance;
	
	float _lerp = clamp((_dist / Transition) + (Transition * 0.5), 0.0, 1.0);
	
	vec4 cNear = texture(NearTexture, UV) * NearColor;
	vec4 cFar = texture(FarTexture, UV) * FarColor;
	vec4 c = mix(cNear, cFar, _lerp);
	
#ifdef VERTEXCOLORED
	c.rgb *= vertexColors;
#endif
	
#ifdef ALPHA_TEST
	if (c.a - Cutoff <= 0.0)
		discard;
#endif

	ALBEDO = c.rgb;
}