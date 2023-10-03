shader_type spatial;
render_mode unshaded;

#define TEXTURE_LERPCOLOR

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/LinearDepth.gdshaderinc"

uniform vec4 Tint : source_color = vec4(1);
uniform sampler2D MainTex : hint_default_white;
uniform vec4 MainTex_ST;
uniform sampler2D DEPTH_TEXTURE : hint_depth_texture;

void fragment() {
	float linear_depth = GetLinearDepth(DEPTH_TEXTURE, SCREEN_UV, INV_PROJECTION_MATRIX);
	mediump vec4 color = vec4(1);
	
#ifdef MAIN_TEXTURE	
	color = texture(MainTex, UV);
#endif

#ifdef TEXTURE_LERPCOLOR
	mediump float l = (color.r + color.g + color.b) * 0.3333333333;
	mediump vec4 lerpC = mix(color, Tint, l);

	color = vec4(lerpC.rgb, lerpC.a * color.a);
#else
	color *= COLOR * Tint;
#endif

#if defined(_MASK_TEXTURE_MUL) || defined(_MASK_TEXTURE_CLIP)
	vec4 mask = tex2D(_MaskTex, TRANSFORM_TEX(IN.texcoord, _MaskTex));

	float mul = (mask.r + mask.g + mask.b) * 0.3333333 * mask.a;

#ifdef _MASK_TEXTURE_MUL
	color.a *= mul;
#endif

#ifdef _MASK_TEXTURE_CLIP
	if (mul - _Cutoff <= 0)
		discard;
#endif

#endif // MASK TEXTURE

#if defined(ALPHACLIP) && !defined(_MASK_TEXTURE_CLIP)
	clip(color.a - _Cutoff);
#endif

#ifdef OVERLAY
	float sceneZ = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(IN.projPos)));
	float partZ = IN.projPos.z;

	if (partZ > sceneZ)
		color *= _OverlayTint;
#endif

	ALBEDO = color.rgb;
}