shader_type spatial;
render_mode unshaded;

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform sampler2D Tex : hint_default_white;
uniform vec4 Tex_ST;
uniform vec4 RightEye_ST;
uniform vec4 Color : source_color;
uniform float Cutoff;

uniform sampler2D OffsetTex;
uniform vec4 OffsetTex_ST;
uniform vec4 OffsetMagnitude;

uniform sampler2D MaskTex;
uniform vec4 MaskTex_ST;

uniform float PolarPow;

uniform float ZTest;

void fragment() {
	#if defined(_TEXTURE) || defined(_TEXTURE_NORMALMAP)

		vec4 _ST;
		#if defined(_RIGHT_EYE_ST)
		if (VIEW_INDEX == 0)
			_ST = Tex_ST;
		else
			_ST = RightEye_ST;
		#else
		_ST = Tex_ST;
		#endif

		#if defined(_POLARUV)
		vec2 uvddx, uvddy;
		vec2 uv = PolarMapping(UV.xy * 2.0 - 1.0, _ST, PolarPow, uvddx, uvddy);
		#else
		vec2 uv = UV.xy * _ST.xy + _ST.zw;
		#endif
					// comment below is from source
					
					// TODO!!! Polar mapping for Offset Texture as well?
					// Polar offets?
		#if defined(_OFFSET_TEXTURE)
		vec4 offset = texture(OffsetTex, TRANSFORM_TEX(UV.xy, OffsetTex_ST));
		uv += offset.xy * OffsetMagnitude.xy;
		#endif

		#if defined(_POLARUV)
		vec4 col = textureGrad(Tex, uv, uvddx, uvddy);
		#else
		vec4 col = texture(Tex, uv);
		#endif

		#if defined(_TEXTURE_NORMALMAP)
		col = col * 0.5 + 0.5;
		#endif

		#if defined(_COLOR)
		col *= Color;
		#endif

	#elif defined(_COLOR)
	vec4 col = Color;
	#else
	vec4 col = vec4(1.0);
	#endif

	#if defined(_MASK_TEXTURE_MUL) || defined(_MASK_TEXTURE_CLIP)
	vec4 mask = texture(MaskTex, TRANSFORM_TEX(UV, MaskTex_ST));

	float mul = (mask.r + mask.g + mask.b) * 0.3333333 * mask.a;

	#ifdef _MASK_TEXTURE_MUL
	col.a *= mul;
	#endif

	#ifdef _MASK_TEXTURE_CLIP
	if (mul - Cutoff <= 0.0)
		discard;
	#endif

	#endif

	#if defined(_ALPHATEST) && !defined(_MASK_TEXTURE_CLIP)
	if (col.a - Cutoff <= 0.0)
		discard;
	#endif

	#ifdef _VERTEXCOLORS
	col *= COLOR;
	#endif

	#ifdef _MUL_RGB_BY_ALPHA
	col.rgb *= col.a;
	#endif
	
	#ifdef _MUL_ALPHA_INTENSITY
	float mulfactor = (col.r + col.g + col.b) * 0.3333333;
	col.a *= mulfactor;
	#endif
	ALBEDO = col.rgb;
	ALPHA = col.a;
}
