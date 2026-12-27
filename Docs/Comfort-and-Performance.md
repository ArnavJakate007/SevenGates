# Comfort and Performance

## Frame budget
- Target: 72 Hz, so about 13.9 ms per frame (1000 / 72), for CPU and GPU each.
- TODO: per-system budgets (draw calls, triangles, texture memory).

## Locomotion (v1)
- Teleport + snap turn. No smooth locomotion, no smooth turning.

## No-go rules
- Never drop below the target frame rate.
- Never move or rotate the camera without player input.
- No camera shake, no forced head bobbing.
- Avoid acceleration the player does not control.
- TODO: add more rules as playtesting finds them.
