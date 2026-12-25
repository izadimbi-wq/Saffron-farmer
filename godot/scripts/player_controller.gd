extends CharacterBody3D

@export var walk_speed: float = 4.2
@export var acceleration: float = 14.0
@export var gravity: float = 18.0
@export var camera_sensitivity: float = 0.008
@export var camera_distance: float = 6.8
@export var camera_height: float = 3.4

var camera_yaw: float = 0.0
var camera_pitch: float = -0.22
var _dragging_camera := false

@onready var player_camera: Camera3D = $Player_Camera

func _ready() -> void:
	player_camera.current = true
	_update_camera()

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventScreenTouch:
		_dragging_camera = event.pressed
	elif event is InputEventScreenDrag and _dragging_camera:
		_rotate_camera(event.relative)
	elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		_dragging_camera = event.pressed
	elif event is InputEventMouseMotion and _dragging_camera:
		_rotate_camera(event.relative)

func _rotate_camera(relative: Vector2) -> void:
	camera_yaw -= relative.x * camera_sensitivity
	camera_pitch = clampf(camera_pitch - relative.y * camera_sensitivity, -0.75, 0.25)
	_update_camera()

func _update_camera() -> void:
	var offset := Vector3(sin(camera_yaw) * camera_distance, camera_height, -cos(camera_yaw) * camera_distance)
	player_camera.position = offset
	player_camera.look_at(Vector3(0, 1.35, 0), Vector3.UP)
	player_camera.rotate_object_local(Vector3.RIGHT, camera_pitch)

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
	_update_camera()
