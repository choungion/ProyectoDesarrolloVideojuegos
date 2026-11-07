extends RefCounted
## Pixel UI Icons: every icon's name by category, and its texture. Preload this script, or load
## the PNGs in icons/<category>/ yourself. Written by tools/pixel_icons.py.

const DIR := "res://addons/pixel_ui_icons/icons/"
const CATEGORIES := {
	"weapons": ["sword", "bow"],
	"equipment": ["shield", "helmet"],
	"consumables": ["apple", "potion"],
	"currency": ["coin", "gem", "key", "chest"],
	"resources": ["log"],
	"tools": ["pickaxe", "map"],
	"menu": ["gear", "check"],
	"stats": ["heart", "mana", "star"],
	"status": ["poison", "freeze"],
}


## The icon's 16x16 texture; null for a name not in the set.
static func texture(name: String) -> Texture2D:
	var c := category(name)
	return load(DIR + "%s/%s.png" % [c, name]) if c != "" else null


## The category holding `name`, or "".
static func category(name: String) -> String:
	for c: String in CATEGORIES:
		if name in CATEGORIES[c]:
			return c
	return ""


## Every name, or one category's.
static func names(of := "") -> Array[String]:
	var out: Array[String] = []
	for c: String in CATEGORIES:
		if of == "" or c == of:
			out.append_array(CATEGORIES[c])
	return out
