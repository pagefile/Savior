shader_type spatial;


uniform sampler2D albedo_tex : source_color;
uniform sampler2D attributes_tex;
uniform sampler2D emission_tex;
uniform float animate_speed = 1.0;

void vertex() {
	// Called for every vertex the material is visible on.
}

void fragment()
{
	vec4 attributes_sample = texture(attributes_tex, UV);
	float animate_v = attributes_sample.b * animate_speed * TIME;
	vec2 anim_uv = vec2(UV.x, UV.y + animate_v);
	ALBEDO = texture(albedo_tex, anim_uv).rgb;
	EMISSION = texture(emission_tex, anim_uv).rgb;
	ROUGHNESS = 1.0 - attributes_sample.g;
	METALLIC = attributes_sample.r;
}

//void light() {
//	// Called for every pixel for every light affecting the material.
//	// Uncomment to replace the default light processing function with this one.
//}
