shader_type spatial;
render_mode unshaded;

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform float _Lerp : hint_range(0, 1) = 0;
uniform sampler2D _Lerp_texture : hint_default_white;
uniform vec4 _Lerp_texture_ST = vec4(1,1,0,0);

uniform float _Exp0 : hint_range(0, 1) = 1.0;
uniform float _Exp1 : hint_range(0, 1) = 1.0;

uniform sampler2D _FarTex0 : hint_default_white;
uniform vec4 _FarTex0_ST = vec4(1,1,0,0);
uniform sampler2D _NearTex0 : hint_default_white;
uniform vec4 _NearTex0_ST = vec4(1,1,0,0);
uniform sampler2D _FarTex1 : hint_default_white;
uniform vec4 _FarTex1_ST = vec4(1,1,0,0);
uniform sampler2D _NearTex1 : hint_default_white;
uniform vec4 _NearTex1_ST = vec4(1,1,0,0);

uniform vec4 _FarColor0 : source_color = vec4(0, 0, 0, 1);
uniform vec4 _NearColor0 : source_color = vec4(1, 1, 1, 1);
uniform vec4 _FarColor1 : source_color = vec4(0.2, 0.2, 0.2, 1);
uniform vec4 _NearColor1 : source_color = vec4(0.8, 0.8, 0.8, 0.8);

uniform sampler2D _NormalMap0 : hint_normal;
uniform vec4 _NormalMap0_ST = vec4(1,1,0,0);
uniform sampler2D _NormalMap1 : hint_normal;
uniform vec4 _NormalMap1_ST = vec4(1,1,0,0);

uniform float _LerpPolarPow : hint_range(0, 1) = 1.0;

// #define _TEXTURE
// #define _NORMALMAP
// #define _LERPTEX
// #define _LERPTEX_POLARUV

void fragment() {
	NORMAL = normalize(NORMAL);

	#if defined(_LERPTEX)
	mediump float l = texture(_Lerp_texture, TRANSFORM_TEX(UV, _Lerp_texture_ST)).r;
	#elif defined(_LERPTEX_POLARUV)
	mediump float l = SampleTex2Dpolar(_Lerp_texture, PolarUV(UV * 2.0 - 1.0, _LerpPolarPow), _Lerp_texture_ST).r;
	#else
	mediump float l = _Lerp;
	#endif

	#ifdef _NORMALMAP

	mat3 tangentTransform = mat3(TANGENT, BINORMAL, NORMAL);
	vec3 bumpNormal = 
		mix(texture(_NormalMap0, TRANSFORM_TEX(UV, _NormalMap0_ST)),
			texture(_NormalMap1, TRANSFORM_TEX(UV, _NormalMap1_ST)), l).xyz;

	// Compute pertrubed normal, replacing the old one
	NORMAL = normalize(bumpNormal * tangentTransform);

	#endif

	float fresnel = pow(1.0 - abs(dot(NORMAL, VIEW)), mix(_Exp0, _Exp1, l));

	vec4 farColor = mix(_FarColor0, _FarColor1, l);
	vec4 nearColor = mix(_NearColor0, _NearColor1, l);

	#ifdef _TEXTURE

	farColor *= mix(
		texture(_FarTex0, TRANSFORM_TEX(UV, _FarTex0_ST)),
		texture(_FarTex1, TRANSFORM_TEX(UV, _FarTex1_ST)), l);
	nearColor *= mix(
		texture(_NearTex0, TRANSFORM_TEX(UV, _NearTex0_ST)),
		texture(_NearTex1, TRANSFORM_TEX(UV, _NearTex1_ST)), l);

	#endif

	// compute final color by blending between the two based on the fresnel
	vec4 col = mix(nearColor, farColor, fresnel);
	ALBEDO = col.xyz;
}