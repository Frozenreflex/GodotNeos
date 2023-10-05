shader_type spatial;
render_mode unshaded;

uniform vec4 _Rect = vec4(0.25, 0.25, 0.75, 0.75);
uniform vec4 _ClipRect = vec4(0, 0, 1, 1);
uniform vec4 _OuterColor : source_color = vec4(0, 0, 0, 1);
uniform vec4 _InnerColor : source_color = vec4(1);

void fragment() {
	ALBEDO = mix(_OuterColor, _InnerColor, (SCREEN_UV.x + SCREEN_UV.y) / 2.0).xyz; // UnityGet2DClipping?
}
