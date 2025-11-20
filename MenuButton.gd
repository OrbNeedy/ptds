extends TextureButton

@export var ignore_focus := false
@export var focused := false
@export var auto_darken := true

func _ready() -> void:
	focus_entered.connect(on_focus_entered)
	focus_exited.connect(on_focus_exited)
	visibility_changed.connect(on_visibility_changed)
	
	if (!ignore_focus):
		if (focused && visible):
			grab_focus()
		else:
			release_focus()

func on_visibility_changed():
	if (!ignore_focus):
		if (focused && visible):
			grab_focus()
		else:
			release_focus()

func on_focus_entered():
	if (auto_darken && visible):
		self_modulate = Color(1, 1, 1)

func on_focus_exited():
	if (auto_darken):
		self_modulate = Color(0.5, 0.5, 0.5)
