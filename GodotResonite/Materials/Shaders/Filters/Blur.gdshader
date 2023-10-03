shader_type spatial;
render_mode unshaded;

// #define REFRACT_NORMALMAP
// #define SPREAD_TEX

#include "res://Materials/RenderMode.gdshaderinc"
#include "res://Materials/NeosCommon.gdshaderinc"

uniform int Iterations : hint_range(1, 32, 1) = 4;
uniform vec4 Spread = vec4(0.1, 0.1, 0.0, 0.0);
uniform float RefractionStrength = 0.01;
uniform sampler2D NormalMap : hint_normal;
uniform sampler2D SpreadTexture : hint_default_white;
uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_linear_mipmap;
uniform vec4 NormalMap_ST = vec4(1.0, 1.0, 0.0, 0.0); 
uniform vec4 SpreadTexture_ST = vec4(1.0, 1.0, 0.0, 0.0); 

void fragment() {
    float angleStep = TAU / float(Iterations);
    vec2 grabUv = SCREEN_UV;

#ifdef REFRACT_NORMALMAP
    NORMAL = normalize(NORMAL);

    mat3 tangentTransform = mat3(TANGENT, BINORMAL, NORMAL);
    vec3 bumpNormal = texture(NormalMap, TRANSFORM_TEX(SCREEN_UV, NormalMap_ST)).xyz;

    // Compute pertrubed normal, replacing the old one
    NORMAL = normalize(bumpNormal * tangentTransform);
#endif

#if defined(REFRACT) || defined(REFRACT_NORMALMAP)
    NORMAL = (VIEW_MATRIX * vec4(NORMAL, 0.0)).xyz;
    grabUv -= (NORMAL.xy / SCREEN_UV) * RefractionStrength;
#endif

#ifdef SPREAD_TEX
    vec2 spread = Spread.xy * texture(SpreadTexture, TRANSFORM_TEX(SCREEN_UV, SpreadTexture_ST)).rg;
#else
    vec2 spread = Spread.xy;
#endif

    vec3 c = vec3(0);
    for (int n = 0; n < Iterations; n++)
    {
        float angle = angleStep * float(n);
        c += texture(SCREEN_TEXTURE, grabUv + vec2(-cos(angle), sin(angle)) * spread).xyz;
    }
    
    ALBEDO = (c / float(Iterations));
}