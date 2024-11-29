// https://github.com/curly-brace/fur_shader/blob/master/simple_fur.tres
// https://github.com/Arnklit/ShellFurGodot/blob/main/addons/shell_fur/shaders/shell_fur.gdshader
// https://github.com/Arnklit/ShellFurGodot/blob/main/addons/shell_fur/shaders/shell_fur_mobile.gdshader

shader_type spatial;

uniform float _FurLength;
uniform float _EdgeFade;
uniform vec4 _ForceGlobal;
uniform vec4 _ForceLocal;
uniform float _HairHardness;
uniform float _HairThinness;
uniform float _SkinAlpha;
uniform float _HairShading;
uniform float _HairColoring;
uniform vec4 _Color;
uniform float _Shininess;
uniform float _Gloss;

uniform float _ShininessFur;
uniform float _GlossFur;

uniform vec4 _ReflColor;
uniform float _Reflection;
uniform float _ReflMinLevel;

uniform vec4 _RimColor;
uniform float _RimPower;

uniform vec4 _BonusAmbient;

uniform sampler2D _MainTex;
uniform sampler2D _BumpMap;
uniform sampler2D _NoiseTex;
uniform sampler3D _Cube;

void vertex() {
	
}

void fragment() {

}
