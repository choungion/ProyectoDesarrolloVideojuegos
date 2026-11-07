# Pixel UI Icons Free

20 pixel-art icons, 16x16 and outlined, from the nine categories of Pixel UI Icons: weapons,
equipment, consumables, currency, resources, tools, menu, stats and status. Each is a plain PNG,
so they work in any engine; they are drawn in the same palette as the Pixel UI kits.

**The full pack:** **[Pixel UI Icons](https://heyheythere.itch.io/pixel-ui-icons)** has 200: 14 weapons, 15 pieces of
equipment, 25 foods and potions, 17 coins, gems and keys, 15 resources, 17 tools, 61 menu buttons,
18 stats and 18 status effects. Same files and names: install it over this one.

## Files

- `addons/pixel_ui_icons/icons/<category>/<name>.png`: one icon each, on a transparent background.
- `sheets/pixel_ui_icons.png`: all of them on one sheet, 20 to a row, each category starting a new
  row, with `_2x` and `_4x` copies scaled up pixel for pixel. `sheets/pixel_ui_icons.json` gives
  each icon's category and its top-left corner on the 1x sheet (`tile` is 16).
- `addons/pixel_ui_icons/pixel_ui_icons.gd`: the names by category, for Godot.
- `addons/pixel_ui_icons/demo/`: a browser of the icons.

## Godot 4.3+

1. Copy `addons/pixel_ui_icons/` into your project (and `sheets/` if you want the sheets).
2. *Project Settings > Rendering > Textures > Default Texture Filter*: **Nearest**, or the pixels blur.
3. Use an icon's PNG anywhere a texture goes, or look icons up by name:

```gdscript
const Icons := preload("res://addons/pixel_ui_icons/pixel_ui_icons.gd")

$Button.icon = Icons.texture("sword")
for name in Icons.names("consumables"):
	print(name)
```

Scale the UI by whole numbers (2x, 3x, 4x) so the pixels stay square: set *Display > Window >
Stretch > Mode* to `canvas_items`, and either use a small viewport or set
`get_tree().root.content_scale_factor`, as `demo/demo.gd` does.

## Other engines

Import the PNGs as sprites with point (nearest) filtering, no compression and no mipmaps, or slice
`sheets/pixel_ui_icons.png` into 16x16 cells, naming each from the JSON.
