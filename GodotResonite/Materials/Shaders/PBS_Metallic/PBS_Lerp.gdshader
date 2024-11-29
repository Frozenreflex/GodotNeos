shader_type spatial;
render_mode specular_disabled;

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/PBSStandard.gdshaderinc"

// #define _LERPTEX
// #define _ALBEDOTEX
// #define _NORMALMAP
// #define _OCCLUSION
// #define _EMISSIONTEX
// #define _METALLICMAP

uniform vec4 _Color0 : source_color = vec4(1);
uniform vec4 _Color1 : source_color = vec4(1);

uniform float _Lerp : hint_range(0.0, 1.0) = 0.0;
uniform sampler2D _LerpTex : hint_default_black;

uniform sampler2D _MainTex0 : hint_default_white;
uniform sampler2D _MainTex1 : hint_default_white;

uniform sampler2D _NormalMap0 : hint_normal;
uniform sampler2D _NormalMap1 : hint_normal;
uniform float _NormalScale0 : hint_range(0.0, 1.0) = 1.0;
uniform float _NormalScale1 : hint_range(0.0, 1.0) = 1.0;

uniform vec4 _EmissionColor0 : source_color = vec4(0);
uniform vec4 _EmissionColor1 : source_color = vec4(0);

uniform sampler2D _EmissionMap0 : hint_default_black;
uniform sampler2D _EmissionMap1 : hint_default_black;

uniform sampler2D _Occlusion0 : hint_default_white;
uniform sampler2D _Occlusion1 : hint_default_white;

uniform float _Glossiness0 : hint_range(0.0, 1.0) = 0.5;
uniform float _Glossiness1 : hint_range(0.0, 1.0) = 0.5;

uniform float _Metallic0 : hint_range(0.0, 1.0) = 0.0;
uniform float _Metallic1 : hint_range(0.0, 1.0) = 0.0;

uniform sampler2D _MetallicMap0 : hint_default_white;
uniform sampler2D _MetallicMap1 : hint_default_white;

void fragment() {

#ifdef _LERPTEX
	mediump float l = texture(_LerpTex, UV).r;
#else
	mediump float l = _Lerp;
#endif

    vec4 c0 = _Color0;
    vec4 c1 = _Color1;
#ifdef _ALBEDOTEX
    c0 *= texture(_MainTex0, UV);
    c1 *= texture(_MainTex1, UV);
#endif

	vec4 c = mix(c0, c1, l);
	ALBEDO = c.rgb;
	
	// ALPHA = c.a;
	#if defined(GODOTBLEND)
	#if GODOTBLEND != 0
	ALPHA = c.a;
	#endif
	#endif
	
#ifdef _NORMALMAP
	vec3 n0 = (texture(_NormalMap0, UV) * _NormalScale0).xyz;
	vec3 n1 = (texture(_NormalMap1, UV) * _NormalScale1).xyz;
	
	NORMAL = mix(n0, n1, l);
#endif

// Occlusion (duh)
#ifdef _OCCLUSION
	AO = mix(texture(_Occlusion0, UV).r, texture(_Occlusion1, UV).r, l);
#endif

// Emission
	mediump vec3 e0 = _EmissionColor0.rgb;
	mediump vec3 e1 = _EmissionColor1.rgb;

#ifdef _EMISSIONTEX
	e0 *= texture(_EmissionMap0, UV).rgb;
	e1 *= texture(_EmissionMap1, UV).rgb;
#endif

	EMISSION = mix(e0, e1, l);
	
// Metallic and smoothness
#ifdef _METALLICMAP
	mediump vec4 m0 = texture(_MetallicMap0, UV);
	mediump vec4 m1 = texture(_MetallicMap1, UV);

	mediump vec4 m = mix(m0, m1, l);

	METALLIC = m.r;
	ROUGHNESS = 1.0 - m.a;
#else
	METALLIC = mix(_Metallic0, _Metallic1, l);
	ROUGHNESS = 1.0 - mix(_Glossiness0, _Glossiness1, l);
#endif
}