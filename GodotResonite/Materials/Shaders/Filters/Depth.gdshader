shader_type spatial;
render_mode unshaded, depth_draw_never;

// #define CLIP

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/LinearDepth.gdshaderinc"

uniform float Multiply = 1;
uniform float Offset = 0;
uniform float ClipMin = 0;
uniform float ClipMax = 1;
uniform sampler2D DEPTH_TEXTURE : hint_depth_texture;

void fragment() {
  	float linear_depth = GetLinearDepth(DEPTH_TEXTURE, SCREEN_UV, INV_PROJECTION_MATRIX);
	
#ifdef CLIP
	linear_depth -= ClipMin;
	linear_depth /= ClipMax - ClipMin;
#endif

	linear_depth *= Multiply;
	linear_depth += Offset;
	linear_depth = clamp(linear_depth, 0.0, 1.0);

	ALBEDO = vec3(linear_depth);
}
