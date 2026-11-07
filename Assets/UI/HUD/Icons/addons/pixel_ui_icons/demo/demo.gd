extends Control
## Every icon by category: pick a category or type a name, and point at an icon to see it large
## with its file. "In a game" puts them in a HUD, an inventory, a quest log and a hotbar.
## The panels are plain StyleBoxFlats in Pixel UI's stone colours, the font is Hearth.

const Icons := preload("res://addons/pixel_ui_icons/pixel_ui_icons.gd")
const FONT := "res://addons/pixel_ui_icons/demo/font/hearth.fnt"
const ART_HEIGHT := 240.0
const INK := Color8(20, 22, 32)
const SHADE := Color8(58, 64, 86)
const BASE := Color8(92, 100, 128)
const LIGHT := Color8(150, 160, 186)
const HIGH := Color8(214, 220, 236)
const SLOT := Color8(34, 37, 52)
const GOLD := Color8(255, 206, 84)

## "browse" or "game": the view it opens on (a store capture sets it).
@export var view := "browse"
## The icon shown first.
@export var selected := "sword_gold"

var category := ""
var grid: GridContainer
var search: LineEdit
var preview: TextureRect
var sizes: Array[TextureRect] = []
var name_label: Label
var path_label: Label
var pages := {}
var picks := ButtonGroup.new()


## Draws the UI at a whole-number scale so the art pixels stay square: the largest that still
## fits `art_height` pixels of art on screen.
static func pixel_scale(node: Node, art_height: float) -> void:
	var window := node.get_tree().root
	window.content_scale_factor = 1.0
	window.content_scale_factor = maxf(1.0, floorf(window.get_visible_rect().size.y / art_height))


static func box(fill: Color, border: Color, margin := 3) -> StyleBoxFlat:
	var s := StyleBoxFlat.new()
	s.bg_color = fill
	s.border_color = border
	s.set_border_width_all(1)
	s.set_content_margin_all(margin)
	s.anti_aliasing = false
	return s


## The demo's look: Hearth at 8 px, flat panels, buttons, slots (the `Slot` Button variation),
## a text field and a thin scroll bar.
static func kit_theme() -> Theme:
	var t := Theme.new()
	t.default_font = load(FONT)
	t.default_font_size = 8
	t.set_color("font_color", "Label", HIGH)
	t.set_type_variation(&"Title", &"Label")
	t.set_color("font_color", "Title", GOLD)
	t.set_stylebox("panel", "PanelContainer", box(SHADE, INK, 4))
	t.set_type_variation(&"SlotPanel", &"PanelContainer")
	t.set_stylebox("panel", "SlotPanel", box(SLOT, INK, 1))
	for type in [&"Button", &"Slot"]:
		var pad := 1 if type == &"Slot" else 2
		t.set_stylebox("normal", type, box(SLOT if type == &"Slot" else BASE, INK, pad))
		t.set_stylebox("hover", type, box(SHADE if type == &"Slot" else LIGHT, LIGHT if type == &"Slot" else INK, pad))
		t.set_stylebox("pressed", type, box(SHADE if type == &"Slot" else GOLD, GOLD if type == &"Slot" else INK, pad))
		t.set_stylebox("focus", type, StyleBoxEmpty.new())
		t.set_color("font_color", type, HIGH)
		t.set_color("font_hover_color", type, Color.WHITE)
		t.set_color("font_pressed_color", type, INK)
		t.set_color("font_hover_pressed_color", type, INK)
	t.set_type_variation(&"Slot", &"Button")
	t.set_stylebox("normal", "LineEdit", box(INK, BASE, 3))
	t.set_stylebox("focus", "LineEdit", box(INK, GOLD, 3))
	t.set_color("font_color", "LineEdit", HIGH)
	t.set_color("font_placeholder_color", "LineEdit", LIGHT)
	t.set_color("caret_color", "LineEdit", GOLD)
	var track := box(INK, INK, 0)
	track.content_margin_left = 2
	track.content_margin_right = 2
	var grab := box(BASE, BASE, 0)
	grab.content_margin_left = 2
	grab.content_margin_right = 2
	t.set_stylebox("scroll", "VScrollBar", track)
	for part in ["grabber", "grabber_highlight", "grabber_pressed"]:
		t.set_stylebox(part, "VScrollBar", grab)
	return t


## The icon at `k` times its size; empty where it isn't in the set.
static func art(name: String, k := 1) -> TextureRect:
	var r := TextureRect.new()
	r.texture = Icons.texture(name)
	r.texture_filter = CanvasItem.TEXTURE_FILTER_NEAREST
	r.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	r.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
	r.custom_minimum_size = Vector2(16, 16) * k
	return r


static func label(parent: Control, text: String, variation := &"") -> Label:
	var l := Label.new()
	l.text = text
	l.theme_type_variation = variation
	parent.add_child(l)
	return l


static func row(parent: Control, separation := 2) -> HBoxContainer:
	var h := HBoxContainer.new()
	h.add_theme_constant_override("separation", separation)
	parent.add_child(h)
	return h


