shader_type spatial;
render_mode unshaded, depth_test_disabled, depth_draw_always;

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"
	
uniform vec4 FarColor : source_color = vec4(0.0, 0.0, 0.0, 1.0);
uniform vec4 NearColor : source_color = vec4(1.0);
uniform float Exp : hint_range(0.0, 1.0) = 1.0;
uniform float PolarPow = 1.0;
uniform float Cutoff : hint_range(0,1) = 0.5;

uniform sampler2D FarTex : hint_default_white;
uniform vec4 FarTex_ST = vec4(1, 1, 0, 0);

uniform sampler2D NearTex : hint_default_white;
uniform vec4 NearTex_ST = vec4(1, 1, 0, 0);

uniform sampler2D NormalMap : hint_normal;
uniform vec4 NormalMap_ST = vec4(1, 1, 0, 0);
uniform float NormalScale : hint_range(0.0, 1.0) = 1.0;

uniform sampler2D MaskTex : hint_default_white;
uniform vec4 MaskTex_ST = vec4(1, 1, 0, 0);

varying vec4 vColor;

//#define NormalMap
//#define _TEXTURE
//#define _POLARUV
//#define _MASK_TEXTURE_MUL
//#define _MASK_TEXTURE_CLIP
//#define _ALPHATEST
//#define _VERTEXCOLORS
//#define _MUL_ALPHA_INTENSITY

void vertex() {
	vColor = COLOR;
}

void fragment() {
	// UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
	NORMAL = normalize(NORMAL);

	#ifdef NormalMap

	mat3 tangentTransform = mat3(TANGENT, BINORMAL, NORMAL);
	vec3 bumpNormal = texture(NormalMap, TRANSFORM_TEX(UV, NormalMap_ST)).xyz * NormalScale;

	// Compute pertrubed normal, replacing the old one
	NORMAL = normalize(bumpNormal * tangentTransform);

	#endif

	float fresnel = pow(1.0 - abs(dot(NORMAL, VIEW)), Exp);

	mediump vec4 farColor = FarColor;
	mediump vec4 nearColor = NearColor;

	#ifdef _TEXTURE

		#ifdef _POLARUV
		mediump vec2 polarUv = PolarUV(UV * 2.0 - 1.0, PolarPow);
		farColor *= SampleTex2Dpolar(FarTex, polarUv, FarTex_ST);
		nearColor *= SampleTex2Dpolar(NearTex, polarUv, NearTex_ST);
		#else
		farColor *= texture(FarTex, TRANSFORM_TEX(UV, FarTex));
		nearColor *= texture(NearTex, TRANSFORM_TEX(UV, NearTex));
		#endif

	#endif

	// compute final color by blending between the two based on the fresnel

	mediump vec4 col = mix(nearColor, farColor, fresnel);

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

#if defined(_VERTEXCOLORS)
	col *= vColor;
#endif

#ifdef _MUL_ALPHA_INTENSITY
	float mulfactor = (col.r + col.g + col.b) * 0.3333333;
	col.a *= mulfactor * mulfactor;
#endif

	ALBEDO = col.xyz;
}