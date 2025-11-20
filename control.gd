extends Control

@export var black_chance := 100
@export var base_size := Vector2i(640, 400)
@export var new_scale := Vector2i(3, 3)

func _ready() -> void:
	var new_size := base_size * new_scale
	var mainWindow := get_window()
	mainWindow.size = new_size
	$TextureRect.size = new_size
	
	var canvas := Image.create_empty(base_size.x, base_size.y, false, Image.FORMAT_RGB8)
	canvas.fill(Color.BLACK)
	
	var color_selection = [Color(230.0/255.0, 251.0/255.0, 255.0/255.0), 
	Color(255.0/255.0, 254.0/255.0, 230.0/255.0), Color(255.0/255.0, 230.0/255.0, 252.0/255.0), 
	Color.WHITE, Color(230.0/255.0, 230.0/255.0, 230.0/255.0)]
	
	for x in range(canvas.get_size().x):
		for y in range(canvas.get_size().y):
			if (randi_range(0, 100000) < black_chance):
				canvas.set_pixel(x, y, color_selection.pick_random())
	var texture := TextureRect.new()
	texture.texture = ImageTexture.create_from_image(canvas)
	$SubViewport/Control.add_child(texture)
	canvas.save_png("C:/Users/usuario/Documents/GlobalAssets/Space.png")
