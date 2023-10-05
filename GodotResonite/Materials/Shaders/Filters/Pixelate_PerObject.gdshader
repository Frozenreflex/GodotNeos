shader_type spatial;
render_mode unshaded;

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform vec4 Resolution = vec4(100, 100, 0, 0);
uniform sampler2D ResolutionTex : hint_default_white;
uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_linear_mipmap;

void fragment() {
#ifdef RESOLUTION_TEX
	vec2 size = Resolution.xy * texture(ResolutionTex, TRANSFORM_TEX(SCREEN_UV, texture(ResolutionTex, SCREEN_UV))).rg;
#else
	vec2 size = Resolution.xy;
#endif
	vec2 grabbedUv = round(SCREEN_UV * size) / size;

	ALBEDO = texture(SCREEN_TEXTURE, grabbedUv).rgb;
	// ALPHA = 0.9f;
}
