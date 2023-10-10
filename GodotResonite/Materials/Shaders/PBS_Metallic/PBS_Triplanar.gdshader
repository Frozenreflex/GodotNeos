shader_type spatial;
render_mode specular_disabled;

#define PBSMETALLIC
#define OBJECTSPACE
#define TRIPLANAR_UV_OFFSET
#define TRIPLANAR_CORRECT_PROJECTED_U

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/PBSStandard.gdshaderinc"

uniform float TriBlendPower = 4.0;

#ifdef OBJECTSPACE
varying vec3 objPos;

void vertex() {
	objPos = VERTEX;
}
#endif

void fragment() {
// work around bug where IN.worldNormal is always (0,0,0)!
// IN.worldNormal = WorldNormalVector(IN, float3(0, 0, 1));

#ifdef OBJECTSPACE
	// TODO!!! For some reason in appdata_full the normal is wrong and doesn't get passed, so we need to transform it here
	// IN.worldNormal = mul((float3x3)unity_WorldToObject, IN.worldNormal);
#endif
	// calculate triplanar blend
	// https://github.com/godotengine/godot/issues/5880
	vec3 worldNormal = NORMAL * mat3(INV_VIEW_MATRIX);
	mediump vec3 triblend = clamp(pow(abs(worldNormal), vec3(TriBlendPower)), 0, 1);
	triblend /= max(dot(triblend, vec3(1)), 0.0001);

	// calculate triplanar uvs
	// applying texture scale and offset values ala TRANSFORM_TEX macro
#ifdef _WORLDSPACE
	float3 pos = POSITION;
#else
	mediump vec3 pos = objPos;
#endif

	vec2 uvX = pos.zy * MainTex_ST.xy + MainTex_ST.zy;
	vec2 uvY = pos.xz * MainTex_ST.xy + MainTex_ST.zy;
	vec2 uvZ = pos.xy * MainTex_ST.xy + MainTex_ST.zy;

	// offset UVs to prevent obvious mirroring
#ifdef TRIPLANAR_UV_OFFSET
	uvY += 0.33;
	uvZ += 0.67;
#endif

// minor optimization of sign(). prevents return value of 0
	mediump vec3 axisSign = 
		worldNormal.x < 0.0 && 
		worldNormal.y < 0.0 &&
		worldNormal.z < 0.0 ? vec3(-1) : vec3(1);

// flip UVs horizontally to correct for back side projection
#ifdef TRIPLANAR_CORRECT_PROJECTED_U
	uvX.x *= axisSign.x;
	uvY.x *= axisSign.y;
	uvZ.x *= -axisSign.z;
#endif

// albedo textures
#ifdef ALBEDOTEX
	vec4 colX = texture(MainTex, uvX);
	vec4 colY = texture(MainTex, uvY);
	vec4 colZ = textexture2D(MainTex, uvZ);
	vec4 col = (colX * triblend.x + colY * triblend.y + colZ * triblend.z) * Color;
#else
	vec4 col = Color;
#endif

#ifdef _METALLICGLOSSMAP
	vec4 metalX = texture(_MetallicMap, uvX);
	vec4 metalY = texture(_MetallicMap, uvY);
	vec4 metalZ = texture(_MetallicMap, uvZ);
	vec4 metal = (metalX * triblend.x + metalY * triblend.y + metalZ * triblend.z);

	o.Metallic = metal.r;
	o.Smoothness = metal.a;
#else
	METALLIC = Metallic;
	ROUGHNESS = 1.0 - Glossiness;
#endif

	mediump vec4 emit = EmissionColor;
#ifdef EMISSIONTEX
	mediump vec4 emitX = tex2D(EmissionMap, uvX);
	mediump vec4 emitY = tex2D(EmissionMap, uvY);
	mediump vec4 emitZ = tex2D(EmissionMap, uvZ);
	emit *= (emitX * triblend.x + emitY * triblend.y + emitZ * triblend.z);
#endif

#ifdef _OCCLUSION
	// occlusion textures
	mediump float occX = tex2D(OcclusionMap, uvX).g;
	mediump float occY = tex2D(OcclusionMap, uvY).g;
	mediump float occZ = tex2D(OcclusionMap, uvZ).g;
	//half occ = LerpOneTo(colX * triblend.x + colY * triblend.y + colZ * triblend.z, _OcclusionStrength);
	mediump float occ = occX * triblend.x + occY * triblend.y + occZ * triblend.z;
#else
	mediump float occ = 1.0;
#endif

#ifdef _NORMALMAP
	// tangent space normal maps
	mediump vec3 tnormalX = UnpackScaleNormal(tex2D(_NormalMap, uvX), _NormalScale);
	mediump vec3 tnormalY = UnpackScaleNormal(tex2D(_NormalMap, uvY), _NormalScale);
	mediump vec3 tnormalZ = UnpackScaleNormal(tex2D(_NormalMap, uvZ), _NormalScale);

	// flip normal maps' x axis to account for flipped UVs
#if defined(TRIPLANAR_CORRECT_PROJECTED_U)
	tnormalX.x *= axisSign.x;
	tnormalY.x *= axisSign.y;
	tnormalZ.x *= -axisSign.z;
#endif

	mediump vec3 absVertNormal = abs(IN.worldNormal);

	// swizzle world normals to match tangent space and apply reoriented normal mapping blend
	tnormalX = blend_rnm(mediump vec3(IN.worldNormal.zy, absVertNormal.x), tnormalX);
	tnormalY = blend_rnm(mediump vec3(IN.worldNormal.xz, absVertNormal.y), tnormalY);
	tnormalZ = blend_rnm(mediump vec3(IN.worldNormal.xy, absVertNormal.z), tnormalZ);

	// apply world space sign to tangent space Z
	tnormalX.z *= axisSign.x;
	tnormalY.z *= axisSign.y;
	tnormalZ.z *= axisSign.z;

	// sizzle tangent normals to match world normal and blend together
	mediump vec3 worldNormal = normalize(
		tnormalX.zyx * triblend.x +
		tnormalY.xzy * triblend.y +
		tnormalZ.xyz * triblend.z
	);

#ifdef _OBJECTSPACE
	worldNormal = mul((float3x3)unity_ObjectToWorld, worldNormal);
#endif

	mediump vec3 normal = WorldToTangentNormalVector(IN, worldNormal);
#else
	mediump vec3 normal = vec3(0, 0, 1);
#endif

	// set surface ouput properties
	ALBEDO = col.rgb;
	EMISSION = emit.rgb;

	// convert world space normals into tangent normals
	NORMAL = normal;
}