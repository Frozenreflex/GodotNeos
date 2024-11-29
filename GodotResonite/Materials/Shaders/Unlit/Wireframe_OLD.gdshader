// Adapted from https://godotshaders.com/shader/wireframe-shader-godot-4-0/
// This shader fails when the vertex count mod3 != 1
// Imported GLB box has 24 verts, 24mod3 = 0 BUT
// Procedural box has 8 verts, 8mod3 = 2?!

shader_type spatial;
render_mode unshaded;

uniform vec4 _LineColor : source_color = vec4(1);
uniform vec4 _FillColor : source_color = vec4(0,0,0,1); // TODO Switch to (1,1,1,0)
uniform vec4 _LineFarColor : source_color = vec4(1);
uniform vec4 _FillFarColor : source_color = vec4(0, 0, 0, 1);
uniform sampler2D _MainTex : hint_default_white;
// uniform vec4 _MainTex_ST = vec4(1, 1, 0, 0);
uniform float _Thickness : hint_range(0.0, 40.0) = 5.0;
uniform float _Exp = 1.0;

varying vec3 barys;

//#define _FRESNEL
//#define _MAINTEX

void vertex() {
	int index = VERTEX_ID % 3;
	switch (index) {
		case 0:
			barys = vec3(1.0, 0.0, 0.0);
			break;
		case 1:
			barys = vec3(0.0, 1.0, 0.0);
			break;
		case 2:
			barys = vec3(0.0, 0.0, 1.0);
			break;
	}
}

void fragment() {
	
#ifdef _FRESNEL
	float fresnel = pow(1.0 - abs(dot(NORMAL, VIEW)), _Exp);
	vec4 lineColor = mix(_LineColor, _LineFarColor, fresnel);
	vec4 fillColor = mix(_FillColor, _FillFarColor, fresnel);
#else
	vec4 lineColor = _LineColor;
	vec4 fillColor = _FillColor;
#endif

#ifdef _MAINTEX
  fillColor *= texture(_MainTex, UV);
  lineColor *= texture(_MainTex, UV);
#endif

	vec3 deltas = fwidth(barys);
	vec3 barys_s = smoothstep(vec3(0), deltas * _Thickness, barys);
	float wires = min(barys_s.x, min(barys_s.y, barys_s.z));
	//ALBEDO = mix(lineColor.rgb, fillColor.rgb, wires);
	//ALBEDO = barys;
	//ALBEDO = deltas;
	//ALBEDO = barys_s;
	//ALBEDO = vec3(wires); //Makes a white and black mask
}