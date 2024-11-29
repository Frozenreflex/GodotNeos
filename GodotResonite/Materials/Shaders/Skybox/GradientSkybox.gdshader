shader_type spatial;
render_mode unshaded;

uniform mediump vec4 _BaseColor : source_color = vec4(1.0);
uniform int _Gradients = 0;
uniform mediump vec4 _DirsSpread[16]; // xyz - dir, w - spread;
uniform mediump vec4 _Color0[16] : source_color;
uniform mediump vec4 _Color1[16] : source_color;
uniform mediump vec4 _Params[16]; // x - blendmode, y - exp, z - from, w - to

void fragment() {
	mediump vec3 col = _BaseColor.xyz;
	vec3 ray = normalize(INV_VIEW_MATRIX * vec4(VERTEX, 1.0)).xyz;

	for (int i = 0; i < _Gradients; i++)
	{
		float r = 0.5 - dot(ray, _DirsSpread[i].xyz) * 0.5;

		mediump float spread = _DirsSpread[i].w;
		mediump float expo = _Params[i].y;
		mediump float from = _Params[i].z;
		mediump float to = _Params[i].w;

		// rescale ratio to the target spread
		r /= spread;

		if (r > 1.0)
			continue;

		r = pow(r, expo);

		// rescale to subrange
		r -= from;
		r /= (to - from);
		r = clamp(r, 0, 1);

		mediump vec4 c = mix(_Color0[i], _Color1[i], r);

		if (_Params[i].x == 0.0) // alpha
			col = col.rgb * (1.0- c.a) + c.rgb * c.a;
		else
			col = col.rgb + c.rgb * c.a; // Additive
	}
	
	ALBEDO = col;
}