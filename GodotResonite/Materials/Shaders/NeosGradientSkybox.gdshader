shader_type spatial;
render_mode unshaded;

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform vec4 BaseColor = vec4(1);
uniform int GradientCount = 0;

uniform vec4 DirsSpread[16]; // xyz - dir, w - spread;
uniform vec4 Color0[16];
uniform vec4 Color1[16];
uniform vec4 Params[16]; // x - blendmode, y - exp, z - from, w - to

varying vec3 v; // We really only care about pos

void vertex()
{
	v = POSITION.xyz;
}

void fragment() {
	vec3 col = BaseColor.rgb;
	vec3 ray = vec3(1);
	// float3 ray = normalize(mul((float3x3)unity_ObjectToWorld, IN.vertex));

#if !defined(SHADER_API_D3D11_9X)
	for (int i = 0; i < GradientCount; i++)
	{
		float r = 0.5 - dot(ray, DirsSpread[i].xyz) * 0.5;

		mediump float spread = DirsSpread[i].w;
		mediump float exp = Params[i].y;
		mediump float from = Params[i].z;
		mediump float to = Params[i].w;

		// rescale ratio to the target spread
		r /= spread;

		if (r > 1.0)
			continue;

		r = pow(r, Params[i].y);

		// rescale to subrange
		r -= from;
		r /= (to - from);
		r = clamp(r, 0, 1);

		mediump vec4 c = mix(Color0[i], Color1[i], r);

		if (Params[i].x == 0.0) // alpha
			col = col.rgb * (1.0 - c.a) + c.rgb * c.a;
		else
			col = col.rgb + c.rgb * c.a; // Additive
	}
#endif

	ALBEDO = col;
}
