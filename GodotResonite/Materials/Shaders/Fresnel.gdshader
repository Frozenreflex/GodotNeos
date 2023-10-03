shader_type spatial;
render_mode unshaded;

// # define SYMBOL

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform float Exp : hint_range(0.0, 1.0) = 1.0;
uniform sampler2D FarTex : hint_default_white;
uniform sampler2D NearTex : hint_default_white;
uniform vec4 FarColor = vec4(0.0, 0.0, 0.0, 1.0);
uniform vec4 NearColor = vec4(1.0, 1.0, 1.0, 1.0);
uniform sampler2D NormalMap : hint_normal;
uniform float NormalScale : hint_range(0.0, 1.0) = 1.0;
uniform float AlphaCutoff : hint_range(0.0, 1.0) = 0.5;
uniform sampler2D MaskTex : hint_default_white;

void fragment() {

}
