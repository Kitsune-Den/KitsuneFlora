"""Reduced meshes for the flowers' LODGroups ~ run inside Blender.

    blender --background --factory-startup --python Workspace/build_flower_lods.py -- Workspace/FlowerMeshes

Runs the builders in build_flowers.py again with the same random seeds, so
every stem, leaf and flower stands in the same place, but draws each part with
fewer triangles. Writes <name>_LOD1.fbx and <name>_LOD2.fbx, plus
preview_lods.png (LOD0, LOD1, LOD2 from top to bottom). It never rewrites the
full meshes. OptimizeFlora.cs wires the result up.

Blender's Decimate modifier is no use here: it collapses small loose parts
first, which strips the petals and leaves bare stems.

The seed-stage meshes are a few hundred triangles and need no LODs.
"""
import random
import sys
from pathlib import Path

import bpy
from mathutils import Vector

sys.path.insert(0, str(Path(__file__).resolve().parent))
import build_flowers as bf  # noqa: E402

# Parts that come in crowds: at LOD2 every second one goes and the ones that
# stay are widened by this much, so the plant keeps its colour and fullness.
THINNED = {"petal": 1.7, "stamen": 2.0, "cam_leaf": 1.4}


def keep(n, count, widths):
    """`count` indexes out of n, both ends always, the widest spot if it is inside."""
    if count >= n:
        return list(range(n))
    peak = max(range(n), key=lambda i: widths[i])
    if count <= 3 and 0 < peak < n - 1:
        return [0, peak, n - 1]
    return sorted({round(i * (n - 1) / (count - 1)) for i in range(count)})


class LodBuilder(bf.MeshBuilder):
    def __init__(self, level):
        super().__init__()
        self.level = level
        self.seen = {}
        self.tips = []

    def thin(self, band):
        """Width factor for this part, or None when it is left out."""
        if self.level < 2 or band not in THINNED:
            return 1.0
        self.seen[band] = self.seen.get(band, 0) + 1
        return THINNED[band] if self.seen[band] % 2 else None

    def quad(self, pts, band, vs):
        # Hydrangea florets: four petals become one square through their tips.
        # At LOD2 the ball underneath carries the head on its own.
        self.tips.append((pts[2], vs[1] * 0.85))   # stands in for the dark gaps
        if len(self.tips) == 4:
            if self.level == 1:
                super().quad([p for p, _ in self.tips], band, [v for _, v in self.tips])
            self.tips = []

    def _flat(self, pts, widths, sides, band, count):
        idx = keep(len(pts), count, widths)
        super().strip([pts[i] for i in idx], [widths[i] for i in idx],
                      [sides[i] for i in idx], band)

    def ribbon(self, pts, widths, side, band):
        self.strip(pts, widths, [side] * len(pts), band)

    def strip(self, pts, widths, sides, band):
        if self.level == 2 and band == "iris_signal":
            return
        k = self.thin(band)
        if k:
            count = (len(pts) + 1) // 2 if self.level == 1 else 3
            self._flat(pts, [w * k for w in widths], sides, band, count)

    def leaf(self, base, direction, length, width, band, droop=0.2, fold=0.1,
             side=None, normal=None, profile=bf.LEAF_PROFILE):
        """Four triangles meeting on the midrib, or two at LOD2."""
        k = self.thin(band)
        if not k:
            return
        d = direction.normalized()
        if side is None:
            side = d.cross(bf.UP if abs(d.z) < 0.9 else Vector((1, 0, 0))).normalized()
        if normal is None:
            normal = side.cross(d).normalized()
        n = len(profile)
        peak = max(range(n), key=lambda i: profile[i])
        t = peak / (n - 1)
        # A pointed outline loses area against the rounded one, so widen it a bit.
        hw = width / 2 * k * 1.15
        length *= (k + 1) / 2
        at = [base + d * (length * s) - normal * (droop * length * s * s) for s in (0, t, 1)]
        lift = normal * (fold * hw * 2)
        left, right = at[1] - side * hw + lift, at[1] + side * hw + lift
        u0, u1 = self._u(band)
        um = (u0 + u1) / 2
        v0, vt, v1 = self._v(0), self._v(t), self._v(1)
        a = len(self.verts)
        if self.level == 1:
            self.verts += [at[0], right, at[2], left, at[1]]
            ring = [(um, v0), (u1, vt), (um, v1), (u0, vt)]
            for i in range(4):
                j = (i + 1) % 4
                self.faces.append((a + i, a + j, a + 4))
                self.uvs.append((ring[i], ring[j], (um, vt)))
        else:
            self.verts += [at[0], right, at[2], left]
            self.faces.append((a, a + 1, a + 2, a + 3))
            self.uvs.append(((um, v0), (u1, vt), (um, v1), (u0, vt)))

    def tube(self, pts, radii, band, sides=3, vr=(0.0, 1.0)):
        if band.startswith("hyd_"):          # the ball inside a flower head
            if self.level == 2:
                radii, vr = [r * 1.22 for r in radii], (0.10, 0.65)
            return super().tube(pts, radii, band, sides, vr)
        if max(radii) > 0.1:                 # the azalea's solid middle
            return super().tube(pts, radii, band, sides, vr)
        if band == "stamen":                 # hair thin: a flat strip will do
            k = self.thin(band)
            if k:
                side = bf.perp_frame((pts[-1] - pts[0]).normalized())[0]
                self._flat(pts, [r * 2 * k for r in radii], [side] * len(pts), band,
                           3 if self.level == 1 else 2)
            return
        idx = keep(len(pts), 4 if self.level == 1 else 2, radii)
        super().tube([pts[i] for i in idx], [radii[i] for i in idx], band, 3, vr)


def tris(obj):
    return sum(len(p.vertices) - 2 for p in obj.data.polygons)


def main():
    out = Path(sys.argv[sys.argv.index("--") + 1]).resolve()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    mat = bf.make_material(bpy.data.images.load(str(out / "flowers_palette.png")))
    grown = [f for f in bf.FLOWERS if not f[1].endswith("Small")]
    for col, (_, name, build, seed) in enumerate(grown):
        for level in (0, 1, 2):
            mb = LodBuilder(level) if level else bf.MeshBuilder()
            build(mb, random.Random(seed))
            obj = mb.to_object(f"{name}_LOD{level}", mat)
            if level:
                bf.export_fbx(obj, out / f"{obj.name}.fbx")
            bpy.context.view_layer.update()
            d = obj.dimensions
            print(f"LOD {obj.name}: {tris(obj)} tris, size {d.x:.2f} {d.y:.2f} {d.z:.2f}")
            obj.location = (col * 1.35, 0, (2 - level) * 1.65)

    bf.setup_lighting()
    scene = bpy.context.scene
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    cam.data.type = "ORTHO"
    cam.data.ortho_scale = 6.9
    cam.location = (2.7, -12, 2.45)
    cam.rotation_euler = (1.5708, 0, 0)
    scene.collection.objects.link(cam)
    scene.camera = cam
    scene.render.resolution_x, scene.render.resolution_y = 1800, 1350
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 24
    scene.render.filepath = str(out / "preview_lods.png")
    bpy.ops.render.render(write_still=True)


if __name__ == "__main__":
    main()
