shader_type spatial;
render_mode specular_disabled;

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"

uniform vec4 _Color : source_color = vec4(1);
uniform sampler2D _MainTex : hint_default_white;
uniform sampler2D _SecondaryAlbedo : hint_default_white;

uniform sampler2D _NormalMap : hint_normal;
uniform float _NormalScale : hint_range(0.0, 1.0) = 1.0;

uniform vec4 _EmissionColor : source_color = vec4(0);
uniform sampler2D _EmissionMap : hint_default_black;

uniform vec4 _SecondaryEmissionColor : source_color = vec4(0);
uniform sampler2D _SecondaryEmissionMap : hint_default_black;

uniform sampler2D _OcclusionMap : hint_default_white;

uniform float _Glossiness : hint_range(0.0, 1.0) = 0.5;
uniform float _Metallic : hint_range(0.0, 1.0) = 0.0;
uniform sampler2D _MetallicMap : hint_default_black;

uniform float _AlphaClip : hint_range(0.0, 1.0) = 0.5;

uniform float _OffsetFactor = 0.0;
uniform float _OffsetUnits = 0.0;

uniform float _AlbedoUV = 0;
uniform float _SecondaryAlbedoUV = 0;
uniform float _EmissionUV = 0;
uniform float _SecondaryEmissionUV = 0;
uniform float _NormalUV = 0;
uniform float _OcclusionUV = 0;
uniform float _MetallicUV = 0;

void fragment() {
	
}