shader_type spatial;
render_mode unshaded;

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform float Threshold = 0.5;
uniform float Transition = 0.01;
uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_linear_mipmap;

void fragment() {
	vec3 c = texture(SCREEN_TEXTURE, SCREEN_UV).rgb;

	c -= Threshold;
	c /= Transition;
	c += Transition * 0.5;

	ALBEDO = clamp(c, 0, 1);
}

