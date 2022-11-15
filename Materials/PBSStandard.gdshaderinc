#ifdef PBSMETALLIC
uniform sampler2D MetallicGlossMap;
uniform float Metallic;
#else
uniform sampler2D SpecGlossMap;
uniform vec4 SpecColor;
#endif
uniform float Glossiness;

uniform sampler2D MainTex : hint_default_white;
uniform vec4 MainTex_ST;
uniform vec4 Color : source_color;

uniform vec4 EmissionColor : source_color;
uniform sampler2D EmissionMap : hint_default_white;

uniform sampler2D BumpMap : hint_normal;
uniform float BumpScale;
uniform sampler2D OcclusionMap;

uniform sampler2D ParallaxMap;
uniform float Parallax;

#if defined(_DETAIL_MULX2)
uniform sampler2D DetailAlbedoMap : source_color;
uniform vec4 DetailAlbedoMap_ST;
uniform sampler2D DetailNormalMap : hint_normal;
uniform float DetailNormalMapScale;
#endif

uniform float OffsetFactor;
uniform float OffsetUnits;

#if defined(_ALPHATEST_ON)
uniform float Cutoff;
#endif

vec2 TransformPosition(vec2 tex, vec4 offset)
{
	return tex * offset.xy + offset.zw;
}
vec3 BlendNormals(vec3 n1, vec3 n2)
{
    return normalize(vec3(n1.xy + n2.xy, n1.z*n2.z));
}