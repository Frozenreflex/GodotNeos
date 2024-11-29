shader_type spatial;
render_mode unshaded;

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform vec4 LevelsR = vec4(0, 1, 0, 0);
uniform vec4 LevelsG = vec4(0, 0, 1, 0);
uniform vec4 LevelsB = vec4(1, 0, 0, 0);
uniform vec4 ClampMin = vec4(0, 0, 0, 0);
uniform vec4 ClampMax = vec4(2, 2, 2, 0);

uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_linear_mipmap;

void fragment() {
	mediump vec4 c = texture(SCREEN_TEXTURE, SCREEN_UV);

	c.rgb = (mat3(LevelsR.xyz, LevelsG.xyz, LevelsB.xyz) * c.rgb) + vec3(LevelsR.w, LevelsG.w, LevelsB.w);
	
	c.rgb = max(ClampMin.xyz, c.rgb);
	c.rgb = min(ClampMax.xyz, c.rgb);

	ALBEDO = c.rgb;
}
