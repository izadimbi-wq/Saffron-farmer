extends Node3D

# First Godot milestone: a lightweight, procedural blockout of the dry Radkan
# countryside. Detailed assets, vehicle driving and touch controls come later.

func _ready() -> void:
	_build_environment()
	_build_ground()
	_build_village_road()
	_build_dirt_track()
	_build_water_channel()
	_build_farm_plot()
	_build_camera_and_light()


func _material(color: Color, roughness: float = 1.0) -> StandardMaterial3D:
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.roughness = roughness
	return material


func _box(parent: Node3D, size: Vector3, position: Vector3, material: Material) -> MeshInstance3D:
	var mesh_instance := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = size
	mesh_instance.mesh = mesh
	mesh_instance.position = position
	mesh_instance.material_override = material
	parent.add_child(mesh_instance)
	return mesh_instance


func _build_environment() -> void:
	var world := WorldEnvironment.new()
	var environment := Environment.new()
	environment.background_mode = Environment.BG_SKY
	environment.sky = Sky.new()
	environment.sky.sky_material = ProceduralSkyMaterial.new()
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_SKY
	environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	world.environment = environment
	add_child(world)


func _build_ground() -> void:
	var ground_material := _material(Color(0.48, 0.37, 0.25))
	_box(self, Vector3(260, 1, 260), Vector3(0, -0.55, 0), ground_material)


func _build_village_road() -> void:
	var asphalt := _material(Color(0.12, 0.13, 0.14))
	_box(self, Vector3(12, 0.12, 100), Vector3(0, 0.03, -72), asphalt)
	# Small roadside shop shells; later milestones replace these with authored assets.
	var plaster := _material(Color(0.68, 0.56, 0.42))
	for side in [-1.0, 1.0]:
		for index in range(4):
			var z := -112.0 + float(index) * 22.0
			_box(self, Vector3(9, 5, 11), Vector3(side * 13.0, 2.5, z), plaster)


func _build_dirt_track() -> void:
	var dirt := _material(Color(0.38, 0.28, 0.19))
	_box(self, Vector3(7, 0.08, 105), Vector3(0, 0.02, 30), dirt)


func _build_water_channel() -> void:
	# Open irrigation channel beside the southern dirt road, not a pipe.
	var bank := _material(Color(0.34, 0.27, 0.19))
	var water := _material(Color(0.12, 0.35, 0.43), 0.25)
	_box(self, Vector3(2.2, 0.35, 105), Vector3(5.4, 0.05, 30), bank)
	_box(self, Vector3(1.25, 0.12, 105), Vector3(5.4, 0.22, 30), water)
	# Small entry bridge over the channel.
	var concrete := _material(Color(0.53, 0.51, 0.46))
	_box(self, Vector3(5.5, 0.35, 4.5), Vector3(1.9, 0.48, 3), concrete)


func _build_farm_plot() -> void:
	var soil := _material(Color(0.30, 0.22, 0.14))
	_box(self, Vector3(78, 0.16, 78), Vector3(-38, 0.08, 62), soil)
	var saffron := _material(Color(0.30, 0.40, 0.19))
	for row in range(11):
		for col in range(15):
			var x := -72.0 + float(col) * 4.5
			var z := 30.0 + float(row) * 6.0
			_box(self, Vector3(2.6, 0.12, 0.45), Vector3(x, 0.22, z), saffron)
	# Storage pool footprint, fence line and small worker room blockout.
	var pool_edge := _material(Color(0.48, 0.58, 0.60))
	var pool_water := _material(Color(0.08, 0.29, 0.38), 0.2)
	_box(self, Vector3(20, 0.35, 50), Vector3(-80, 0.15, 66), pool_edge)
	_box(self, Vector3(18.5, 0.12, 48.5), Vector3(-80, 0.36, 66), pool_water)
	var room := _material(Color(0.24, 0.22, 0.19))
	_box(self, Vector3(10, 3.2, 4), Vector3(-91, 1.8, 35), room)


func _build_camera_and_light() -> void:
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -32, 0)
	sun.light_energy = 1.15
	add_child(sun)
	var camera := Camera3D.new()
	camera.position = Vector3(88, 82, 118)
	camera.look_at(Vector3(-28, 0, 22), Vector3.UP)
	camera.fov = 52
	add_child(camera)
