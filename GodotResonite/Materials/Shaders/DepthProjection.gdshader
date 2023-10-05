shader_type spatial;

uniform sampler2D _MainTex : hint_default_white;
uniform vec4 _MainTex_ST = vec4(1, 1, 0, 0);
uniform sampler2D _DepthTex : hint_default_black;
uniform vec4 _DepthTex_ST = vec4(1, 1, 0, 0);

uniform float _DepthFrom = 0;
uniform float _DepthTo = 1;
uniform vec4 _Angle = vec4(90, 60, 0, 0);

uniform float _NearClip = 0;
uniform float _FarClip = 1;

uniform float _DiscardThreshold = 0.01;
uniform float _DiscardOffset = 0.01;

uniform sampler2D DEPTH_TEXTURE : hint_depth_texture;

#include "res://Materials/LinearDepth.gdshaderinc"

float sampleDepth(vec2 uv) {
#if defined(DEPTH_GRAYSCALE)
	return 1 - tex2Dlod(_DepthTex, vec4(TRANSFORM_TEX(UV, _DepthTex_ST), 0, 0)).x;
#elif defined(DEPTH_HUE)
	float3 c = tex2Dlod(_DepthTex, vec4(TRANSFORM_TEX(UV, _DepthTex_ST), 0, 0)).xyz;

	// convert from rgb to normalized hue, assumed full saturation
	float cmax = max(max(c.r, c.g), c.b);
	float cmin = min(min(c.r, c.g), c.b);
	float delta = cmax - cmin;

	if (delta == 0)
		return 1;
	if (cmax == c.r)
		return (((c.g - c.b) / delta) % 6) / 6.0;
	if (cmax == c.g)
		return ((c.b - c.r) / delta + 2) / 6.0;
	return ((c.r - c.g) / delta + 4) / 6.0;
#endif
	return 0.0;
}
	
void vertex() {
	float depth = GetLinearDepth(DEPTH_TEXTURE, UV);

	vec4 surroundDepth = vec4(
		GetLinearDepth(DEPTH_TEXTURE, UV + vec2(_DiscardOffset, 0)),
		GetLinearDepth(DEPTH_TEXTURE, UV + vec2(0, _DiscardOffset)),
		GetLinearDepth(DEPTH_TEXTURE, UV - vec2(_DiscardOffset, 0)),
		GetLinearDepth(DEPTH_TEXTURE, UV - vec2(0, _DiscardOffset))
	);

	float diff = abs(depth - surroundDepth.x);
	diff = max(diff, abs(depth - surroundDepth.y));
	diff = max(diff, abs(depth - surroundDepth.z));
	diff = max(diff, abs(depth - surroundDepth.w));

	depth = depth + surroundDepth.x + surroundDepth.y + surroundDepth.z + surroundDepth.w;
	depth /= 5;

	o.normDepth = depth;

	depth = log(depth + 1) / log(_DepthTo + 1) * depth;
	depth = (_DepthTo - _DepthFrom) * depth;
	depth += _DepthFrom;

	vec2 angle = (v.uv - 0.5) * tan((_Angle.xy / 180) * PI);
	vec3 normal = vec3(angle, 1);
	vec3 offset = normal * depth;

	VERTEX = offset;
}

void fragment() {
	// sample the texture
	vec4 col = texture(_MainTex, TRANSFORM_TEX(i.uv, _MainTex_ST));

	if (i.diff > _DiscardThreshold || i.normDepth < _NearClip || i.normDepth > _FarClip)
	discard;

	return col;
}
