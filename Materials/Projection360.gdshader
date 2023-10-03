shader_type spatial;
render_mode unshaded, cull_back, world_vertex_coords;

uniform sampler2D MainTex;
uniform vec4 MainTex_ST;
uniform vec4 RightEye_ST;
uniform samplerCube MainCube;
uniform samplerCube SecondCube;

uniform sampler2D SecondTex;
uniform vec4 SecondTex_ST;
uniform float TextureLerp;
uniform float CubeLOD;

uniform float ProjectionLerp;
uniform vec4 Tint;

uniform vec4 FOV;
uniform vec4 SecondTexOffset;

uniform vec4 OutsideColor;
uniform float Exposure;
uniform float Gamma;

uniform sampler2D TintTex;
uniform vec4 TintTex_ST;
uniform vec4 Tint0;
uniform vec4 Tint1;

uniform sampler2D OffsetTex;
uniform vec4 OffsetTex_ST;
uniform sampler2D OffsetMask;
uniform vec4 OffsetMagnitude;

uniform float MaxIntensity;

uniform vec4 PerspectiveFOV;

//keywords
uniform bool _NORMAL;
uniform bool _VIEW;
uniform bool _PERSPECTIVE;
uniform bool RECTCLIP;
uniform bool _WORLD_VIEW;
uniform bool _OFFSET;
uniform bool CUBEMAP;
uniform bool CUBEMAP_LOD;
uniform bool SECOND_TEXTURE;
uniform bool _CLAMP_INTENSITY;
uniform bool OUTSIDE_CLIP;
uniform bool OUTSIDE_COLOR;
uniform bool _RIGHT_EYE_ST;
uniform bool TINT_TEX_DIRECT;
uniform bool TINT_TEX_LERP;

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
	if (_NORMAL)
	{
		NORMAL *= vec3(-1.0);
	}
}
void fragment() 
{
	if (RECTCLIP)
	{
		//???
	}
	vec3 viewDir;
	if (_VIEW)
	{
		viewDir = normalize(WORLDPOS.xyz - CAMERA_POSITION_WORLD);
	}
	else if (_WORLD_VIEW)
	{
		//viewDir = normalize();
	}
	else
	{
		viewDir = NORMAL;
	}
	if (_PERSPECTIVE)
	{
		vec2 planePos = (UV - 0.5) * 2.0;
		planePos.y *= -1.0;
		vec2 planeDir = tan(PerspectiveFOV.xy * 0.5) * planePos;
		vec3 viewDir = normalize(vec3(planeDir, 1));
		rotate_dir(viewDir, PerspectiveFOV.zw);
	}
	if (_OFFSET)
	{
		vec2 offset_uv = dir_to_uv(viewDir);
		
		vec2 offset = texture(OffsetTex, vec2(offset_uv * OffsetTex_ST.xy + OffsetTex_ST.zw)).rg;
		vec2 offsetMask = texture(OffsetMask, offset_uv).rg;
		vec2 offsetMagnitude = offsetMask * OffsetMagnitude.xy;

		offset = offset * 2.0 - 1.0;
		offset *= offsetMagnitude;

		rotate_dir(viewDir, offset);
	}
	vec4 c;
	if (CUBEMAP || CUBEMAP_LOD)
	{
		viewDir *= -1.0;
		if (CUBEMAP)
		{
			c = texture(MainCube, viewDir);
		}
		else
		{
			c = textureLod(MainCube, viewDir, CubeLOD);
		}
		if (SECOND_TEXTURE)
		{
			vec4 sc;
			if (CUBEMAP)
			{
				sc = texture(SecondCube, viewDir);
			}
			else
			{
				sc = textureLod(SecondCube, viewDir, CubeLOD);
			}
            c = mix(c, sc, TextureLerp);
		}
	}
	else
	{
		vec2 uv = dir_to_uv(viewDir);
		if (OUTSIDE_CLIP)
		{
			if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) discard;
		}
		else if (OUTSIDE_COLOR)
		{
			if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0)
			{
				c = OutsideColor;
				//return?
			}
		}
		else
		{
			uv = clamp(uv, 0.0, 1.0);
		}
		vec4 _ST;
		if (_RIGHT_EYE_ST)
		{
			if (VIEW_INDEX == 0) _ST = MainTex_ST;
			else _ST = RightEye_ST;
		}
		else _ST = MainTex_ST;
		
		uv = uv * _ST.xy + _ST.zw;
		
		c = texture(MainTex, uv);
		if (SECOND_TEXTURE) 
		{
			vec4 sc = texture(SecondTex, uv + SecondTexOffset.xy);
			c = mix(c, sc, TextureLerp);
		}
		if (TINT_TEX_DIRECT)
		{
			c *= texture(TintTex, uv);
		}
		else if (TINT_TEX_LERP)
		{
			vec4 t = texture(TintTex, uv * TintTex_ST.xy + TintTex_ST.wz);
			float l = (t.x + t.y + t.z) * 0.333333;
			c *= mix(Tint0, Tint1, l);
		}
	}
	//float fade = clamp(clamp(VERTEX - 0.05, 0, 0.1) * 10), 0, 1);
	vec4 tint = Tint;
	//tint.a *= fade;
	
	c = vec4(pow(c.xyz, vec3(Gamma)) * Exposure, c.a) * tint;
	if (_CLAMP_INTENSITY)
	{
		float m = max(c.x, max(c.y, c.z));
		if (m > MaxIntensity) c.xyz *= MaxIntensity / m;
	}
	ALBEDO = c.rgb;
}
