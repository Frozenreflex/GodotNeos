shader_type spatial;
render_mode unshaded;

#include "res://Materials/RenderMode.gdshaderinc"

uniform sampler2D FontAtlas;

uniform vec4 TintColor;
uniform vec4 OutlineColor;
uniform vec4 BackgroundColor;

uniform vec2 Range;

uniform float FaceDilate;
uniform float FaceSoftness;
uniform float OutlineSize;

uniform vec4 Rect;
uniform vec4 OverlayTint;

float median(float r, float g, float b)
{
	return max(min(r, g), min(max(r, g), b));
}
void fragment() {
	vec4 c;
	vec4 atlasColor = texture(FontAtlas, UV);
#if defined(MSDF) || defined(SDF)
	vec2 msdfUnit = Range;
#ifdef MSDF
	float sigDist = median(atlasColor.r, atlasColor.g, atlasColor.b) - 0.5;
#elif defined(SDF)
	float sigDist = atlasColor.a - 0.5;
#endif

	sigDist += FaceDilate + NORMAL.x;

	float antiAliasing = dot(msdfUnit, 0.5 / fwidth(UV));
	antiAliasing = max(antiAliasing, 1);

	float glyphLerp = mix(sigDist * antiAliasing, sigDist, FaceSoftness);
	glyphLerp = clamp(glyphLerp + 0.5, 0, 1);

	if (max(glyphLerp, BackgroundColor.a) - 0.001 < 0.0)
	{
		discard;
	}
	vec4 fillColor = TintColor * COLOR;
#ifdef OUTLINE
	float outlineDist = sigDist - (OutlineSize + NORMAL.y);
	float outlineLerp = mix(outlineDist * antiAliasing, outlineDist, FaceSoftness);

	outlineLerp = clamp(outlineLerp + 0.5, 0, 1);

	fillColor = mix(OutlineColor * vec4(1,1,1,COLOR.a), fillColor, outlineLerp);
#endif
	c = mix(BackgroundColor * COLOR, fillColor, glyphLerp);
#endif

#ifdef RASTER
	c = atlasColor * COLOR;
	if (c.a - 0.001 < 0.0)
	{
		discard;
	}
#endif

#ifdef OVERLAY
/*
	float sceneZ = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(CameraDepthTexture, UNITY_PROJ_COORD(i.projPos)));
	float partZ = i.projPos.z;

	if (partZ > sceneZ)
		c *= OverlayTint;
*/
//TODO
#endif
	ALBEDO = c.rgb;
	ALPHA = c.a;
}
