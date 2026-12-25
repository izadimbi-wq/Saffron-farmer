extends Node3D

var plaster := _material(Color(0.63, 0.48, 0.31))
var mud := _material(Color(0.48, 0.34, 0.22))
var floor_mat := _material(Color(0.55, 0.43, 0.31))
var wood := _material(Color(0.28, 0.16, 0.08))
var dark := _material(Color(0.12, 0.12, 0.11))
var metal := _material(Color(0.38, 0.41, 0.41))
var glass := _material(Color(0.12, 0.32, 0.38), 0.2)
var cream := _material(Color(0.82, 0.72, 0.55))

func _ready() -> void:
	_build_room()
	_build_furniture()
	_build_lighting()

func _material(color: Color, roughness: float = 1.0) -> StandardMaterial3D:
	var m := StandardMaterial3D.new()
	m.albedo_color = color
	m.roughness = roughness
	return m

func _box(size: Vector3, pos: Vector3, mat: Material, label: String) -> void:
	var node := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = size
	node.mesh = mesh
	node.position = pos
	node.material_override = mat
	node.name = label
	add_child(node)

func _build_room() -> void:
	# 10 x 4 m service room, split into entrance corridor, WC, store and main room.
	_box(Vector3(10, 0.18, 4), Vector3(0, -0.1, 0), floor_mat, "Earthen_Floor")
	_box(Vector3(10, 0.25, 4), Vector3(0, 3.25, 0), dark, "Bitumen_Roof")
	_box(Vector3(10, 3.2, 0.18), Vector3(0, 1.5, -2), plaster, "North_Wall")
	_box(Vector3(10, 3.2, 0.18), Vector3(0, 1.5, 2), plaster, "South_Wall")
	_box(Vector3(0.18, 3.2, 4), Vector3(-5, 1.5, 0), plaster, "West_Wall")
	# East entrance wall is split around a one-metre metal door.
	_box(Vector3(0.18, 3.2, 1.45), Vector3(5, 1.5, -1.27), plaster, "East_Wall_North")
	_box(Vector3(0.18, 3.2, 1.45), Vector3(5, 1.5, 1.27), plaster, "East_Wall_South")
	_box(Vector3(0.18, 1.2, 1.1), Vector3(5, 2.55, 0), plaster, "Door_Upper_Wall")
	_box(Vector3(0.12, 2.0, 1.0), Vector3(5, 1.0, 0), metal, "Metal_Entry_Door")
	_box(Vector3(0.10, 0.72, 0.9), Vector3(4.92, 2.34, 0), glass, "Door_Glass")
	_box(Vector3(0.1, 0.12, 0.1), Vector3(4.82, 1.0, 0.38), cream, "Door_Handle")
	# Interior partitions: wet room and store sit on the right of the entrance corridor.
	_box(Vector3(0.12, 2.8, 1.65), Vector3(3.55, 1.35, -1.12), mud, "WC_Partition")
	_box(Vector3(0.12, 2.8, 1.85), Vector3(1.45, 1.35, -1.02), mud, "Store_Partition")
	_box(Vector3(2.15, 2.8, 0.12), Vector3(2.5, 1.35, -1.88), mud, "WC_Back_Wall")
	_box(Vector3(2.15, 2.8, 0.12), Vector3(2.5, 1.35, -0.1), mud, "Store_Back_Wall")
	# South-facing window toward the pool.
	_box(Vector3(2.0, 1.55, 0.08), Vector3(-1.2, 2.0, 1.91), glass, "Pool_View_Window")
	_box(Vector3(2.12, 0.10, 0.12), Vector3(-1.2, 2.82, 1.88), wood, "Window_Lintel")
	_box(Vector3(0.10, 1.65, 0.12), Vector3(-2.25, 2.0, 1.88), wood, "Window_Frame_Left")
	_box(Vector3(0.10, 1.65, 0.12), Vector3(-0.15, 2.0, 1.88), wood, "Window_Frame_Right")

func _build_furniture() -> void:
	# Main room: earthen bench, kitchenette, sink and wood-burning stove.
	_box(Vector3(2.2, 0.42, 0.65), Vector3(-2.5, 0.35, -0.9), mud, "Earthen_Bench")
	_box(Vector3(1.9, 0.72, 0.48), Vector3(-1.2, 0.55, -1.55), wood, "Kitchen_Counter")
	_box(Vector3(0.58, 0.12, 0.42), Vector3(-1.2, 0.96, -1.55), metal, "Kitchen_Sink")
	_box(Vector3(0.08, 0.55, 0.08), Vector3(-1.2, 1.22, -1.55), metal, "Sink_Faucet")
	_box(Vector3(1.8, 0.12, 0.5), Vector3(-1.2, 1.25, -1.55), wood, "Kitchen_Upper_Shelf")
	_box(Vector3(0.8, 0.9, 0.72), Vector3(-3.85, 0.55, -1.3), dark, "Wood_Burning_Stove")
	_box(Vector3(0.22, 1.6, 0.22), Vector3(-3.85, 1.72, -1.3), metal, "Stove_Flue")
	_box(Vector3(0.52, 0.08, 0.45), Vector3(-3.85, 1.02, -1.3), metal, "Stove_Hot_Plate")
	# WC fixtures and a compact storage shelf.
	_box(Vector3(0.55, 0.42, 0.72), Vector3(4.15, 0.22, -1.25), cream, "Toilet_Base")
	_box(Vector3(0.55, 0.16, 0.72), Vector3(4.15, 0.5, -1.25), cream, "Toilet_Seat")
	_box(Vector3(0.65, 0.72, 0.5), Vector3(2.35, 0.38, -1.25), wood, "Storage_Shelf")
	for y in [0.35, 0.65]:
		_box(Vector3(0.68, 0.05, 0.52), Vector3(2.35, y, -1.25), cream, "Storage_Shelf_Board")
	# Rug and low table create a lived-in rural interior.
	_box(Vector3(2.0, 0.035, 1.25), Vector3(-2.5, 0.02, 0.55), red_mat(), "Woven_Rug")
	_box(Vector3(0.9, 0.35, 0.65), Vector3(-2.5, 0.22, 0.55), wood, "Low_Table")

func red_mat() -> StandardMaterial3D:
	return _material(Color(0.42, 0.16, 0.12))

func _build_lighting() -> void:
	var light := OmniLight3D.new()
	light.position = Vector3(0, 2.8, 0)
	light.light_energy = 1.2
	light.omni_range = 12
	add_child(light)
	var camera := Camera3D.new()
	camera.position = Vector3(9.0, 7.0, 10.5)
	camera.look_at(Vector3(0, 1.1, 0), Vector3.UP)
	camera.fov = 58
	camera.current = true
	add_child(camera)
