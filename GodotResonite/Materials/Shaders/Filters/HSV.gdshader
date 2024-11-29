shader_type spatial;
render_mode unshaded;

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform vec4 HSVOffset = vec4(0.2, 0.2, 0.2, 0.0);
uniform vec4 HSVMul = vec4(1);
uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_linear_mipmap;

void fragment() {
	vec3 c = texture(SCREEN_TEXTURE, SCREEN_UV).rgb;
	vec3 hsv = rgb_to_hsv_no_clip(c);

	hsv *= HSVMul.xyz;
	hsv += HSVOffset.xyz;
	hsv.x = fract(hsv.x);
	hsv.y = mix(hsv.y, 0, 1);

	c = hsv_to_rgb(hsv);

	ALBEDO = c;
}