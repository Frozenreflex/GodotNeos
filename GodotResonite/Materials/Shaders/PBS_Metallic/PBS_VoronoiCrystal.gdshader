shader_type spatial;

#define PBSMETALLIC

#include "res://Materials/NeosCommon.gdshaderinc"
#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/PBSStandard.gdshaderinc"

// Define shader parameters
uniform vec4 Scale = vec4(1, 1, 0, 0);
uniform vec4 ColorTint = vec4(1);
uniform sampler2D ColorGradient : hint_default_white;
uniform sampler2D EmissionGradient : hint_default_white;
uniform sampler2D GlossGradient : hint_default_white;
uniform sampler2D NormalMap : hint_normal;
uniform float AnimationOffset = 0.0f;
uniform float NormalStrength = 1.0f;
uniform float EdgeThickness : hint_range(0, 1) = 0.1;
uniform vec4 EdgeColor = vec4(0, 0, 0, 1);
uniform vec4 EdgeEmission = vec4(0);
uniform float EdgeGloss : hint_range(0, 1) = 0.8;
uniform float EdgeMetallic : hint_range(0, 1) = 0.1;
uniform float EdgeNormalStrength : hint_range(0, 10) = 0.5;

void fragment() {
    // Calculate the texture coordinates
    vec2 uv = SCREEN_UV * Scale.xy;

    vec2 i_uv = floor(uv);
    vec2 f_uv = fract(uv);

    // Initialize variables for Voronoi calculation
    float minDist = 2.0;
    float secondMinDist = 2.0;
    vec2 minPoint = vec2(0.0);

    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 tile = i_uv + neighbor;

            tile = mod(tile, Scale.xy);

            if (tile.x < 0.0)
                tile.x += Scale.x;
            if (tile.y < 0.0)
                tile.y += Scale.y;

            vec2 p = random2(tile);
            vec2 origPoint = p;

            p = 0.5 + 0.5 * sin(AnimationOffset + 6.2831 * p);

            vec2 diff = neighbor + p - f_uv;
            float dist = length(diff);

            if (dist < minDist) {
                secondMinDist = minDist;
                minDist = dist;
                minPoint = origPoint;
            } else if (dist < secondMinDist) {
                secondMinDist = dist;
            }
        }
    }

    vec2 cellOffset = 0.5 + 0.5 * sin(AnimationOffset + 6.2831 * minPoint);

    float borderDist = secondMinDist - minDist;

    float aaf = fwidth(borderDist);
    float borderLerp = smoothstep(EdgeThickness - aaf, EdgeThickness, borderDist);

    vec2 edgeDir = normalize(vec2(dFdx(borderDist), dFdy(borderDist))) * EdgeNormalStrength;

    vec3 edgeNormal = normalize(vec3(edgeDir, 1.0));
    vec3 cellNormal = texture(NormalMap, SCREEN_UV + minPoint).xyz * NormalStrength;

    vec3 edgeColor = EdgeColor.xyz;
    vec3 cellColor = texture(ColorGradient, cellOffset).xyz * ColorTint.xyz;

    vec3 cellEmission = texture(EmissionGradient, cellOffset).xyz * EmissionColor.xyz;

    ALBEDO = mix(edgeColor, cellColor, borderLerp);
    NORMAL = normalize(mix(edgeNormal, cellNormal, borderLerp));
    METALLIC = mix(EdgeMetallic, Metallic, borderLerp);
    ROUGHNESS = 1.0 - mix(EdgeGloss, Glossiness * texture(GlossGradient, minPoint).x, borderLerp);
    EMISSION = mix(EdgeEmission.xyz, cellEmission, borderLerp);
}
