extends CanvasLayer

var game_minutes: float = 6.0 * 60.0
var harvested_flowers: int = 0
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

func _process(delta: float) -> void:
	game_minutes += delta
	_update_hud()

func _unhandled_key_input(event: InputEvent) -> void:
	if event is InputEventKey and event.pressed and not event.echo:
		if event.keycode == KEY_H:
			harvested_flowers += 1
			_update_hud()
		elif event.keycode == KEY_I:
			get_tree().change_scene_to_file("res://scenes/worker_room_interior.tscn")
		elif event.keycode == KEY_ESCAPE:
			get_tree().change_scene_to_file("res://scenes/main.tscn")

func _update_hud() -> void:
	if label == null:
		return
	var day_number := int(floor(game_minutes / (24.0 * 60.0))) + 1
	var minute_of_day := int(floor(fmod(game_minutes, 24.0 * 60.0)))
	var hour := int(minute_of_day / 60)
	var minute := minute_of_day % 60
	var water_day := day_number % 9 == 0
	var water_open := water_day and minute_of_day < 120
	var water_text := "نوبت آب: فعال" if water_open else ("امروز نوبت آب نیست" if not water_day else "نوبت آب امروز پایان یافت")
	label.text = "روز %d   %02d:%02d\n%s\nبرداشت آزمایشی: %d گل   |   H: ثبت برداشت" % [day_number, hour, minute, water_text, harvested_flowers]
