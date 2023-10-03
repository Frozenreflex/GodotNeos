float GetLinearDepth(sampler2D DEPTH_TEXTURE, vec2 uv, mat4 projMatrix) {
	float depth = texture(DEPTH_TEXTURE, uv).x;
	vec3 ndc = vec3(uv * 2.0 - 1.0, depth);
 	vec4 view = projMatrix * vec4(ndc, 1.0);
  	view.xyz /= view.w;
  	return -view.z;
}