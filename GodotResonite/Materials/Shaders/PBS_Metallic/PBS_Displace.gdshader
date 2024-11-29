shader_type spatial;
render_mode specular_disabled;

#define PBSMETALLIC
#define VERTEX_OFFSET
#define OBJECT_POS_OFFSET
#define VERTEX_POS_OFFSET

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/PBSStandard.gdshaderinc"

uniform sampler2D VertexOffsetMap : hint_default_black;
uniform vec4 VertexOffsetMap_ST;
uniform float VertexOffsetMagnitude = 0.1;
uniform float VertexOffsetBias = 0.0;

uniform sampler2D UVOffsetMap : hint_default_black;
uniform vec4 UVOffsetMap_ST;
uniform float UVOffsetMagnitude = 0.1;
uniform float UVOffsetBias = 0.0;

uniform sampler2D PositionOffsetMap : hint_default_black;
uniform vec4 PositionOffsetMap_ST;
uniform vec4 PositionOffsetMagnitude = vec4(1.0, 1.0, 0.0, 0.0);

void vertex() {
#ifdef VERTEX_OFFSET
	vec2 uv = UV;
#endif

vec2 position = vec2(0);
#ifdef OBJECT_POS_OFFSET
	position = vec2(VIEW_MATRIX[0][3], VIEW_MATRIX[2][3]); // _m03_m23
#endif

#ifdef VERTEX_POS_OFFSET
	position = (VIEW_MATRIX * vec4(VERTEX.xyz, 1.0)).xz;
#endif

#if defined(OBJECT_POS_OFFSET) || defined(VERTEX_POS_OFFSET)
	vec2 uvOffset = texture(PositionOffsetMap, TRANSFORM_TEX(position, PositionOffsetMap_ST)).xy;
	uvOffset *= PositionOffsetMagnitude.xy;
	uv += uvOffset;
#endif

#ifdef VERTEX_OFFSET
	float vertOffset = texture(VertexOffsetMap, TRANSFORM_TEX(uv, VertexOffsetMap_ST)).x;
	vertOffset = vertOffset * VertexOffsetMagnitude + VertexOffsetBias;
	VERTEX.xyz += NORMAL.xyz * vertOffset;
#endif
}

void fragment() {
	vec2 trans = TRANSFORM_TEX(UV, MainTex_ST);
	vec4 tex = Color;
	tex *= texture(MainTex, trans);
	#ifdef _DETAIL_MULX2
	vec2 trans2 = TRANSFORM_TEX(uv, DetailAlbedoMap_ST);
	tex *= texture(DetailAlbedoMap, trans2);
	#endif
	#ifdef _ALPHATEST_ON
	if (tex.a < Cutoff)
	{
		discard;
	}
	ALPHA = 1.0;
	#else
	
	// ALPHA = tex.a;
	#if defined(GODOTBLEND)
	#if GODOTBLEND != 0
	ALPHA = tex.a;
	#endif
	#endif
	
	#endif
	ALBEDO = tex.xyz;
	#if defined(_NORMALMAP) || defined(_DETAIL_MULX2)
	NORMAL_MAP = (texture(BumpMap, trans) * BumpScale).xyz;
	#ifdef _DETAIL_MULX2
	vec3 detailNormal = (texture(DetailNormalMap, TransformPosition(uv, DetailAlbedoMap_ST)) * DetailNormalMapScale).xyz;
	NORMAL_MAP = BlendNormals(NORMAL_MAP, detailNormal);
	#endif
	#endif
	EMISSION = EmissionColor.rgb;
	EMISSION *= texture(EmissionMap, trans).xyz;
	
	#ifdef _METALLICGLOSSMAP
	vec4 m = texture(MetallicGlossMap, trans);
	METALLIC = m.r;
	ROUGHNESS = 1.0 - m.a;
	#else
	METALLIC = Metallic;
	ROUGHNESS = 1.0 - Glossiness;
	#endif
}