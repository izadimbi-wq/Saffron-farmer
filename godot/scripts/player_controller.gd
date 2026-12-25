extends CharacterBody3D

@export var walk_speed: float = 4.2
@export var acceleration: float = 14.0
@export var gravity: float = 18.0

@onready var player_camera: Camera3D = $Player_Camera

func _ready() -> void:
	player_camera.current = true

func _physics_process(delta: float) -> void:
	if GameState.vehicle_mode:
		velocity = Vector3.ZERO
		return
	var input_dir := Vector2.ZERO
	if Input.is_key_pressed(KEY_W) or Input.is_key_pressed(KEY_UP) or GameState.touch_walk_forward:
		input_dir.y += 1.0
	if Input.is_key_pressed(KEY_S) or Input.is_key_pressed(KEY_DOWN) or GameState.touch_walk_reverse:
		input_dir.y -= 1.0
	if Input.is_key_pressed(KEY_A) or Input.is_key_pressed(KEY_LEFT) or GameState.touch_walk_left:
		input_dir.x -= 1.0
	if Input.is_key_pressed(KEY_D) or Input.is_key_pressed(KEY_RIGHT) or GameState.touch_walk_right:
		input_dir.x += 1.0
	input_dir = input_dir.normalized()
	var direction := Vector3(input_dir.x, 0.0, input_dir.y)
	velocity.x = move_toward(velocity.x, direction.x * walk_speed, acceleration * delta)
	velocity.z = move_toward(velocity.z, direction.z * walk_speed, acceleration * delta)
	if not is_on_floor():
		velocity.y -= gravity * delta
	else:
		velocity.y = 0.0
	if direction.length() > 0.05:
		look_at(global_position + direction, Vector3.UP)
	move_and_slide()
