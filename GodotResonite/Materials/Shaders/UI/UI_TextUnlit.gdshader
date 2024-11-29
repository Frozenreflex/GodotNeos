shader_type spatial;
render_mode unshaded;

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/LinearDepth.gdshaderinc"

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

uniform sampler2D DEPTH_TEXTURE : hint_depth_texture;
varying vec4 vPos;

#define MSDF
#define SDF
#define OUTLINE
#define RASTER
#define OVERLAY

void vertex() {
#ifdef OVERLAY
	vPos = POSITION;
#endif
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
	// TEST ME
	// https://www.reddit.com/r/Unity3D/comments/68itom/help_can_anyone_help_me_understand_how_this/dgzh15l/?utm_source=share&utm_medium=mweb3x&utm_name=mweb3xcss&utm_term=1&utm_content=share_button
	// "The tex2Dproj and UNITY_PROJ_COORD divide the uv (x and y) by the depth (z) of that coordinate."
    float sceneZ = GetLinearDepth(DEPTH_TEXTURE, SCREEN_UV, INV_VIEW_MATRIX);
    float partZ = vPos.z;

    if (partZ > sceneZ)
        c *= OverlayTint;
#endif
    ALBEDO = c.rgb;
    ALPHA = c.a;
}