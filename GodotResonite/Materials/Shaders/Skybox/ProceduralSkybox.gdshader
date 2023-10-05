shader_type spatial;
render_mode unshaded;

uniform int SunDisk : hint_range(0,2) = 2; // None, Simple, High Quality)
uniform float SunSize : hint_range(0, 1) = 0.04;
uniform vec4 SunDirection = vec4(0.577, 0.577, 0.577, 0);
uniform vec4 SunColor = vec4(1);
uniform float AtmosphereThickness : hint_range(0, 5) = 1.0;
uniform vec4 SkyTint = vec4(0.5, 0.5, 0.5, 1);
uniform vec4 GroundColor = vec4(0.369, 0.349, 0.341, 1);
uniform float Exposure : hint_range(0, 8) = 1.3;

void fragment() {
	// TODO Get Linear color space version of this shader!!
}