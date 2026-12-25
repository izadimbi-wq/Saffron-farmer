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
	label.text = "روز %d   %02d:%02d\\n%s\\nآب استخر: %.1f مترمکعب   |   برداشت ثبت‌شده: %d گل   |   H: ثبت برداشت   |   E: سوار/پیاده   |   C: تغییر دوربین   |   WASD: رانندگی" % [day_number, hour, minute, water_text, GameState.pool_water_volume_m3, GameState.harvested_flowers]
