shader_type spatial;

#define _SPECGLOSSMAP

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/PBSStandard.gdshaderinc"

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
	ALPHA = tex.a;
	#endif
	ALBEDO = tex.xyz;
	#if defined(_NORMALMAP) || defined(_DETAIL_MULX2)
	NORMAL_MAP = (texture(BumpMap, trans) * BumpScale).xyz;
	#ifdef _DETAIL_MULX2
	vec3 detailNormal = (texture(DetailNormalMap, TRANSFORM_TEX(uv, DetailAlbedoMap_ST)) * DetailNormalMapScale).xyz;
	NORMAL_MAP = BlendNormals(NORMAL_MAP, detailNormal);
	#endif
	#endif
	EMISSION = EmissionColor.rgb;
	EMISSION *= texture(EmissionMap, trans).xyz;
	
	//todo: figure out how specular works
	
	#ifdef _SPECGLOSSMAP
	vec4 s = texture(SpecGlossMap, trans);
	SPECULAR = s.r;
	ROUGHNESS = 1.0 - s.a;
	#else
	ROUGHNESS = 1.0 - Glossiness;
	#endif
}