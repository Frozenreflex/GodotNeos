shader_type spatial;

const float ANGLE_OFFSET = 0.0;

void vertex() {
	float angle_dif = ANGLE_OFFSET;

	mat2 rot = mat2(
		vec2(cos(angle_dif), -sin(angle_dif)),
		vec2(sin(angle_dif), cos(angle_dif))
	);

	UV = rot * UV;	// apply the offset
}

void fragment() {
	// compute the angle from the center
	float angle = atan(-i.uv.y, i.uv.x) + PI;
	float radius = length(i.uv);

	float angularBorderSize = BORDER_SIZE / radius;

	float angle_end = ANGLE_LENGTH - angle;
	float overflow = positive(((ANGLE_LENGTH + angularBorderSize) - PI * 2));

	float angle_dist = positive(min(angle + overflow, angle_end + overflow));

	float radius_from_dist = radius - RADIUS_START;
	float radius_to_dist = RADIUS_END - radius;

	float radius_dist = positive(min(radius_from_dist, radius_to_dist));

	float dist = min(radius_dist, angle_dist);

	if (dist <= 0)
		return 0;
	elif (radius_dist < BORDER_SIZE || angle_dist < angularBorderSize)
		ALBEDO = BORDER_COLOR
	else
		ALBEDO = FILL_COLOR;
	}
}
