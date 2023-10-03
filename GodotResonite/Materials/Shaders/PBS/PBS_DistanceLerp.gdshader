shader_type spatial;
render_mode specular_disabled;

uniform vec4 _Color : source_color = vec4(1, 1, 1, 1);
uniform sampler2D _MainTex : hint_default_white;

uniform sampler2D _NormalMap : hint_normal;
uniform float _NormalScale : hint_range(0.0, 1.0) = 1.0;

uniform vec4 _EmissionColor : source_color = vec4(0, 0, 0, 0);
uniform sampler2D _EmissionMap : hint_default_black;

uniform sampler2D _OcclusionMap : hint_default_white;

uniform float _Glossiness : hint_range(0.0, 1.0) = 0.5;
uniform float _Metallic : hint_range(0.0, 1.0) = 0.0;
uniform sampler2D _MetallicMap : hint_default_black;

uniform vec4 _DistanceGridSize = vec4(0);
uniform vec4 _DistanceGridOffset = vec4(0);

uniform float _DisplaceDistanceFrom : hint_range(0.0, 1.0) = 1.0;
uniform float _DisplaceDistanceTo : hint_range(0.0, 1.0) = 0.0;

uniform float _DisplaceMagnitudeFrom : hint_range(0.0, 1.0) = 0.0;
uniform float _DisplaceMagnitudeTo : hint_range(0.0, 1.0) = 0.1;

uniform float _EmissionDistanceFrom : hint_range(0.0, 1.0) = 1.0;
uniform float _EmissionDistanceTo : hint_range(0.0, 1.0) = 0.0;

uniform vec4 _EmissionColorFrom : source_color = vec4(0, 0, 0, 0);
uniform vec4 _EmissionColorTo : source_color = vec4(1.5, 1.5, 1.5, 0);

uniform vec4 _DisplacementDirection = vec4(0);

uniform float _Cull : hint_range(0.0, 1.0) = 0.0;

uniform int _PointCount = 0;
uniform mediump vec3 _Points[16];
uniform mediump vec4 _TintColors[16];
varying mediump vec3 emission;

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"

//#define WORLD_SPACE
//#define OVERRIDE_DISPLACE_DIRECTION
//#define _ALBEDOTEX
//#define _NORMALMAP
//#define _OCCLUSION
//#define _METALLICMAP
//#define _EMISSIONTEX

void vertex()
{
#ifdef WORLD_SPACE
	vec3 referencePoint = unity_ObjectToWorld * VERTEX).xyz;
#else
	vec3 referencePoint = VERTEX;
#endif

	bvec3 mask = bvec3(_DistanceGridSize == vec4(0)).xyz;

	vec3 origReferencePoint = referencePoint;

	referencePoint += _DistanceGridOffset.xyz;
	referencePoint /= _DistanceGridSize.xyz;
	referencePoint = round(referencePoint).xyz;
	referencePoint *= _DistanceGridSize.xyz;
	referencePoint = all(mask) ? origReferencePoint : referencePoint;

	// determine the displacement distance
	mediump float displace = 0.0;

	float distanceInverseScale = 1.0 / (_DisplaceDistanceTo - _DisplaceDistanceFrom);
	float emissionInverseScale = 1.0 / (_EmissionDistanceTo - _EmissionDistanceFrom);

	for (int i = 0; i < _PointCount; i++)
	{
		float d = distance(referencePoint, _Points[i]);

		float displaceLerp = clamp(((d - _DisplaceDistanceFrom) * distanceInverseScale), 0, 1);
		float emissionLerp = clamp(((d - _EmissionDistanceFrom) * emissionInverseScale), 0, 1);

		displace += mix(_DisplaceMagnitudeFrom, _DisplaceMagnitudeTo, displaceLerp);
		emission += _TintColors[i].xyz * mix(_EmissionColorFrom, _EmissionColorTo, emissionLerp).xyz;
	}

#ifdef OVERRIDE_DISPLACE_DIRECTION
	VERTEX += _DisplacementDirection.xyz * displace;
#else
	VERTEX += NORMAL * displace;
#endif

	// o.facing = 0;
	UV = vec2(0);
}

void fragment() {
#ifdef _ALBEDOTEX
	vec4 c = texture(_MainTex, UV) * _Color;
#else
	vec4 c = _Color;
#endif
	ALBEDO = c.rgb;

#ifdef _NORMALMAP
	NORMAL = texture(_NormalMap, UV).xyz * _NormalScale;
#endif

	// if (IN.facing < 0.5)
	//	o.Normal.z *= -1;

#ifdef _OCCLUSION
	AO = texture(_OcclusionMap, UV).r;
#endif

#ifdef _METALLICMAP
	mediump vec4 m = texture(_MetallicMap, UV);

	METALLIC = m.r;
	ROUGHNESS = 1.0 - m.a;
#else
	METALLIC = _Metallic;
	ROUGHNESS = 1.0 - _Glossiness;
#endif

	vec4 e = _EmissionColor;

#ifdef _EMISSIONTEX
	e *= texture(_EmissionMap, UV);
#endif

	EMISSION = e.rgb + emission;
	ALPHA = c.a;
}