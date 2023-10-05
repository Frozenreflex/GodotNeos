shader_type spatial;
render_mode specular_disabled;

uniform vec4 _Color0 : source_color = vec4(1,0,0,1);
uniform vec4 _Color1 : source_color = vec4(0,1,0,1);
uniform vec4 _Color2 : source_color = vec4(0,0,1,1);
uniform vec4 _Color3 : source_color = vec4(1,1,1,1);

uniform sampler2D _MainTex : hint_default_white;
uniform sampler2D _ColorMask : hint_default_black;

uniform sampler2D _NormalMap : hint_normal;
uniform float _NormalScale = 1.0;

uniform vec4 _EmissionColor0 : source_color = vec4(0);
uniform vec4 _EmissionColor1 : source_color = vec4(0);
uniform vec4 _EmissionColor2 : source_color = vec4(0);
uniform vec4 _EmissionColor3 : source_color = vec4(0);

uniform sampler2D _EmissionMap : hint_default_black;

uniform sampler2D _OcclusionMap : hint_default_white;

uniform float _Glossiness : hint_range(0.0, 1.0) = 0.5;
uniform float _Metallic : hint_range(0.0, 1.0) = 0.0;
uniform sampler2D _MetallicMap : hint_default_black;

//#define _ALBEDOTEX
//#define _NORMALMAP
//#define _OCCLUSION
//#define _METALLICMAP
//#define _EMISSIONTEX

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"

void fragment() {
	vec4 mask = texture(_ColorMask, UV);
	mediump vec4 c = _Color0 * mask.r + _Color1 * mask.g + _Color2 * mask.b + _Color3 * mask.a;
	float weight = clamp((1.0 / (mask.r + mask.g + mask.b + mask.a)), 0.0, 1.0);

	c *= weight;

#ifdef _ALBEDOTEX
	c *= texture (_MainTex, UV);
#endif
	ALBEDO = c.rgb;

#ifdef _NORMALMAP
	NORMAL = texture(_NormalMap, UV).rgb * _NormalScale;
#endif

#ifdef _OCCLUSION
	AO = texture(_OcclusionMap, UV).r;
#endif

#ifdef _METALLICMAP
	mediump vec4 m = texture(_MetallicMap, UV);
	
	METALLIC= m.r;
	ROUGHNESS = 1.0 - m.a;
#else
	METALLIC = _Metallic;
	ROUGHNESS = 1.0 - _Glossiness;
#endif

	vec4 emission = _EmissionColor0 * mask.r + _EmissionColor1 * mask.g + _EmissionColor2 * mask.b + _EmissionColor3 * mask.a;
	emission *= weight;

#ifdef _EMISSIONTEX
	emission *= texture(_EmissionMap, UV);
#endif

	mediump float rim = 1.0 - clamp(dot(normalize(VIEW), NORMAL), 0, 1);
	EMISSION = emission.rgb;

	// ALPHA = c.a;
	#if defined(GODOTBLEND)
	#if GODOTBLEND != 0
	ALPHA = c.a;
	#endif
	#endif
}