#!/usr/bin/env bash
set -eu
project=$(cd "$(dirname "$0")/.." && pwd)
studio=${1:-"$project/../bloodshot"}
rev=ac83b8d8954307bd9f9a422d1a8dc7c485c01ee5
test "$(git -C "$studio" rev-parse HEAD)" = "$rev" || { echo "Expected anomalyco/bloodshot at $rev" >&2; exit 1; }
studio=$(cd "$studio" && pwd)
toolchain="$studio/.toolchain/blood-0.0.30-c28f09053/bin"
export BLOOD_STD_STORE="$toolchain/std-store"
scratch=$(mktemp -d)
trap 'rm -rf "$scratch"' EXIT
cd "$scratch"
echo 'Package { name: "bloodshot", caps: [.Stdio] }' > package.blood
# Compile only the CPU Mesh3D builders, avoiding the film renderer and native video libraries.
src="$studio/src/geometry/mesh"
head -n 13 "$src/transform3d.blood" > vector.blood
{
    echo 'namespace bloodshot'
    sed -n '28,37p; /^pub fn Mesh3D.vertex(/,/^}/p; /^pub fn Mesh3D.triangle(/,/^}/p' "$src/mesh3d.blood"
} > mesh.blood
sed -n '1,8p;75,118p;295,$p' "$src/mesh3d_primitives.blood" > shapes.blood
cp "$project/Bloodshot/bake.blood" .
"$toolchain/blood" build bake.blood -o bake
./bake > shapes.txt
test "$(grep -c '^mesh ' shapes.txt)" -eq 8
cp shapes.txt "$project/Assets/Resources/Sculptures.txt"
