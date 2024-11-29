shader_type spatial;
render_mode unshaded;

// #define LERP

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform sampler3D LUT : hint_default_black; // Need to define this to avoid unallocated memory
uniform sampler3D SecondaryLUT : hint_default_black; // This too
uniform float Lerp : hint_range(0, 1) = 0; // Specified in shader
uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_linear_mipmap;

void fragment() {
	vec3 c = texture(SCREEN_TEXTURE, SCREEN_UV).rgb;

#ifdef LERP
	vec3 c0 = texture(LUT, c.rgb).rgb;
	vec3 c1 = texture(SecondaryLUT, c.rgb).rgb;

	c = mix(c0, c1, Lerp);
#else
	c = texture(LUT, c.rgb).rgb;
#endif

	ALBEDO = c;
}

