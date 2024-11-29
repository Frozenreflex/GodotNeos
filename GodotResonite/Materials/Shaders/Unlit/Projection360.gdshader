shader_type spatial;
render_mode unshaded;

#include "res://Materials/RenderMode.gdshaderinc"

uniform sampler2D MainTex : source_color;
uniform vec4 MainTex_ST;
uniform vec4 RightEye_ST;
uniform samplerCube MainCube;
uniform samplerCube SecondCube;

uniform sampler2D SecondTex : source_color;
uniform vec4 SecondTex_ST;
uniform float TextureLerp;
uniform float CubeLOD;

uniform float ProjectionLerp;
uniform vec4 Tint : source_color;

uniform vec4 FOV;
uniform vec4 SecondTexOffset;

uniform vec4 OutsideColor;
uniform float Exposure;
uniform float Gamma;

uniform sampler2D TintTex : source_color;
uniform vec4 TintTex_ST;
uniform vec4 Tint0 : source_color;
uniform vec4 Tint1 : source_color;

uniform sampler2D OffsetTex : source_color;
uniform vec4 OffsetTex_ST;
uniform sampler2D OffsetMask;
uniform vec4 OffsetMagnitude;

uniform float MaxIntensity;

uniform vec4 PerspectiveFOV;

const vec2 magic = vec2(TAU, PI);
const float PIDIV2 = PI * 0.5;

varying vec4 WORLDPOS;

vec2 dir_to_uv(vec3 viewDir)
{
	vec2 xy = FOV.xy;
	vec2 angle = vec2(
		atan(viewDir.x, viewDir.z),
		acos(dot(viewDir, vec3(0, 1, 0))) - PIDIV2
	);
	vec2 maxAngle = xy * 0.5;
	angle += maxAngle;
	angle += FOV.zw;
	angle = mod(angle, magic);
	angle += magic;
	angle = mod(angle, magic);
	angle /= xy;
	return angle;
}
void rotate_dir(inout vec3 viewDir, vec2 rotate)
{
	float _sin, _cos;
	mat3 rot;
	_sin = sin(rotate.y);
	_cos = cos(rotate.y);
	rot = mat3(
		vec3(1, 0, 0),
		vec3(0, _cos, -_sin),
		vec3(0, _sin, _cos)
	);
	viewDir *= rot;
	_sin = sin(rotate.x);
	_cos = cos(rotate.x);
	rot = mat3(
		vec3(_cos, 0, _sin),
		vec3(0, 1, 0),
		vec3(-_sin, 0, _cos)
	);
	viewDir *= rot;
}
void vertex()
{
	WORLDPOS = MODEL_MATRIX * vec4(VERTEX, 1.0);
	#ifdef _NORMAL
	NORMAL *= vec3(-1.0);
	#endif
}
void fragment() {
	vec3 viewDir;
	#ifdef _VIEW
	viewDir = normalize(WORLDPOS.xyz - CAMERA_POSITION_WORLD);
	#endif
	#ifdef _WORLD_VIEW
	//todo: _view and _world_view are different but i don't know how, thanks obfuscated unity functions
	viewDir = normalize(WORLDPOS.xyz - CAMERA_POSITION_WORLD);
	#endif
	#ifdef _NORMAL
	viewDir = normalize((vec4(NORMAL, 1) * VIEW_MATRIX).xyz);
	#endif
	
	#ifdef _PERSPECTIVE
		vec2 planePos = (UV - 0.5) * 2.0;
		planePos.y *= -1.0;
		vec2 planeDir = tan(PerspectiveFOV.xy * 0.5) * planePos;
		vec3 viewDir = normalize(vec3(planeDir, 1));
		rotate_dir(viewDir, PerspectiveFOV.zw);
	#endif
	
	#ifdef _OFFSET
		vec2 offset_uv = dir_to_uv(viewDir);
		
		vec2 offset = texture(OffsetTex, vec2(offset_uv * OffsetTex_ST.xy + OffsetTex_ST.zw)).rg;
		vec2 offsetMask = texture(OffsetMask, offset_uv).rg;
		vec2 offsetMagnitude = offsetMask * OffsetMagnitude.xy;

		offset = offset * 2.0 - 1.0;
		offset *= offsetMagnitude;

		rotate_dir(viewDir, offset);
	#endif
	
	#if defined(CUBEMAP) || defined(CUBEMAP_LOD)

	viewDir *= -1.0;

#ifdef CUBEMAP
	vec4 c = texture(MainCube, viewDir);
#else
	vec4 c = texture(MainCube, vec4(viewDir, CubeLOD));
#endif

#ifdef SECOND_TEXTURE

#ifdef CUBEMAP
	vec4 sc = texture(SecondCube, viewDir);
#else
	vec4 sc = texture(SecondCube, vec4(viewDir, CubeLOD));
#endif

	c = mix(c, sc, TextureLerp);
#endif

#else // CUBEMAP
	vec2 uv = dir_to_uv(viewDir);

#ifdef OUTSIDE_CLIP
	if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0)
		discard;
#elif defined(OUTSIDE_COLOR)
	//if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0)
	//	return OutsideColor;
	//todo: also figure out how to do this
#else
	uv = clamp(uv, 0, 1);
#endif

	vec4 _ST;
#ifdef _RIGHT_EYE_ST
	if (VIEW_INDEX == 0)
		_ST = MainTex_ST;
	else
		_ST = RightEye_ST;
#else
	_ST = MainTex_ST;
#endif
				
	uv = uv * _ST.xy + _ST.zw;

	vec4 c = texture(MainTex, uv);

#ifdef SECOND_TEXTURE
	vec4 sc = texture(SecondTex, uv + SecondTexOffset.xy);
	c = mix(c, sc, TextureLerp);
#endif

#if defined(TINT_TEX_DIRECT)
	c *= texture(TintTex, uv);
#elif defined(TINT_TEX_LERP)
	vec4 t = texture(TintTex, uv * TintTex_ST.xy + TintTex_ST.wz);
	float l = (t.x + t.y + t.z) * 0.333333;
	c *= mix(Tint0, Tint1, l);
#endif

#endif // CUBEMAP

	//float fade = saturate(clamp(i.dist - 0.05, 0, 0.1) * 10);
	//todo: figure out how to convert this properly, mostly dist
	vec4 tint = Tint;
	//tint.a *= fade;
	c = vec4(pow(c.xyz, vec3(Gamma))*Exposure, c.a) * tint;

#ifdef _CLAMP_INTENSITY
	float m = max(c.x, max(c.y, c.z));
	if (m > MaxIntensity)
		c.xyz *= MaxIntensity / m;
#endif
	ALBEDO = c.rgb;
}