## A titled panel at `at`; add its content to the returned VBox.
static func window(parent: Control, title: String, at: Vector2, width: float) -> VBoxContainer:
	var panel := PanelContainer.new()
	panel.position = at
	panel.custom_minimum_size.x = width
	parent.add_child(panel)
	var v := VBoxContainer.new()
	v.add_theme_constant_override("separation", 3)
	panel.add_child(v)
	label(v, title, &"Title")
	return v


## An item slot holding `name`, a count in its corner when over 1.
static func slot(parent: Control, name: String, count := 0) -> PanelContainer:
	var s := PanelContainer.new()
	s.theme_type_variation = &"SlotPanel"
	parent.add_child(s)
	if name == "":
		return s
	var a := art(name)
	a.tooltip_text = name.capitalize()
	s.add_child(a)
	if count > 1 and a.texture != null:
		var n := Label.new()
		n.text = str(count)
		n.add_theme_color_override("font_shadow_color", INK)
		a.add_child(n)
		n.position = Vector2(17 - n.get_minimum_size().x, 9)
	return s


func _ready() -> void:
	get_viewport().canvas_item_default_texture_filter = Viewport.DEFAULT_CANVAS_ITEM_TEXTURE_FILTER_NEAREST  # for a project without it
	pixel_scale(self, ART_HEIGHT)
	theme = kit_theme()
	var margin := MarginContainer.new()
	margin.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	for side in ["left", "top", "right", "bottom"]:
		margin.add_theme_constant_override("margin_" + side, 4)
	add_child(margin)
	var column := VBoxContainer.new()
	column.add_theme_constant_override("separation", 4)
	margin.add_child(column)
	var top := row(column, 3)
	label(top, "PIXEL UI ICONS", &"Title")
	label(top, "%d icons, 16x16" % Icons.names().size())
	top.add_child(_spacer())
	var views := ButtonGroup.new()
	for pair in [["browse", "Browse"], ["game", "In a game"]]:
		var b := Button.new()
		b.text = pair[1]
		b.toggle_mode = true
		b.button_group = views
		b.button_pressed = pair[0] == view
		b.toggled.connect(func(on: bool) -> void: if on: _show_view(pair[0]))
		top.add_child(b)
	pages["browse"] = _browse(column)
	pages["game"] = _game(column)
	if _missing(pages["game"]):  # a sampler: its game would be half empty
		views.get_buttons()[1].hide()
	if not selected in Icons.names():
		selected = Icons.names()[0]
	_fill()
	_show(selected)
	_show_view(view)


func _missing(page: Control) -> bool:
	for a in page.find_children("*", "TextureRect", true, false):
		if (a as TextureRect).texture == null:
			return true
	return false


func _spacer() -> Control:
	var c := Control.new()
	c.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	return c


func _show_view(which: String) -> void:
	view = which
	for k in pages:
		pages[k].visible = k == which


func _browse(parent: Control) -> Control:
	var page := HBoxContainer.new()
	page.add_theme_constant_override("separation", 4)
	page.size_flags_vertical = Control.SIZE_EXPAND_FILL
	parent.add_child(page)

	var cats := VBoxContainer.new()
	cats.add_theme_constant_override("separation", 1)
	cats.custom_minimum_size.x = 84
	page.add_child(cats)
	var group := ButtonGroup.new()
	for c: String in [""] + Icons.CATEGORIES.keys():
		var n := Icons.names(c).size()
		if n == 0:
			continue
		var b := Button.new()
		b.text = "%s %d" % ["All" if c == "" else c.capitalize(), n]
		b.alignment = HORIZONTAL_ALIGNMENT_LEFT
		b.toggle_mode = true
		b.button_group = group
		b.button_pressed = c == ""
		b.toggled.connect(func(on: bool) -> void:
			if on:
				category = c
				_fill())
		cats.add_child(b)

	var middle := VBoxContainer.new()
	middle.add_theme_constant_override("separation", 3)
	middle.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	page.add_child(middle)
	search = LineEdit.new()
	search.placeholder_text = "Search: sword, coin, heart..."
	search.text_changed.connect(func(_t: String) -> void: _fill())
	middle.add_child(search)
	var scroll := ScrollContainer.new()
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	middle.add_child(scroll)
	grid = GridContainer.new()
	grid.columns = 11
	grid.add_theme_constant_override("h_separation", 1)
	grid.add_theme_constant_override("v_separation", 1)
	scroll.add_child(grid)

	var right := PanelContainer.new()
	right.custom_minimum_size.x = 108
	page.add_child(right)
	var info := VBoxContainer.new()
	info.add_theme_constant_override("separation", 4)
	right.add_child(info)
	var big := PanelContainer.new()
	big.theme_type_variation = &"SlotPanel"
	big.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	info.add_child(big)
	preview = art(selected, 4)
	big.add_child(preview)
	name_label = label(info, "", &"Title")
	path_label = label(info, "")
	path_label.autowrap_mode = TextServer.AUTOWRAP_ARBITRARY
	path_label.custom_minimum_size.x = 98
	path_label.modulate = LIGHT
	var scales := row(info, 4)
	scales.alignment = BoxContainer.ALIGNMENT_CENTER
	for k in [1, 2, 3]:
		var a := art(selected, k)
		a.size_flags_vertical = Control.SIZE_SHRINK_END
		scales.add_child(a)
		sizes.append(a)
	label(info, "1x, 2x and 3x").horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	return page


