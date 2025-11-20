extends Area2D

signal player_hit(miss:bool, area_rid:RID)

var power = 0
var speed = 300
var hits = 0
var areas_inside = 0
var iframes = 0

func _process(delta):
	if (iframes <= 0 && areas_inside > 0):
		hits += 1
		iframes = 90 # Vary depending on character
		player_hit.emit(true, null)
	
	var velocity = Vector2.ZERO
	if Input.is_action_pressed("right"):
		velocity.x += 1
	if Input.is_action_pressed("left"):
		velocity.x -= 1
	if Input.is_action_pressed("down"):
		velocity.y += 1
	if Input.is_action_pressed("up"):
		velocity.y -= 1

	if velocity.length() > 0:
		velocity = velocity.normalized() * speed * delta
	
	if Input.is_action_pressed("focus"):
		velocity *= 2.0 / 5.0
		get_node("Focus").visible = true
		get_node("OutsideFocus").visible = true
		get_node("OutsideFocus").rotation -= 0.03
	else:
		get_node("Focus").visible = false
		get_node("OutsideFocus").visible = false
	
	position += velocity


func _on_area_shape_entered(area_rid: RID, area: Area2D, area_shape_index: int, local_shape_index: int) -> void:
	var miss := false
	if (iframes <= 0):
		hits += 1
		iframes = 90 # Vary depending on character
		miss = true
	
	player_hit.emit(miss, area_rid)
	areas_inside += 1


func _on_area_shape_exited(area_rid: RID, area: Area2D, area_shape_index: int, local_shape_index: int) -> void:
	areas_inside -= 1
