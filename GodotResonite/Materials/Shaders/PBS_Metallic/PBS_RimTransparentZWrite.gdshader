shader_type spatial;
render_mode specular_disabled, blend_mix, depth_draw_always;

#define PBSMETALLIC

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/PBSStandard.gdshaderinc"

uniform vec4 RimColor : source_color = vec4(1,0,0,1);
uniform float RimPower : hint_range(0,10) = 3.0;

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
	
#ifdef _EMISSIONTEX
	EMISSION *= texture(EmissionMap, trans).xyz;
#endif
	mediump float rim = 1.0 - clamp(dot(normalize(VIEW), NORMAL), 0, 1);
	EMISSION = RimColor.rgb * pow(rim, RimPower) + EmissionColor.rgb;
	
	#ifdef _METALLICGLOSSMAP
	vec4 m = texture(MetallicGlossMap, trans);
	METALLIC = m.r;
	ROUGHNESS = 1.0 - m.a;
	#else
	METALLIC = Metallic;
	ROUGHNESS = 1.0 - Glossiness;
	#endif
}