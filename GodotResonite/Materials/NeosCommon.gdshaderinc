const float ANGLE_LENGTH = (3.141592653589 * 2.0); //tau
const float DIV_ANGLE = 1.0 / ANGLE_LENGTH;

vec2 PolarUV(vec2 rawUv, float radiusPow)
{
	float radius = pow(length(rawUv), radiusPow);
	float angle = atan(rawUv.x, rawUv.y) + ANGLE_LENGTH * 0.5;
	return vec2(angle * DIV_ANGLE, radius);
}

vec2 TransformPolarMapping(vec2 polarUv, vec4 tex_ST, out vec2 uvddx, out vec2 uvddy)
{
	polarUv = polarUv * tex_ST.xy + tex_ST.zw;

	float x0 = polarUv.x;
	float x1 = mod(abs(polarUv.x) + 0.5, 1); //TODO: fmod

	vec2 coord0 = vec2(x0, polarUv.y);
	vec2 coord1 = vec2(x1, polarUv.y);

	vec2 uvddx0 = dFdx(coord0); //TODO: ddx and ddy
	vec2 uvddy0 = dFdy(coord0);
	vec2 uvddx1 = dFdx(coord1);
	vec2 uvddy1 = dFdy(coord1);

	uvddx = uvddx0;
	uvddy = uvddy0;

	float l0 = length(uvddx0) + length(uvddy0);
	float l1 = length(uvddx1) + length(uvddy1);
	if (l1 < l0)
	{
		uvddx = uvddx1;
		uvddy = uvddy1;
	}
	return polarUv;
}
vec4 SampleTex2Dpolar(sampler2D tex, vec2 polarUv, vec4 tex_ST)
{
	vec2 uvddx, uvddy;
	vec2 uv = TransformPolarMapping(polarUv, tex_ST, uvddx, uvddy);
	return textureGrad(tex, uv, uvddx, uvddy);
}
vec2 PolarMapping(vec2 rawUv, vec4 tex_ST, float radiusPow, out vec2 uvddx, out vec2 uvddy)
{
	rawUv = PolarUV(rawUv, radiusPow);
	return TransformPolarMapping(rawUv, tex_ST, uvddx, uvddy);
}

vec2 TRANSFORM_TEX(vec2 tex, vec4 offset)
{
	return tex * offset.xy + offset.zw;
}

vec3 rgb_to_hsv_no_clip(inout vec3 RGB) 
{
	vec3 HSV;

	float minChannel, maxChannel;
	if (RGB.x > RGB.y) {
		maxChannel = RGB.x;
		minChannel = RGB.y;
	}
	else {
		maxChannel = RGB.y;
		minChannel = RGB.x;
	}

	if (RGB.z > maxChannel) maxChannel = RGB.z;
	if (RGB.z < minChannel) minChannel = RGB.z;

	HSV.xy = vec2(0);
	HSV.z = maxChannel;
	float delta = maxChannel - minChannel;             //Delta RGB value
	if (delta != 0.0) {                    // If gray, leave H  S at zero
		HSV.y = delta / HSV.z;
		vec3 delRGB = (HSV.zzz - RGB + 3.0 * delta) / (6.0 * delta);
		if (RGB.x == HSV.z) HSV.x = delRGB.z - delRGB.y;
		else if (RGB.y == HSV.z) HSV.x = (1.0 / 3.0) + delRGB.x - delRGB.z;
		else if (RGB.z == HSV.z) HSV.x = (2.0 / 3.0) + delRGB.y - delRGB.x;
	}
	return (HSV);
}

vec3 hsv_to_rgb(inout vec3 HSV) 
{
	vec3 RGB = vec3(HSV.z);

	float var_h = HSV.x * 6.0;
	float var_i = floor(var_h);   // Or ... var_i = floor( var_h )
	float var_1 = HSV.z * (1.0 - HSV.y);
	float var_2 = HSV.z * (1.0 - HSV.y * (var_h - var_i));
	float var_3 = HSV.z * (1.0 - HSV.y * (1.0 - (var_h - var_i)));
	if (var_i == 0.0) { RGB = vec3(HSV.z, var_3, var_1); }
	else if (var_i == 1.0) { RGB = vec3(var_2, HSV.z, var_1); }
	else if (var_i == 2.0) { RGB = vec3(var_1, HSV.z, var_3); }
	else if (var_i == 3.0) { RGB = vec3(var_1, var_2, HSV.z); }
	else if (var_i == 4.0) { RGB = vec3(var_3, var_1, HSV.z); }
	else { RGB = vec3(HSV.z, var_1, var_2); }

	return (RGB);
}

vec4 texturePointSmooth(sampler2D smp, vec2 uv, vec2 tex_size, vec2 filter_width)
{
	float fade = clamp(max(1.0f / filter_width.x, 1.0f / filter_width.y) - 1.0f, 0.0f, 1.0f);
	filter_width = max(filter_width, vec2(1.0f));
	vec2 uv_pixels = uv * tex_size;
	vec2 uv_pixels_floor = round(uv_pixels) - vec2(0.5f);
	vec2 uv_dxy_pixels = uv_pixels - uv_pixels_floor;
	uv_dxy_pixels = clamp((uv_dxy_pixels - vec2(0.5f)) * filter_width + vec2(0.5f), 0.0f, 1.0f);
	uv = uv_pixels_floor / tex_size;
	return mix(textureLod(smp, uv + uv_dxy_pixels / tex_size, 0.0f), vec4(0.5f, 0.5f, 0.5f, 1.0f), fade);
}

vec4 TextureTriplanar(sampler2D smp, vec2 texSize, vec3 coord, vec3 ddxyz, vec3 tripCoeff)
{
	vec4 cx = texturePointSmooth(smp, coord.yz, texSize, 1.0f / ddxyz.yz / texSize);
	vec4 cy = texturePointSmooth(smp, coord.zx, texSize, 1.0f / ddxyz.zx / texSize);
	vec4 cz = texturePointSmooth(smp, coord.xy, texSize, 1.0f / ddxyz.xy / texSize);
	vec3 filter = clamp(1.0f / ddxyz * 0.5f - 0.5f, 0.0f, 1.0f); // smooth, manual filtering
	vec4 c = cx * tripCoeff.x;
	c += cy * tripCoeff.y;
	c += cz * tripCoeff.z;
	return c;
}

// Need custom logic to handle negative values
// https://godotforums.org/d/22438-mod-works-like-gdscript-fposmod
float fmod(float x, float y) {
	return sign(x) * (abs(x) - y * floor(abs(x) / y));
}

vec2 random2(vec2 p)
{
	return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3))))*43758.5453);
}

float median(float r, float g, float b)
{
    return max(min(r, g), min(max(r, g), b));
}