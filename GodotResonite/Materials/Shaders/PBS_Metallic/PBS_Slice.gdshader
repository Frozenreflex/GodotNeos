shader_type spatial;
render_mode specular_disabled;

#define PBSMETALLIC

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/PBSStandard.gdshaderinc"

uniform vec4 _EdgeColor : source_color = vec4(1);

uniform vec4 _EmissionColor : source_color = vec4(0);
uniform vec4 _EdgeEmissionColor : source_color = vec4(1);
uniform sampler2D _EmissionMap : hint_default_black;

uniform float _AlphaClip : hint_range(0.0, 1.0) = 0.0;

uniform mediump float _EdgeTransitionStart = 0.0;
uniform mediump float _EdgeTransitionEnd = 0.1;

uniform sampler2D _DetailAlbedoMap : hint_default_white;
uniform sampler2D _DetailNormalMap : hint_normal;
uniform float _DetailNormalMapScale = 1.0;

uniform float _SlicerCount;
uniform mediump vec4 _Slicers[8];

varying vec3 vPos;

//#define OBJECT_SPACE
//#define WORLD_SPACE
#define _ALBEDOTEX
#define _DETAIL_ALBEDOTEX
#define _NORMALMAP
#define _DETAIL_NORMALMAP
#define _OCCLUSION
#define _METALLICMAP
#define _EMISSIONTEX
#define _ALPHACLIP

mediump float plane_distance(mediump vec3 p, mediump vec3 normal, mediump float offset)
{
	return dot(p, normal) + offset;
}

void vertex() {
#ifdef OBJECT_SPACE
	vPos = VERTEX;
#elif defined(WORLD_SPACE)
	vPos = (MODELVIEW_MATRIX * vec4(VERTEX, 1)).xyz;
#else
	vPos = vec3(0);
#endif
}

void fragment() {
	mediump float minDistance = 60000.0;

	for (int i = 0; i < 8; i++)
	{
		mediump vec4 slicer = _Slicers[i];

		if (slicer.x == 0.0 && slicer.y == 0.0 && slicer.z == 0.0) // slicer.xyz == vec3(0.0)?
			break;

		mediump float dist = plane_distance(vPos, slicer.xyz, slicer.w);

		minDistance = min(minDistance, dist);
	}

	if (minDistance < 0.0)
		discard;

	mediump float edgeLerp = 1.0 - clamp(((minDistance - _EdgeTransitionStart) / (_EdgeTransitionEnd - _EdgeTransitionStart)), 0, 1);

	#if defined(_ALBEDOTEX) || defined(_DETAIL_ALBEDOTEX)
	vec4 c = texture(MainTex, UV) * mix(Color, _EdgeColor, edgeLerp);
	#ifdef _DETAIL_ALBEDOTEX
	vec4 detail = texture(_DetailAlbedoMap, UV);
	c.rgb *= detail.xyz; // * unity_ColorSpaceDouble.rgb;
	#endif
	#else
	mediump vec4 c = mix(_Color, _EdgeColor, edgeLerp);
	#endif

	// #ifdef _ALPHACLIP
	// clip(c.a - _AlphaClip);
	// #endif

	ALBEDO = c.rgb;

	#if defined(_NORMALMAP) || defined(_DETAIL_NORMALMAP)
	NORMAL = texture(BumpMap, UV).xyz * BumpScale;

	#ifdef _DETAIL_NORMALMAP
	mediump vec3 detailNormal = texture(_DetailNormalMap, UV).xyz * _DetailNormalMapScale;
	NORMAL = BlendNormals(NORMAL, detailNormal);
	#endif
	#endif
	
	// if (IN.facing < 0.5)
	//	o.Normal.z *= -1;

	#ifdef _OCCLUSION
	AO = texture(OcclusionMap, UV).r;
	#endif

	#ifdef _METALLICMAP
	mediump vec4 m = texture(MetallicGlossMap, UV);

	METALLIC = m.r;
	ROUGHNESS = 1.0 - m.a;
	#else
	METALLIC = _Metallic;
	ROUGHNESS = 1.0 - _Glossiness;
	#endif

	vec4 emission = _EmissionColor;
	#ifdef _EMISSIONTEX
	emission *= texture(_EmissionMap, UV);
	#endif

	EMISSION = mix(emission.rgb, _EdgeEmissionColor.xyz, edgeLerp);

	ALPHA = c.a;
}
