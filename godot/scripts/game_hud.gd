extends CanvasLayer

var label: Label

func _ready() -> void:
	label = Label.new()
	label.position = Vector2(24, 20)
	label.add_theme_font_size_override("font_size", 20)
	label.add_theme_color_override("font_color", Color(1.0, 0.94, 0.78))
	label.add_theme_color_override("font_shadow_color", Color(0.08, 0.07, 0.05, 0.9))
	label.add_theme_constant_override("shadow_offset_x", 2)
	label.add_theme_constant_override("shadow_offset_y", 2)
	add_child(label)
	if OS.has_feature("android") or OS.has_feature("ios"):
		_create_touch_controls()
	_update_hud()

func _process(_delta: float) -> void:
	_update_hud()

func _unhandled_key_input(event: InputEvent) -> void:
	if event is InputEventKey and event.pressed and not event.echo:
		if event.keycode == KEY_H:
			GameState.register_harvest()
			_update_hud()
		elif event.keycode == KEY_I:
			if get_tree().current_scene.scene_file_path != "res://scenes/worker_room_interior.tscn":
				get_tree().change_scene_to_file("res://scenes/worker_room_interior.tscn")
		elif event.keycode == KEY_ESCAPE:
			if get_tree().current_scene.scene_file_path != "res://scenes/main.tscn":
				get_tree().change_scene_to_file("res://scenes/main.tscn")

func _update_hud() -> void:
	if label == null:
		return
	var day_number := int(floor(GameState.game_minutes / (24.0 * 60.0))) + 1
	var minute_of_day := int(floor(fmod(GameState.game_minutes, 24.0 * 60.0)))
	var hour := int(minute_of_day / 60)
	var minute := minute_of_day % 60
	var water_day := day_number % 9 == 0
	var water_open := water_day and minute_of_day < 120
	var water_text := "نوبت آب: فعال" if water_open else ("نوبت آب امروز پایان یافت" if water_day else "امروز نوبت آب نیست")
	label.text = "روز %d   %02d:%02d\n%s\nآب استخر: %.1f مترمکعب   |   برداشت ثبت‌شده: %d گل   |   H: ثبت برداشت   |   E: سوار/پیاده   |   C: تغییر دوربین   |   WASD: حرکت/رانندگی" % [day_number, hour, minute, water_text, GameState.pool_water_volume_m3, GameState.harvested_flowers]

func _create_touch_controls() -> void:
	_add_hold_button("◀", "left", 24, -174, false)
	_add_hold_button("▶", "right", 112, -174, false)
	_add_hold_button("▲", "forward", 68, -262, false)
	_add_hold_button("▼", "reverse", 68, -86, false)
	_add_action_button("سوار", "vehicle", -196, -98)
	_add_action_button("دوربین", "camera", -104, -98)

func _add_hold_button(caption: String, action: String, x: float, y: float, right_side: bool) -> void:
	var button := Button.new()
	button.text = caption
	button.custom_minimum_size = Vector2(78, 78)
	button.focus_mode = Control.FOCUS_NONE
	button.modulate = Color(1, 1, 1, 0.78)
	button.anchor_top = 1.0
	button.anchor_bottom = 1.0
	if right_side:
		button.anchor_left = 1.0
		button.anchor_right = 1.0
		button.offset_left = x - 78
		button.offset_right = x
	else:
		button.anchor_left = 0.0
		button.anchor_right = 0.0
		button.offset_left = x
		button.offset_right = x + 78
	button.offset_top = y
	button.offset_bottom = y + 78
	button.button_down.connect(_set_touch_action.bind(action, true))
	button.button_up.connect(_set_touch_action.bind(action, false))
	add_child(button)

func _add_action_button(caption: String, action: String, x: float, y: float) -> void:
	var button := Button.new()
	button.text = caption
	button.custom_minimum_size = Vector2(82, 72)
	button.focus_mode = Control.FOCUS_NONE
	button.modulate = Color(1, 1, 1, 0.82)
	button.anchor_left = 1.0
	button.anchor_right = 1.0
	button.anchor_top = 1.0
	button.anchor_bottom = 1.0
	button.offset_left = x - 82
	button.offset_right = x
	button.offset_top = y
	button.offset_bottom = y + 72
	if action == "vehicle":
		button.pressed.connect(_toggle_vehicle)
	else:
		button.pressed.connect(_toggle_vehicle_camera)
	add_child(button)

func _set_touch_action(action: String, pressed: bool) -> void:
	match action:
		"forward":
			GameState.touch_forward = pressed
			GameState.touch_walk_forward = pressed
		"reverse":
			GameState.touch_reverse = pressed
			GameState.touch_walk_reverse = pressed
		"left":
			GameState.touch_left = pressed
			GameState.touch_walk_left = pressed
		"right":
			GameState.touch_right = pressed
			GameState.touch_walk_right = pressed

func _toggle_vehicle() -> void:
	var vehicle := get_tree().current_scene.get_node_or_null("MVM_X22_Pro_IE_Player_Vehicle")
	if vehicle != null:
		vehicle.toggle_driving()

func _toggle_vehicle_camera() -> void:
	var vehicle := get_tree().current_scene.get_node_or_null("MVM_X22_Pro_IE_Player_Vehicle")
	if vehicle != null:
		vehicle.toggle_camera()
