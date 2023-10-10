shader_type spatial;
render_mode specular_disabled;

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"

uniform vec4 _Color : source_color = vec4(0.8, 0.8, 0.8, 1.0);
uniform sampler2D _MainTex : hint_default_white;
uniform sampler2D _SecondaryAlbedo : hint_default_white;

uniform sampler2D _NormalMap : hint_normal;
uniform float _NormalScale : hint_range(0.0, 1.0) = 1.0;

uniform vec4 _EmissionColor : source_color = vec4(0);
uniform sampler2D _EmissionMap : hint_default_black;

uniform vec4 _SecondaryEmissionColor : source_color = vec4(0);
uniform sampler2D _SecondaryEmissionMap : hint_default_black;

uniform sampler2D _OcclusionMap : hint_default_white;

uniform float _Glossiness : hint_range(0.0, 1.0) = 0.5;
uniform float _Metallic : hint_range(0.0, 1.0) = 0.0;
uniform sampler2D _MetallicMap : hint_default_black;

uniform float _AlphaClip : hint_range(0.0, 1.0) = 0.5;

uniform float _OffsetFactor = 0.0;
uniform float _OffsetUnits = 0.0;

uniform float _AlbedoUV = 0;
uniform float _SecondaryAlbedoUV = 0;
uniform float _EmissionUV = 0;
uniform float _SecondaryEmissionUV = 0;
uniform float _NormalUV = 0;
uniform float _OcclusionUV = 0;
uniform float _MetallicUV = 0;

//#define _DUAL_ALBEDO
//#define _ALPHACLIP
//#define _NORMALMAP
//#define _OCCLUSION
//#define _METALLICMAP
//#define _EMISSIONTEX
//#define _DUAL_EMISSIONTEX

// Define vertex func?

void fragment()
{
	vec4 c = texture(_MainTex, UV) * _Color;

#ifdef _DUAL_ALBEDO
	c *= texture(_SecondaryAlbedo, UV2);
#endif

	ALBEDO = c.rgb;

#ifdef _NORMALMAP
	NORMAL = texture(_NormalMap, UV).xyz * _NormalScale;
#endif

#ifdef _OCCLUSION
	AO = texture(_OcclusionMap, UV2).r; // Could also be UV?
#endif

#ifdef _METALLICMAP
	mediump vec4 m = texture(_MetallicMap, UV);

	METALLIC = m.r;
	ROUGHNESS = 1.0 - m.a;
#else
	METALLIC = _Metallic;
	ROUGHNESS = 1.0 - _Glossiness;
#endif

	EMISSION = _EmissionColor.xyz;
#ifdef _EMISSIONTEX
	EMISSION *= texture(_EmissionMap, UV).rgb;
#endif

#ifdef _DUAL_EMISSIONTEX
	EMISSION += texture(_SecondaryEmissionMap, UV2).rgb * _SecondaryEmissionColor.rgb;
#endif
	
#if defined(GODOTBLEND)
#if GODOTBLEND != 0
	ALPHA = tex.a;
#endif
#endif
}