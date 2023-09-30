shader_type spatial;
render_mode unshaded;

// #define GRADIENT

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform float RatioR = 0.3;
uniform float RatioG = 0.59;
uniform float RatioB = 0.11;
uniform float Lerp = 1.0;
uniform sampler2D Gradient2D : hint_default_black;
uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_linear_mipmap;

void fragment() {
	vec4 c = texture(SCREEN_TEXTURE, SCREEN_UV);
	float grayscale = c.r * RatioR + c.g * RatioG + c.b * RatioB;

#ifdef GRADIENT
	vec3 newColor = texture(Gradient2D, vec2(grayscale, 0.0)).xyz;
#else
	vec3 newColor = vec3(grayscale);
#endif

	ALBEDO = mix(c.rgb, newColor, Lerp);
}
