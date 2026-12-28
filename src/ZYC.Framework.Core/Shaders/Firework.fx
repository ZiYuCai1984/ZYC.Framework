float Progress : register(c0);
float Seed : register(c1);

static const float Tau = 6.2831853;

float3 Palette(float hue)
{
    float3 rgb = abs(frac(hue + float3(0.0, 0.66667, 0.33333)) * 6.0 - 3.0);
    return 0.18 + 0.82 * saturate(rgb - 1.0);
}

// Each angular sector contains one spark. Only its own trajectory needs evaluating.
float4 Sparks(float radius, float angle, float count, float reach, float size, float hue)
{
    float sector = frac(angle) * count;
    float id = floor(sector) + count;
    float3 jitter = frac(id * (id + 3.37) * float3(0.1031, 0.1137, 0.1379)
                         + Seed * float3(17.17, 57.13, 31.71));
    float offset = frac(sector) - 0.5 + 0.46 * (jitter.x - 0.5);
    float side = offset * radius * (Tau / count);

    float drag = exp2(-5.5 * Progress);
    float travel = reach * (0.58 + 0.42 * jitter.y);
    float front = travel * (1.0 - drag);
    float along = radius - front;
    float tailLength = 1.0 + min(0.7 * front, 0.42 * travel * drag);
    float tail = saturate(1.0 + along / tailLength);
    float width = size * (0.7 + 0.6 * jitter.z) * (1.0 - 0.55 * Progress);

    float d = length(float2(side, max(along, 0.0)));
    float body = saturate(width * tail + 0.5 - d) * tail;
    float head = (side * side + along * along) / (width * width);
    float halo = 0.36 * exp2(-0.22 * head);
    float3 color = lerp(Palette(hue + 0.28 * (jitter.x - 0.5)), 1.0, 0.85 * exp2(-1.8 * head));
    float fade = 1.0 - smoothstep(0.28 + 0.36 * jitter.z, 0.72 + 0.28 * jitter.z, Progress);
    return float4(color, 1.0) * (body + halo) * fade;
}

float4 main(float2 uv : TEXCOORD) : COLOR
{
    float2 p = (uv - 0.5) * 320.0;
    float r = length(p);
    float pulse = saturate(1.0 - 2.6 * Progress);
    float ring = saturate(1.25 - abs(r - 54.0 * (1.0 - pulse * pulse))) * pulse;
    float flash = exp2(-0.009 * r * r - 32.0 * Progress);
    float4 light = float4(Palette(Seed), 1.0) * ring + flash;

    // Gravity shifts the origin of all three shells together.
    p.y -= 38.0 * Progress * Progress;
    float radius = length(p);
    float angle = atan2(p.y, p.x + 0.0001) / Tau + Seed;
    light += Sparks(radius, angle,        17.0, 116.0, 2.7, Seed);
    light += Sparks(radius, angle + 0.37, 11.0,  69.0, 2.3, Seed + 0.14);
    light += Sparks(radius, angle + 0.71, 23.0, 105.0, 1.2, Seed - 0.16);

    // WPF composites premultiplied colors.
    return saturate(light);
}
