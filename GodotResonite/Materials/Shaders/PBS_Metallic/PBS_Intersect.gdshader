shader_type spatial;
render_mode specular_disabled;

#define PBSMETALLIC
#define VERTEX_OFFSET
#define OBJECT_POS_OFFSET
#define VERTEX_POS_OFFSET

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/PBSStandard.gdshaderinc"
#include "res://Materials/LinearDepth.gdshaderinc"

uniform vec4 IntersectColor = vec4(1.0);
uniform vec4 IntersectEmissionColor = vec4(1.0, 0.0, 0.0, 1.0);

uniform float BeginTransitionStart = 0.0;
uniform float BeginTransitionEnd = 0.0;
uniform float EndTransitionStart = 0.1;
uniform float EndTransitionEnd = 0.1;

uniform sampler2D DEPTH_TEXTURE : hint_depth_texture;

void fragment() {
	
	// float sceneZ = LinearEyeDepth(rawZ);
	// float partZ = IN.eyeDepth;
	// float diff = sceneZ - partZ;
	float diff = GetLinearDepth(DEPTH_TEXTURE, SCREEN_UV, VIEW_MATRIX); // UNITY_PROJ_COORD??

	float intersectLerp;

	if (diff < EndTransitionStart)
		intersectLerp = (diff - BeginTransitionStart) / (BeginTransitionEnd - BeginTransitionStart);
	else
		intersectLerp = (EndTransitionEnd - diff) / (EndTransitionEnd - EndTransitionStart);

	intersectLerp = clamp(intersectLerp, 0, 1);

	vec2 mainUv = UV;

	mediump vec4 c = mix(Color, IntersectColor, intersectLerp);
	
	vec2 trans = TRANSFORM_TEX(UV, MainTex_ST); // Use mainUv?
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