## The grid: the chosen category's icons whose names hold the search.
func _fill() -> void:
	for c in grid.get_children():
		c.queue_free()
	var query := search.text.strip_edges().to_lower().replace(" ", "_")
	for n in Icons.names(category):
		if query != "" and not query in n:
			continue
		var b := Button.new()
		b.theme_type_variation = &"Slot"
		b.icon = Icons.texture(n)
		b.toggle_mode = true
		b.button_group = picks
		b.button_pressed = n == selected
		b.tooltip_text = n
		b.mouse_entered.connect(_show.bind(n))
		b.mouse_exited.connect(func() -> void: _show(selected))
		b.pressed.connect(func() -> void: selected = n)
		grid.add_child(b)


func _show(n: String) -> void:
	var tex := Icons.texture(n)
	preview.texture = tex
	for a in sizes:
		a.texture = tex
	name_label.text = n
	path_label.text = "icons/%s/%s.png" % [Icons.category(n), n]


func _game(parent: Control) -> Control:
	var page := Control.new()
	page.size_flags_vertical = Control.SIZE_EXPAND_FILL
	parent.add_child(page)

	var hearts := row(page, 0)
	for n in ["heart", "heart", "heart", "heart_half", "heart_empty"]:
		hearts.add_child(art(n))
	var effects := row(page, 3)
	effects.position = Vector2(0, 18)
	for pair in [["poison", "12s"], ["haste", "30s"], ["blessed", "5s"], ["freeze", "3s"]]:
		effects.add_child(art(pair[0]))
		label(effects, pair[1])
	var money := row(page, 2)
	money.position = Vector2(300, 0)
	for pair in [["coin", "1250"], ["gem_red", "12"], ["key", "3"]]:
		money.add_child(art(pair[0]))
		label(money, pair[1])

	var bag := window(page, "INVENTORY", Vector2(0, 38), 196)
	var body := row(bag, 6)
	var worn := GridContainer.new()
	worn.columns = 2
	worn.add_theme_constant_override("h_separation", 1)
	worn.add_theme_constant_override("v_separation", 1)
	body.add_child(worn)
	for n in ["helmet", "amulet", "chestplate", "cape", "gloves", "ring", "boots", "belt"]:
		slot(worn, n)
	var items := GridContainer.new()
	items.columns = 6
	items.add_theme_constant_override("h_separation", 1)
	items.add_theme_constant_override("v_separation", 1)
	body.add_child(items)
	for pair in [["potion", 3], ["potion_blue", 2], ["apple", 5], ["bread", 2], ["bomb", 4], ["scroll", 1],
			["ore", 7], ["log", 12], ["herb", 3], ["bone", 2], ["gem", 1], ["crystal", 1],
			["pickaxe", 1], ["fishing_rod", 1], ["torch", 6], ["map", 1], ["key_silver", 1], ["", 0]]:
		slot(items, pair[0], pair[1])
	var stats := row(bag, 4)
	for pair in [["attack", "24"], ["shielded", "18"], ["magic", "9"], ["luck", "3"]]:
		stats.add_child(art(pair[0]))
		label(stats, pair[1])

	var quests := window(page, "QUESTS", Vector2(204, 38), 214)
	for q in [["quest", "Gather herbs", "herb", "3/5"], ["skull", "Clear the old crypt", "", "0/1"],
			["chest", "Find the lost key", "key", ""]]:
		var r := row(quests, 3)
		r.add_child(art(q[0]))
		var l := label(r, q[1])
		l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		if q[2] != "":
			r.add_child(art(q[2]))
		label(r, q[3])
	var reward := row(quests, 3)
	label(reward, "Reward:")
	for pair in [["coin", "50"], ["xp", "120"], ["potion_purple", "1"]]:
		reward.add_child(art(pair[0]))
		label(reward, pair[1])

	var shop := window(page, "SHOP", Vector2(204, 154), 214)
	var wares := row(shop, 4)
	for pair in [["sword_gold", "120"], ["helmet_gold", "90"], ["ring", "60"]]:
		slot(wares, pair[0])
		wares.add_child(art("coin"))
		label(wares, pair[1])

	var menu := row(page, 1)
	menu.position = Vector2(150, 0)
	for n in ["gear", "save", "map", "backpack", "trophy"]:
		var b := Button.new()
		b.theme_type_variation = &"Slot"
		b.icon = Icons.texture(n)
		b.tooltip_text = n
		menu.add_child(b)

	var bar := row(page, 1)
	bar.position = Vector2(12, 176)
	for i in 8:
		var key := VBoxContainer.new()
		key.add_theme_constant_override("separation", 0)
		bar.add_child(key)
		label(key, str(i + 1), &"Title").horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		slot(key, ["sword_gold", "bow", "shield", "potion", "potion_blue", "bomb", "torch", "spellbook"][i])
	return page
