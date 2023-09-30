shader_type spatial;
render_mode unshaded, depth_draw_never;

// #define CLIP

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform float Multiply = 1;
uniform float Offset = 0;
uniform float ClipMin = 0;
uniform float ClipMax = 1;
uniform sampler2D DEPTH_TEXTURE : hint_depth_texture;

void fragment() {
	float depth = texture(DEPTH_TEXTURE, SCREEN_UV).x;
	vec3 ndc = vec3(SCREEN_UV * 2.0 - 1.0, depth);
 	vec4 view = INV_PROJECTION_MATRIX * vec4(ndc, 1.0);
  	view.xyz /= view.w;
  	float linear_depth = -view.z;
	
#ifdef CLIP
	linear_depth -= ClipMin;
	linear_depth /= ClipMax - ClipMin;
#endif

	linear_depth *= Multiply;
	linear_depth += Offset;
	linear_depth = clamp(linear_depth, 0.0, 1.0);

	ALBEDO = vec3(linear_depth);
}
