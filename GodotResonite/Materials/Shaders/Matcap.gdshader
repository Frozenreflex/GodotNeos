shader_type spatial;

// #define _NORMALMAP

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform sampler2D MainTexture : hint_default_white, source_color;
uniform sampler2D NormalMap : hint_normal;
uniform vec4 NormalMap_ST;

void vertex() {
#ifdef _NORMALMAP
	UV = TRANSFORM_TEX(UV, NormalMap_ST);
	BINORMAL = normalize(cross(NORMAL, TANGENT));
#endif
}

void fragment() {
#ifdef _NORMALMAP
	mat3 tangentTransform = mat3(TANGENT, BINORMAL, NORMAL);
	vec3 bumpNormal = texture(NormalMap, TRANSFORM_TEX(UV, NormalMap_ST)).xyz;

	// Compute pertrubed normal, replacing the old one
	NORMAL = normalize(bumpNormal * tangentTransform);
#endif
	// transform the normal into the screen coordinates
	NORMAL = (VIEW_MATRIX * vec4(NORMAL, 1)).xyz;

	// sample the materialcap texture by converting normal to UV
	vec2 uv = (NORMAL.xy * 0.5) + 0.5;
	vec4 col = texture(MainTexture, uv);
	
	ALBEDO = col.rgb;
}
