extends CharacterBody3D

@export var forward_speed: float = 13.0
@export var reverse_speed: float = 5.0
@export var acceleration: float = 8.0
@export var steering_rate: float = 1.45

var driving_enabled := false
var camera_mode := 0 # 0: chase, 1: cabin
var current_speed := 0.0
@export var camera_sensitivity: float = 0.008
var camera_yaw: float = 0.0
var camera_pitch: float = -0.18
var _dragging_camera := false
@onready var chase_camera: Camera3D = $Chase_Camera
@onready var cabin_camera: Camera3D = $Cabin_Camera

func _ready() -> void:
	chase_camera.current = false
	cabin_camera.current = false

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
	camera_pitch = clampf(camera_pitch - relative.y * camera_sensitivity, -0.65, 0.18)
	_update_vehicle_camera()

func _update_vehicle_camera() -> void:
	if camera_mode == 0:
		var distance := 8.5
		chase_camera.position = Vector3(sin(camera_yaw) * distance, 4.0 + camera_pitch * 2.0, cos(camera_yaw) * distance)
		chase_camera.look_at(Vector3(0, 1.2, 0), Vector3.UP)
	else:
		cabin_camera.rotation = Vector3(camera_pitch, camera_yaw, 0.0)

func _unhandled_key_input(event: InputEvent) -> void:
	if event is InputEventKey and event.pressed and not event.echo:
		if event.keycode == KEY_E:
			toggle_driving()
		elif event.keycode == KEY_C:
			toggle_camera()

func toggle_driving() -> void:
	driving_enabled = not driving_enabled
	GameState.vehicle_mode = driving_enabled
	if driving_enabled:
		_set_camera()
	else:
		chase_camera.current = false
		cabin_camera.current = false
		get_tree().current_scene.get_node("Player/Player_Camera").current = true

func toggle_camera() -> void:
	if not driving_enabled:
		return
	camera_mode = 1 - camera_mode
	_set_camera()

func _physics_process(delta: float) -> void:
	if not driving_enabled:
		velocity = Vector3.ZERO
		return
	var throttle := 0.0
	if Input.is_key_pressed(KEY_W) or Input.is_key_pressed(KEY_UP) or GameState.touch_forward:
		throttle += 1.0
	if Input.is_key_pressed(KEY_S) or Input.is_key_pressed(KEY_DOWN) or GameState.touch_reverse:
		throttle -= 1.0
	var target_speed := forward_speed if throttle > 0.0 else -reverse_speed
	if is_zero_approx(throttle):
		target_speed = 0.0
	current_speed = move_toward(current_speed, target_speed * absf(throttle), acceleration * delta)
	var steer := 0.0
	if Input.is_key_pressed(KEY_A) or Input.is_key_pressed(KEY_LEFT) or GameState.touch_left:
		steer += 1.0
	if Input.is_key_pressed(KEY_D) or Input.is_key_pressed(KEY_RIGHT) or GameState.touch_right:
		steer -= 1.0
	if absf(current_speed) > 0.15:
		rotate_y(steer * steering_rate * delta * signf(current_speed))
	velocity = -global_transform.basis.z * current_speed
	move_and_slide()

func _set_camera() -> void:
	_update_vehicle_camera()
	chase_camera.current = camera_mode == 0
	cabin_camera.current = camera_mode == 1
