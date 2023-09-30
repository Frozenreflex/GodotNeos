shader_type spatial;
render_mode unshaded;

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform float Lerp = 1.0;
uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_linear_mipmap;

void fragment() {	
	vec3 c = texture(SCREEN_TEXTURE, SCREEN_UV).rgb;
	ALBEDO = mix(c, vec3(1.0, 1.0, 1.0) - c, Lerp);
}
