<p align="center">
  <img src="docs/social.png" alt="KitsuneFlora" width="640"/>
</p>

# KitsuneFlora

![version](https://img.shields.io/badge/version-0.6.1-purple)
![7DTD](https://img.shields.io/badge/7DTD-V2.6--V3.5-orange)
![status](https://img.shields.io/badge/status-working-brightgreen)
[![tests](https://github.com/Kitsune-Den/KitsuneFlora/actions/workflows/tests.yml/badge.svg)](https://github.com/Kitsune-Den/KitsuneFlora/actions/workflows/tests.yml)
![code](https://img.shields.io/badge/code-CC_BY--NC--SA_4.0-blue)
![meshes](https://img.shields.io/badge/meshes-Asset%20Store%20EULA-lightgrey)

Standalone 7 Days to Die V2.6-V3.5 mod adding ten Japanese-themed trees and garden plants: **sakura** (cherry blossom ~ bloom + leaf variants), **keyaki** (Japanese zelkova), **dogwood** (pink + white hanamizuki), **plane tree** (suzukake-no-ki), **bamboo**, **black pine** (kuromatsu), **boxwood** (tsuge), and **painted fern** (nishikishida). Everything is choppable, drops wood, and grows visibly from seed → sapling → mature using bundled custom meshes. Bamboo and black pine grow through a true three-stage chain; bamboo, boxwood and ferns plant in dense groves instead of tree-spaced. v0.5 adds three decor flowers built for this mod: **spider lily** (higanbana), **hydrangea** (ajisai) and **camellia** (tsubaki); v0.6 adds **iris** (ayame) and **azalea** (tsutsuji). Flowers drop no wood; picking one returns its seed.

## Status

**🌸 v0.6 WORKING ~ 2026-12-28.**

- 37 block defs across two templates: 10 trees/plants in mature, growth-stage, wild-variety and seed forms, plus 5 flowers (mature + seed each)
- 37 wrapped prefabs in the `KitsuneFlora.unity3d` asset bundle
- Biome decoration (pine_forest, rare-to-common), farm loot drops, trader stock
- Bamboo + black pine grow through true three-stage meshes; bamboo, boxwood and ferns plant adjacent for dense groves and hedges
- Foliage sways with a custom vertex-wind shader; saplings sit still
- Hand-drawn item icons for all 10 trees and plants ~ distinct mature and seed art. The flower icons are renders of their meshes for now
- Names and descriptions in English plus German, Spanish, French, Italian, Japanese, Korean, Polish, Brazilian Portuguese, Russian, Turkish, and Simplified and Traditional Chinese (v0.4)
- First documented V2.6 working pattern for custom-mesh blocks via mod bundle (see "The bug nobody else online has documented" below)

## Compatibility

| Game version | Mod version | State |
|---|---|---|
| V3.5 | 0.6.1 | Same plants, blocks and settings as 0.6.0, lighter to draw (see "Keeping the frame rate up"). Loads with no errors on a V3.5.0 (b16) dedicated server. Not yet looked at in a V3.5 game client |
| V3.4 | 0.6.0 | Adds iris and azalea. Checked in-game on V3.4.0 (b10): both place from the creative menu, render from every side and sway. Same not-yet-checked list as the 0.5 flowers. Everything else is the same as 0.5.2 |
| V3.4 | 0.5.2 | Same as 0.5.1 with boxwood that sways visibly (checked in-game on V3.4.0 b10) |
| V3.4 | 0.5.1 | Same as 0.5.0 with painted ferns that sway visibly. Flowers checked in-game on V3.4.0 (b10): mod loads clean, all three place from the creative menu, render from every side and sway. Not yet checked: picking one for its seed, growing from seed, look at night, wild spawns, loot and trader stock. Trees and garden plants use the same meshes and hitboxes as 0.4.3 |
| V3.4 | 0.4.3 | Tested in-game on V3.4.0 (b10): loads clean, plants place, saplings grow to mature trees, boxwood breaks in one punch and drops wood + seed, English names show, trees no longer look lit at night, tree and sapling hitboxes match their trunks |
| V3.3 | 0.3.11 or newer | Same block-loading code as V3.4; not separately play-tested |
| V3.0 - V3.2 | 0.3.10 or newer | 0.3.10 was verified on V3.0 |
| V2.6 | 0.3.10 or newer | 0.3.11 and newer are compatible by design (see "V3.x modding lessons") but has not been re-tested on V2.6 |

**V3.3 and later need 0.3.11 or newer.** Older builds use dotted `PlantGrowing.Next` property names, which V3.3+ rejects outright.

**Names on V3.x need 0.4.0.** V3.x reads only `Config/Localization.csv`, so 0.3.11 and earlier (which ship only `Localization.txt`) show raw block keys there. 0.4.0 carries the same blocks as 0.3.11 plus the `.csv`. English names and descriptions were checked in-game on V3.4; the 12 translations have not been read by native speakers.

**Trees lit at night are fixed in 0.4.1.** Earlier bundles took ambient light at full strength, so Flora trees stayed bright after dark while vanilla trees went black (see "V3.x modding lessons").

**Painted ferns sway from 0.5.1, boxwood from 0.5.2.** Both were on the wind shader all along, but their settings left 5 to 8 mm of movement at the tips, which reads as still (see "V3.x modding lessons").

**Oversized tree hitboxes are fixed in 0.4.3.** A planted tree seed had an invisible box around it far bigger than the sapling, and grown trees could be targeted while aiming beside the trunk. The boxes now match the trunks (see "V3.x modding lessons"). 0.4.2 fixed the saplings and most trees; the cherry tree needed 0.4.3.

### Adding Flora to a world you already play

In testing this was safe on a healthy save and went wrong when the save's block ID map (`blockmappings.nim`) did not load. One player hit it with the map file present, so treat an existing save as a risk and load Flora last if anything looks swapped.

What happens: the save records a name for every block ID it has stored, and the game uses that map to keep those IDs fixed when the mod list changes. Without the map the game hands out IDs in load order. Flora adds 29 blocks (35 from 0.5.0, 39 from 0.6.0) and its folder loads alphabetically before a lot of other mods, so every block from those mods moves 29 slots and the save shows the wrong block in their place.

Reported case (November 2026, Flora 0.4.1 on V3.3.0 with MPLogue's Urban Decay): giant floating advertisement signs along roads. In Urban Decay's block list the street lights and electric meter boxes sit exactly 29 slots after its billboards.

Tested on a V3.3.0 dedicated server (world Pregen06k01, Urban Decay 3.1, Flora 0.4.1). A town was generated with Urban Decay alone, then the block ID table was dumped before and after each change:

| Change to the save | Result |
|---|---|
| Add Flora, map intact | All 538 Urban Decay blocks already in the save keep their IDs, street lights included. Only blocks the save had never stored move |
| Add Flora, `blockmappings.nim` missing | All 1189 later blocks move by exactly 29. `mpl_udx_streetLight01` becomes `mpl_billboard_41_9x6`, `mpl_udg_streetLight01` becomes `mpl_ud_Billboard_Rotate_01`, meter boxes become billboards 16 to 40 |
| Same, folder renamed `zzz_KitsuneFlora` | Nothing moves |

This was checked through the ID tables, not by looking at the world in a client.

The reporter confirmed the rename in play: with the folder as `zzz_KitsuneFlora` the billboards were gone from the areas they checked, on the same save, without deleting anything. Their `blockmappings.nim` was present (about 281 KB), so in their case either the map did not load or the affected blocks were never recorded in it. Which one is not known.

How to tell: the log of an affected session has `Could not load block-name-mappings file` or `Block IDs withOUT mapping`. A healthy one says `Block IDs with mapping`.

If you see something like this:

1. Restore a backup of the save from before Flora was added, and check it contains `blockmappings.nim`.
2. If that does not help or there is no backup, rename the mod folder so it loads last, for example `zzz_KitsuneFlora`. Its blocks then take IDs after every other mod.
3. Do not rename the folder on a world that was started with Flora installed. That can move the IDs the other way.

Nothing in Flora's own files touches signs, and newer Flora versions do not change this: it is how the game assigns IDs. Any mod that adds blocks behaves the same way.

## Layout

```
KitsuneFlora/                      ← what ships in the mod
├── ModInfo.xml
├── Config/
│   ├── blocks.xml                 37 block defs: trees, growth stages, wild variants, flowers + seeds (plus 2 templates)
│   ├── biomes.xml                 inject mature trees, wild variants + flowers into pine_forest decoration list
│   ├── loot.xml                   add seeds to vanilla `seeds` / `seedsNoFlowers` groups (flower seeds go in `seeds` only)
│   ├── traders.xml                add seeds to shared `seeds` trader_item_group
│   ├── Localization.csv           display names + descriptions in 13 languages (read by V3.x)
│   └── Localization.txt           the same table for V2.x ~ keep the two in sync
├── Resources/
│   └── Bundles/
│       └── KitsuneFlora.unity3d   ← gitignored, rebuilt from Unity (~132 MB)
└── UIAtlases/
    └── ItemIconAtlas/             25 PNGs only ~ one per distinct CustomIcon value

Workspace/                         ← dev artifacts, NOT shipped in the mod
├── WrapTreePrefabs.cs             Unity Editor script: wraps Asset Store prefabs into bundle-safe wrappers + applies scale + strips inner colliders
├── tag_bundle_colliders.py        Post-export step: tags every wrapper-root collider T_Block so model blocks can be hit (see "V3.x modding lessons")
├── tune_bundle_lighting.py        Sets ambient strength / tint on the tree materials in a built bundle, for tuning without a Unity rebuild
├── fit_tree_colliders.py          Fits the tree and sapling colliders to their trunks in a built bundle (`--check` reports misfits)
├── inspect_bundle.py              Verifies each wrapper root points at the mesh it should
├── OptimizeFlora.cs               Unity Editor script: LODs on the wrappers, texture and material settings, plus the bundle build (see "Keeping the frame rate up")
├── build_flowers.py               Blender script: generates the flower meshes, their shared palette texture, previews and icons
├── build_flower_lods.py           Blender script: the same flowers with fewer triangles, for medium and long range
├── FlowerMeshes/                  Output of the two flower scripts: FBX files + palette, copied into the Unity project
└── IconSources/                   Original kebab-case PNGs (sakura-bloom.png etc.) + parked icons for the future ginko slot
```

Unity workspace lives in a sibling `RedFoxAnimated` Unity project (path is local to the developer's machine). Asset Store source FBX files are imported there and never enter this repo.

**Icon discipline:** the `UIAtlases/ItemIconAtlas/` folder is treated as a "shipped artifact" ~ only PNGs whose filename matches a block's `CustomIcon` value live there. Source masters (the kebab-case originals) live in `Workspace/IconSources/` so they survive in the repo without bloating the mod's runtime atlas.

## Block roster

**RoadsideTrees pack ~ specimen trees** (spaced apart like real trees):

| Tree | Mature block(s) | Seed block | Bundle wrappers (mature / small) |
|---|---|---|---|
| Sakura | `treeKitsuneSakura`, `treeKitsuneSakuraLeaf` | `treePlantedKitsuneSakura1m`, `treePlantedKitsuneSakuraLeaf1m` | `*Root`, `*LeafRoot` / `*SmallRoot`, `*LeafSmallRoot` |
| Keyaki | `treeKitsuneKeyaki` | `treePlantedKitsuneKeyaki1m` | `treeKitsuneKeyakiRoot` / `*KeyakiSmallRoot` |
| Dogwood | `treeKitsuneDogwood`, `treeKitsuneDogwoodLeaf` | `treePlantedKitsuneDogwood1m` (shared) | `*DogwoodRoot`, `*DogwoodLeafRoot` / `*DogwoodSmallRoot` |
| Plane tree | `treeKitsunePlaneTree` | `treePlantedKitsunePlaneTree1m` | `*PlaneTreeRoot` / `*PlaneTreeSmallRoot` |

**FreeJapaneseGarden pack ~ garden plants:**

| Plant | Mature / stages | Seed block | Notes |
|---|---|---|---|
| Bamboo | `treeKitsuneBamboo`, `treeKitsuneBambooMid` | `treePlantedKitsuneBamboo1m` | True 3-stage growth (Small → Mid → Big mesh); plants in dense groves |
| Black pine | `treeKitsuneBlackPine`, `treeKitsuneBlackPineMid` | `treePlantedKitsuneBlackPine1m` | True 3-stage growth; stays tree-spaced |
| Boxwood | `treeKitsuneBoxwood` | `treePlantedKitsuneBoxwood1m` | Single mesh; plants in dense hedges |
| Painted fern | `treeKitsunePaintedFern` | `treePlantedKitsunePaintedFern1m` | Single mesh; plants in dense ground-cover patches |

Wild-variety blocks ~ `treeKitsuneBambooWild{Small,Mid,Big}`, `treeKitsuneBoxwood{B,C}`, `treeKitsunePaintedFernB` ~ share a base plant's name and seed drop but swap in alternate meshes, so a biome-spawned grove isn't a field of clones.

**Flowers ~ original meshes, decor only (v0.5, v0.6):**

| Flower | Mature block | Seed block | Notes |
|---|---|---|---|
| Spider lily | `treeKitsuneSpiderLily` | `treePlantedKitsuneSpiderLily1m` | Clump of red blooms on bare stems, about 0.9 m tall |
| Hydrangea | `treeKitsuneHydrangea` | `treePlantedKitsuneHydrangea1m` | Blue and pink mophead shrub, about 0.8 m tall |
| Camellia | `treeKitsuneCamellia` | `treePlantedKitsuneCamellia1m` | Evergreen shrub with red blooms, about 1.5 m tall |
| Iris | `treeKitsuneIris` | `treePlantedKitsuneIris1m` | Fans of sword leaves under violet flowers, about 0.9 m tall |
| Azalea | `treeKitsuneAzalea` | `treePlantedKitsuneAzalea1m` | Clipped mound covered in pink flowers, about 0.6 m tall |

Flowers use the grove pattern (crop-class seed, `treeKitsuneGroveMaster` mature block), break in one punch and return only their own seed: no wood, no item, no recipe. All three share one material and one small palette texture, on the same wind shader as the other plants. Their seeds are in the `seeds` loot and trader groups but not `seedsNoFlowers`.

**Two grove mechanics:** bamboo/boxwood/fern seeds extend the vanilla *crop* base (`cropsGrowingMaster`, `Class="PlantGrowing"`) and their mature blocks extend a custom `treeKitsuneGroveMaster` model-block template ~ both escape the vanilla tree class (`ModelTree`), which enforces a minimum tree-to-tree spacing at placement time that no XML property can override. The result: dense groves and hedges. Black pine and the RoadsideTrees specimens keep the tree class and stay spaced.

**Parked for a future build:**

- `treeKitsuneGinko` ~ icons (`ginko.png` / `ginko-seed.png`) sit in `Workspace/IconSources/` waiting for a real ginkgo asset. The RoadsideTrees pack labels its plane tree confusingly but it isn't a ginkgo.
- `treeKitsuneAzalea` ~ the Azalea_wide.prefab from the RoadsideTrees pack is too flat-and-wide to play nicely with 7DTD's voxel system: hit registration fights the tree-shape collider when MultiBlockDim is small, and rendering breaks down when MultiBlockDim is too compact. Icons (`azalea.png` / `azalea-seed.png`) parked in `Workspace/IconSources/` until a better-suited asset or shrub-pattern lands.

## Vanilla pattern: seeds = blocks, not items

Vanilla 7DTD doesn't have separate "seed items" ~ for trees AND crops, the planted block (`treePlantedOak1m`, `plantedCorn1`) IS the inventory item. `CreativeMode="Player"` makes it placeable; a Harvest drop makes it pickup-able. KitsuneFlora follows this pattern: the `treePlantedKitsuneXxx1m` blocks double as the seeds players hold.

The seed-stage block uses a **small variant of the same tree** from the bundle (`treeKitsuneSakuraSmallRoot` etc., wrapped at 0.35 localScale) so a freshly-planted seed appears as a recognizable young tree rather than the generic vanilla oak sapling mesh.

## License & asset attribution

**Tree and plant meshes** come from two Unity Asset Store packages:

- **"Roadside Trees"** ~ the specimen trees (sakura, keyaki, dogwood, plane tree), purchased under one developer seat.
- **"FreeJapaneseGarden"** by Waldemarst ~ the garden plants (bamboo, black pine, boxwood, painted fern).

The five **flower meshes** (spider lily, hydrangea, camellia, iris, azalea) are not from an asset pack: they are generated by `Workspace/build_flowers.py` in Blender, and the FBX files are in `Workspace/FlowerMeshes/`.

Both are bundled into the compiled `KitsuneFlora.unity3d` file as part of this mod (a derivative work, permitted under the Unity Asset Store EULA). Specifically:

- ✅ The compiled `.unity3d` bundle ships with the mod.
- ❌ Source FBX / texture files from either pack are **NOT** redistributed. The `Assets/RoadsideTrees/` and `Assets/Waldemarst/` Unity import folders are `.gitignore`'d and never committed.
- ❌ You cannot extract the source FBX from the bundle and reuse it elsewhere.
- If you want to extend this mod with additional assets from either pack, grab your own copy from the Unity Asset Store (FreeJapaneseGarden is free).

**Mod code, XML, custom textures, and icons** © AdaInTheLab, licensed under [CC BY-NC-SA 4.0](LICENSE) with an extra permission for servers that make money: see [NOTICE.md](NOTICE.md).

## The bug nobody else online has documented

Asset Store FBX-derived prefabs (Roadside Trees, etc.) share their **root GameObject name** with the FBX file. When OCB UnityAssetExporter bundles the prefab, the FBX's auto-generated GameObject of the same name comes along as a dependency. The bundle ends up with **TWO root GameObjects with the same name**:

- The FBX's auto-GameObject ~ Transform only, no LODGroup, no collider (registered first)
- The actual prefab ~ Transform + LODGroup + BoxCollider (the real one)

When 7DTD's bundle loader resolves `#@modfolder:Bundle.unity3d?PrefabName`, it picks the FIRST GameObject with that name ~ the empty FBX wrapper. No collider → walk-through, no LODGroup → mesh missing in some draws.

### The fix

Wrap each prefab in a **NEW outer GameObject** with a unique filename (e.g. `treeKitsuneSakuraRoot.prefab`) that doesn't collide with the FBX's auto-name. The new outer becomes the bundle root for that asset.

Procedure (automated by `Workspace/WrapTreePrefabs.cs`):

1. Editor script creates wrapper prefabs in `Assets/KitsuneTreeWrappers/` containing the original prefab as a child + a new `BoxCollider` on the wrapper root.
2. Inner colliders are stripped (Asset Store prefabs ship with their own trunk capsules ~ leaving them in causes HP-bar flicker on chop because the raycast bounces between overlapping colliders).
3. Small/sapling variants get a 0.35 localScale applied to the inner so they read as saplings rather than full trees.
4. Update the OCB Bundle asset's Objects list to point at the new wrapper prefabs.
5. Update `blocks.xml` Model references to use the wrapper's unique name (`?treeKitsuneSakuraRoot`, etc.).
6. Run `Workspace/OptimizeFlora.cs` again (re-wrapping drops its LOD changes) and build the bundle with it.
7. Run `Workspace/tag_bundle_colliders.py` on the exported bundle (see "V3.x modding lessons" ~ without it boxwood, ferns and grove seeds can't be hit).

Verification with UnityPy: bundle's top-level GameObjects should include all 37 wrapper names (Transform + BoxCollider, no orphaned inner colliders). The old FBX-named GameObjects may still be present as dependencies but aren't referenced by XML.

## Other V2.6 modding lessons baked into this mod

- **Two-step XML pattern** (template extending `treeMaster` with a *vanilla* model path → tree extending the template with the mod-bundle path) is the correct V2.6 inheritance flow per War3zuk FarmLife (Nexus mod 2108). Without the vanilla-pointed template at the root, terrain block registration fails and you get walk-through trees.
- **`Material="MtreeWoodLarge"` explicit override** ~ needed even though parent sets it, V2.6 inheritance occasionally loses the value.
- **No re-stated `Path` or `Collide`** ~ let inheritance handle, restating breaks vanilla logic.
- **Bundle-side BoxCollider on the wrapper root** ~ see "The fix" above.
- **No `.prefab` extension on bundle asset names** ~ `?treeKitsuneSakuraRoot` not `?treeKitsuneSakuraRoot.prefab`.
- **Hitbox sizing** ~ keep collider radius ≤ 0.5m on 1×N×1 MultiBlockDim trees, otherwise the wider collider overlaps neighboring blocks and HP overlay flickers.

## V3.x modding lessons

- **Nested `PlantGrowing`, never dotted.** V3.3+ throws `Property name 'PlantGrowing.Next' contains illegal character '.'` and block loading fails. Write the growth chain as `<property class="PlantGrowing"><property name="Next" value="..."/></property>`. V3.x reads only that nested class; V2.6 reads the dotted key but flattens the nested form into it on load, so the nested form is the one spelling that serves both.
- **`CreativeMode` is never inherited.** `Extends` copies every property except `CreativeMode`, so a template block shows up in the creative menu (icon-less) unless it sets `CreativeMode="None"` itself, and each child that should be listed must set `Player` itself.
- **`ModelEntity` colliders must be tagged `T_Block`.** A melee hit on a `Shape="ModelEntity"` block only counts as a block hit when the struck collider carries the game's `T_Block` tag. The engine never assigns it; vanilla prefabs ship with it. A bundle exported from a Unity project without the game's tag table comes out `Untagged`: the punch lands, is classed as a non-block hit, and nothing happens. Tree-class blocks hide the problem because `BlockModelTree` re-tags its colliders `T_Deco` at runtime. `Workspace/tag_bundle_colliders.py` patches the tag into a built bundle (Unity stores a custom tag as 20000 + its index in the *game's* tag list; `T_Block` is 20004):

  ```bash
  python Workspace/tag_bundle_colliders.py exported.unity3d KitsuneFlora/Resources/Bundles/KitsuneFlora.unity3d --game "<7 Days To Die install dir>"
  python Workspace/tag_bundle_colliders.py KitsuneFlora/Resources/Bundles/KitsuneFlora.unity3d --check
  ```

- **One-punch needs low `MaxDamage`.** The bare fist does 2.2 block damage, so "one punch" means `MaxDamage` of 2 or less; the grove plants use 1.
- **Template `ModelOffset` is sized for trees.** The grove template's `0,-0.3,0` buries a 0.8-block shrub to a stub; boxwood and fern blocks override it to `0,0,0`.
- **Tree shaders must not take stock ambient at full strength.** The two tree shaders are plain Lambert surface shaders. With Unity's built-in ambient, every Flora tree (bark included) looked lit at night next to vanilla trees. Turning the material tint down does not fix it: that dims daylight by the same amount, which is why the May 2026 tint change only "improved a little". The shaders now use `noambient` and add ambient back in `surf` as `o.Emission = albedo * ShadeSH9(worldNormal) * _AmbientScale`, so ambient has its own material slider. Shipped values: `_AmbientScale` 0.3, tints at 1.5x the old ones (capped at 1). They are saved in the Unity project's materials; `Workspace/tune_bundle_lighting.py` patches them into a built bundle to try other values without a rebuild. The shader sources live in the Unity project (`Assets/RoadsideTrees/Shaders`), not in this repo.

- **Wind height start must sit below a short plant.** The wind shader keeps everything under `_WindHeightStart` still and ramps sway in slowly above it: displacement is `_WindStrength * (height - start) * 0.5`, capped at `_WindStrength`. The painted fern tops out at 0.44 m and shipped with a start of 0.18 and strength 0.042, which is about 5 mm at the tips. From 0.5.1 it uses start 0 and strength 0.09, about 20 mm, in line with the flowers. Boxwood (0.76 m tall) shipped with start 0.3 and strength 0.034, about 8 mm; from 0.5.2 it uses start 0 and strength 0.055, about 20 mm at the top, with its slower frequency kept so it reads as a stiff shrub. The values are saved in the Unity project's materials.

## Keeping the frame rate up

0.6.1 changes how the plants are stored and drawn, not what they do. `Workspace/OptimizeFlora.cs` applies all of this in the Unity project and builds the bundle.

| Scene, 2560x1440 | 0.6.0 | 0.6.1 |
|---|---|---|
| 100 bamboo groves | 8.0 ms | 5.7 ms |
| 400 grown flowers | 6.3 ms | 3.5 ms |
| 144 black pine, boxwood and fern | 4.3 ms | 3.6 ms |
| 144 seedlings | 4.0 ms | 3.6 ms |
| Nothing planted | 1.5 ms | 1.5 ms |

These are median frame times over 10 rounds in a small Unity test scene on an RTX 5070, with other programs running. They show the difference between the two bundles, not the frame rate in the game.

- **Mipmaps and compression.** The bamboo, boxwood and fern leaf textures shipped uncompressed and without smaller versions for distance. Texture data went from 522 MB to 262 MB, and the bundle from 201 MB to 132 MB.
- **Preserve leaf area at the real cutoff.** The shader multiplies the texture's alpha by the material colour's alpha before it cuts at `_Cutoff`. A material with colour alpha 0.7 and cutoff 0.5 really cuts the texture at 0.71. With "Preserve Coverage" left at 0.5, bamboo loses more than half its leaves at a distance. The script works out the value per texture.
- **Flowers have three detail levels.** The simpler ones come from `build_flower_lods.py`, which reruns the flower generators with fewer parts. Blender's Decimate modifier tore petals off instead.
- **Seedlings use the tree's own lower detail meshes.** The cherry saplings carried the full 60,000 triangle tree.
- **GPU instancing stays off.** It was slower for these plants in every scene tested.
- **No `CompleteAssets` in the build.** The exporter's own button packs every asset in full, including meshes and textures nothing uses.

## Known log messages

- **Tree-class blocks are always solid, so their collider must be trunk sized.** Trees and planted tree seeds extend `treeMaster` / `treeMasterGrowing` (shape `DistantDecoTree`). When the model spawns, the game re-tags every collider `T_Deco` and moves it to the tree collision layer, so `Collide="melee"` in blocks.xml does nothing for them, and that collider is also what the crosshair hits. The wrapper boxes used to be far wider than the trunks: saplings had a box about 1 m wide and up to 3.5 m tall (an invisible wall around a freshly planted seed), a cherry tree a 0.8 m box around a 0.4 m trunk, a dogwood a 0.8 m box around a 0.15 m trunk. Trees can sit at 45 degrees, so a box corner sticks out further, and tools aim with a small sphere cast on top of that: you could target a tree while aiming well beside it. The boxes are now roughly the trunk (saplings 0.3 m, cherry 0.4 m, dogwood 0.3 m, keyaki 0.55 m, plane tree 0.4 m, black pine 1 m). A box does not have to sit on the block centre: the cherry trunk leans about 0.13 m off centre at chest height, so its box is centred on the trunk there. 0.4.2 shipped the cherry with a 0.6 m box on the block centre, which still left empty box beside the trunk. The sizes are saved in the Unity wrapper prefabs and in `WrapTreePrefabs.cs`; `Workspace/fit_tree_colliders.py` patches a bundle built before that. Crop-class seeds (boxwood, ferns, planted bamboo) are unaffected: `Collide="melee"` works there.

**`Block 'treeKitsuneXxx' needs a deco shape assigned but has not!`** ~ harmless, by design.

7DTD's `DecoObject` system (the batched renderer for biome decorations) builds a "deco
shape" ~ a lightweight imposter representation ~ for each block the chunk decorator
places. It derives that from the block's model, and the engine only generates it for its
own built-in model assets ~ there's no path to produce one from a mod's `.unity3d`
bundle mesh. So every Kitsune tree the biome decorator places logs this line once.

It is purely cosmetic. The block still spawns and renders via its normal model; it just
skips the distant-imposter optimisation. Confirmed by comparison with vanilla `rock01`
and `treeStump`, which carry the *identical* block config (`Shape="ModelEntity"`,
`IsTerrainDecoration="true"`) yet never log it ~ the sole difference is vanilla model vs
mod-bundle model. No `Shape`, `IsTerrainDecoration`, or other XML property changes it
(all tested against vanilla). It's the deco-system counterpart of the terrain-registration
quirk above, and unlike terrain registration there is no XML hook for it.

Silencing it would require a Harmony patch ~ disproportionate for a one-line, non-fatal
message on an otherwise XML-only mod. Left as-is deliberately.

## Tests

XML-only mods don't have classic unit tests, but they have plenty of *cross-references* that can rot silently: rename a block in `blocks.xml` and forget to update `biomes.xml`, ship a CustomIcon without the matching PNG, add a block and forget its Localization entry. `tests/test_validation.py` (pytest, 20 cases) catches all of that before the game does:

```bash
pip install -r tests/requirements.txt
pytest -v tests/
```

What it checks:

- All XML files parse cleanly
- Every `<drop event="Destroy">` and `PlantGrowing` `Next` references a block that exists
- No property name contains a `.` (V3.3+ refuses to load those)
- Every `CustomIcon` value has a matching PNG in `UIAtlases/ItemIconAtlas/`
- Every concrete block has both a name and a description entry in `Localization.txt`
- `Localization.txt` and `Localization.csv` match, every row fits the header (an unquoted comma used to cut descriptions short) and every row is filled in for all 12 languages
- `biomes.xml` / `loot.xml` / `traders.xml` only reference blocks that exist
- `ItemIconAtlas/` contains no orphan PNGs (source masters live in `Workspace/IconSources/` instead ~ see Icon discipline note above)
- `ModInfo.xml` `<Version>` agrees with the `vX.Y WORKING` line in this README

GitHub Actions runs the same suite on every push ~ the `tests` badge above is the latest result.

## Sync workflow (dev → game)

Edits land in `<repo>/KitsuneFlora/` and need to be copied to the game's `Mods/KitsuneFlora/` folder for 7DTD to pick them up. The bundle is built by `Workspace/OptimizeFlora.cs` (batch command in its header; it uses OCB UnityAssetExporter's settings from `Assets/Bundles/KitsuneFloraBundle`) to a folder outside the repo, then tagged with `Workspace/tag_bundle_colliders.py` into the repo's `Resources/Bundles/` path and copied across to the game folder. Don't build straight over the repo's bundle: a raw build is untagged. The exporter's own Inspector button still works, but it packs every unused texture and mesh of the source assets too.

## Author / Repo

Author: AdaInTheLab (adainthelab@gmail.com)
Repo: standalone, may eventually be folded into KitsuneCompanion.
