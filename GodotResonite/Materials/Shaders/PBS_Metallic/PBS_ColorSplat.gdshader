shader_type spatial;
render_mode specular_disabled;

uniform sampler2D _ColorMap : hint_default_white;
uniform sampler2D _PackedHeightMap : hint_default_white;

uniform vec4 _Color0 : source_color = vec4(1);
uniform vec4 _Color1 : source_color = vec4(1);
uniform vec4 _Color2 : source_color = vec4(1);
uniform vec4 _Color3 : source_color = vec4(1);

uniform float _HeightTransitionRange : hint_range(0.0, 1.0) = 0.1;

uniform sampler2D _Albedo0 : hint_default_white;
uniform sampler2D _Albedo1 : hint_default_white;
uniform sampler2D _Albedo2 : hint_default_white;
uniform sampler2D _Albedo3 : hint_default_white;

uniform sampler2D _PackedNormalMap01 : hint_normal;
uniform sampler2D _PackedNormalMap23 : hint_normal;

uniform float _NormalScale0 : hint_range(0.0, 1.0) = 1.0;
uniform float _NormalScale1 : hint_range(0.0, 1.0) = 1.0;
uniform float _NormalScale2 : hint_range(0.0, 1.0) = 1.0;
uniform float _NormalScale3 : hint_range(0.0, 1.0) = 1.0;

uniform vec4 _EmissionColor0 : source_color = vec4(0);
uniform vec4 _EmissionColor1 : source_color = vec4(0);
uniform vec4 _EmissionColor2 : source_color = vec4(0);
uniform vec4 _EmissionColor3 : source_color = vec4(0);

uniform sampler2D _EmissionMap0 : hint_default_white;
uniform sampler2D _EmissionMap1 : hint_default_white;
uniform sampler2D _EmissionMap2 : hint_default_white;
uniform sampler2D _EmissionMap3 : hint_default_white;

uniform sampler2D _PackedEmissionMap : hint_default_white;

uniform sampler2D _MetallicGloss01 : hint_default_black;
uniform sampler2D _MetallicGloss23 : hint_default_black;

uniform float _Glossiness0 : hint_range(0.0, 1.0) = 0.5;
uniform float _Glossiness1 : hint_range(0.0, 1.0) = 0.5;
uniform float _Glossiness2 : hint_range(0.0, 1.0) = 0.5;
uniform float _Glossiness3 : hint_range(0.0, 1.0) = 0.5;

uniform float _Metallic0 : hint_range(0.0, 1.0) = 0.0;
uniform float _Metallic1 : hint_range(0.0, 1.0) = 0.0;
uniform float _Metallic2 : hint_range(0.0, 1.0) = 0.0;
uniform float _Metallic3 : hint_range(0.0, 1.0) = 0.0;

//#define _NORMALMAP
//#define _PACKED_NORMALMAP
//#define _HEIGHTMAP
//#define _METALLICMAP
//#define _EMISSIONTEX
//#define _PACKED_EMISSIONTEX

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"

void fragment() {
	vec4 map = texture(_ColorMap, UV);

#ifdef _HEIGHTMAP
	vec4 heights = texture(_PackedHeightMap, UV);

	heights *= map; // multiply heights by the map contribution

	float maxHeight = max(max(heights.x, heights.y), max(heights.z, heights.w));

	heights -= maxHeight;
	heights += _HeightTransitionRange;
	heights /= _HeightTransitionRange;
	map = clamp(heights, 0, 1);
#endif

	// normalize the map, so all components add up to 1
	map /= map.x + map.y + map.z + map.w;

	vec4 c0 = texture(_Albedo0, UV) * _Color0;
	vec4 c1 = texture(_Albedo1, UV) * _Color1;
	vec4 c2 = texture(_Albedo2, UV) * _Color2;
	vec4 c3 = texture(_Albedo3, UV) * _Color3;

	vec4 c = c0 * map.x + c1 * map.y + c2 * map.z + c3 * map.w;

	ALBEDO = c.rgb;
	
	// ALPHA = c.a;
	#if defined(GODOTBLEND)
	#if GODOTBLEND != 0
	ALPHA = c.a;
	#endif
	#endif

	mediump vec4 e0 = _EmissionColor0;
	mediump vec4 e1 = _EmissionColor1;
	mediump vec4 e2 = _EmissionColor2;
	mediump vec4 e3 = _EmissionColor3;

#ifdef _EMISSIONTEX
	e0 *= texture(_EmissionMap0, UV);
	e1 *= texture(_EmissionMap1, UV);
	e2 *= texture(_EmissionMap2, UV);
	e3 *= texture(_EmissionMap3, UV);
#elif defined(_PACKED_EMISSIONTEX)
	vec4 packedEmission = texture(_PackedEmissionMap, UV);

	e0 *= packedEmission.x;
	e1 *= packedEmission.y;
	e2 *= packedEmission.z;
	e3 *= packedEmission.w;
#endif

	mediump vec4 e = e0 * map.x + e1 * map.y + e2 * map.z + e3 * map.w;
	EMISSION = e.rgb;

#ifdef _PACKED_NORMALMAP
	vec4 n01 = texture(_PackedNormalMap01, UV);
	vec4 n23 = texture(_PackedNormalMap23, UV);

	vec3 n0;
	vec3 n1;
	vec3 n2;
	vec3 n3;

	n0.xy = (n01.xy * 2.0 - 1.0) * _NormalScale0;
	n1.xy = (n01.zw * 2.0 - 1.0) * _NormalScale1;
	n2.xy = (n23.xy * 2.0 - 1.0) * _NormalScale2;
	n3.xy = (n23.zw * 2.0 - 1.0) * _NormalScale3;

	n0.z = sqrt(1.0 - clamp(dot(n0.xy, n0.xy), 0.0, 1.0));
	n1.z = sqrt(1.0 - clamp(dot(n1.xy, n1.xy), 0.0, 1.0));
	n2.z = sqrt(1.0 - clamp(dot(n2.xy, n2.xy), 0.0, 1.0));
	n3.z = sqrt(1.0 - clamp(dot(n3.xy, n3.xy), 0.0, 1.0));

	vec3 n = n0 * map.x + n1 * map.y + n2 * map.z + n3 * map.w;

	NORMAL = normalize(n);
#endif

#ifdef _METALLICMAP
	vec4 m01 = texture(_MetallicGloss01, UV);
	vec4 m23 = texture(_MetallicGloss23, UV);

	vec2 m0 = m01.xy;
	vec2 m1 = m01.zw;
	vec2 m2 = m23.xy;
	vec2 m3 = m23.zw;
#else
	vec2 m0 = vec2(_Metallic0, _Glossiness0);
	vec2 m1 = vec2(_Metallic1, _Glossiness1);
	vec2 m2 = vec2(_Metallic2, _Glossiness2);
	vec2 m3 = vec2(_Metallic3, _Glossiness3);
#endif

	vec2 m = m0 * map.x + m1 * map.y + m2 * map.z + m3 * map.w;

	METALLIC = m.x;
	ROUGHNESS = 1.0 - m.y;
}