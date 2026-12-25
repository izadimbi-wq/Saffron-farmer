extends Node

signal water_level_changed(level_m: float)

const POOL_AREA_M2: float = 20.0 * 50.0
const POOL_MAX_DEPTH_M: float = 6.0
# Approximate 90 mm equivalent share at 2 m/s; 12.7 litres per second.
const WATER_FLOW_M3_PER_SECOND: float = 0.0127

var game_minutes: float = 6.0 * 60.0
var harvested_flowers: int = 0
var pool_water_volume_m3: float = 0.0
var touch_forward := false
var touch_reverse := false
var touch_left := false
var touch_right := false
var touch_walk_forward := false
var touch_walk_reverse := false
var touch_walk_left := false
var touch_walk_right := false
var vehicle_mode := false
var _save_clock: float = 0.0

func _ready() -> void:
	_load_game()

func _process(delta: float) -> void:
	var previous_day := int(floor(game_minutes / 1440.0)) + 1
	var previous_minute := int(floor(fmod(game_minutes, 1440.0)))
	game_minutes += delta
	var day_number := int(floor(game_minutes / 1440.0)) + 1
	var minute_of_day := int(floor(fmod(game_minutes, 1440.0)))
	var water_active := day_number % 9 == 0 and minute_of_day < 120
	if water_active and pool_water_volume_m3 < POOL_AREA_M2 * POOL_MAX_DEPTH_M:
		var added_volume := WATER_FLOW_M3_PER_SECOND * 60.0 * delta
		pool_water_volume_m3 = minf(POOL_AREA_M2 * POOL_MAX_DEPTH_M, pool_water_volume_m3 + added_volume)
		water_level_changed.emit(pool_water_volume_m3 / POOL_AREA_M2)
	_save_clock += delta
	if _save_clock >= 10.0:
		_save_clock = 0.0
		_save_game()
	if day_number != previous_day or minute_of_day < previous_minute:
		_save_game()

func register_harvest(amount: int = 1) -> void:
	harvested_flowers = maxi(0, harvested_flowers + amount)
	_save_game()

func _save_game() -> void:
	var config := ConfigFile.new()
	config.set_value("game", "game_minutes", game_minutes)
	config.set_value("game", "harvested_flowers", harvested_flowers)
	config.set_value("game", "pool_water_volume_m3", pool_water_volume_m3)
	config.save("user://saffron_farmer_save.cfg")

func _load_game() -> void:
	var config := ConfigFile.new()
	if config.load("user://saffron_farmer_save.cfg") != OK:
		return
	game_minutes = float(config.get_value("game", "game_minutes", game_minutes))
	harvested_flowers = int(config.get_value("game", "harvested_flowers", 0))
	pool_water_volume_m3 = float(config.get_value("game", "pool_water_volume_m3", 0.0))
	water_level_changed.emit(pool_water_volume_m3 / POOL_AREA_M2)

func _notification(what: int) -> void:
	if what == NOTIFICATION_WM_CLOSE_REQUEST or what == NOTIFICATION_PREDELETE:
		_save_game()
