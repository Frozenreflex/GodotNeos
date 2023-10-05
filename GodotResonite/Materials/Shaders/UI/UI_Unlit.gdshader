shader_type spatial;
render_mode unshaded;

//#define ALPHACLIP
///#define TEXTURE_NORMALMAP
//#define TEXTURE_LERPCOLOR
//#define _MASK_TEXTURE_MUL
//#define _MASK_TEXTURE_CLIP

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform vec4 _Tint : source_color = vec4(1);
uniform vec4 _LerpColor : source_color = vec4(1);
uniform sampler2D _MainTex : hint_default_white;
uniform sampler2D _MaskTex : hint_default_white;
uniform vec4 _MaskTex_ST = vec4(1,1,0,0);
uniform float _Cutoff : hint_range(0,1) = 0.98;
varying vec4 vColor;

void vertex() {
	vColor = COLOR * _Tint;
}

void fragment() {
	mediump vec4 color = texture(_MainTex, UV);

#ifdef TEXTURE_NORMALMAP
	color = vec4(color.xyz * 0.5 + 0.5, 1);
#endif

#ifdef TEXTURE_LERPCOLOR
	mediump float l = (color.r + color.g + color.b) * 0.3333333333;
	mediump vec4 lerpColor = mix(vColor, _LerpColor, l);

	color = vec4(lerpColor.rgb, lerpColor.a * color.a);
#else
	color *= vColor;
#endif

#if defined(_MASK_TEXTURE_MUL) || defined(_MASK_TEXTURE_CLIP)
	vec4 mask = texture(_MaskTex, TRANSFORM_TEX(UV, _MaskTex_ST));

	float mul = (mask.r + mask.g + mask.b) * 0.3333333 * mask.a;

#ifdef _MASK_TEXTURE_MUL
	color.a *= mul;
#endif

#ifdef _MASK_TEXTURE_CLIP
	if (mul - _Cutoff <= 0.0)
		discard;
#endif

#endif // MASK TEXTURE

#if defined(ALPHACLIP) && !defined(_MASK_TEXTURE_CLIP)
	clip(color.a - _Cutoff);
#endif

	ALBEDO = color.xyz;
}