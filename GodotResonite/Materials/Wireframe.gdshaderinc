vec3 geom_objectspace(vec4 a, vec4 b, vec4 c)
{
	vec3 p0 = a.xyz;
	vec3 p1 = b.xyz;
	vec3 p2 = c.xyz;

	vec3 v0 = p2 - p1;
	vec3 v1 = p2 - p0;
	vec3 v2 = p1 - p0;

	float angle = acos(dot(v0, v1) / length(v0));
	float area = 0.5f * length(v0) * length(v1) * sin(angle);

	//values based on distance to the edges
	float dist0 = area / length(v0);
	float dist1 = area / length(v1);
	float dist2 = area / length(v2);

	return vec3(dist0, dist1, dist2);
}

float line_lerp(vec3 dist, float thickness)
{			
	//find the smallest distance
	float d = min( dist.x, min( dist.y, dist.z));

	float aaf = fwidth(d);
	d = 1.0 - smoothstep(thickness - aaf, thickness, d);

	return d;
}