extends Node

# Persistent gameplay clock and counters shared by every scene.
var game_minutes: float = 6.0 * 60.0
var harvested_flowers: int = 0

func _process(delta: float) -> void:
	game_minutes += delta

func register_harvest(amount: int = 1) -> void:
	harvested_flowers = maxi(0, harvested_flowers + amount)
