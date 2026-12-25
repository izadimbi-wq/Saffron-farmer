extends Node3D

# Radkan countryside visual milestone. Procedural low-poly scenery; authored
# models, animation, driving and gameplay systems are separate future milestones.

var mats: Dictionary = {}

func _ready() -> void:
	_create_materials()
	_build_environment()
	_build_ground()
	_build_village()
	_build_roadside_life()
	_build_dirt_road_and_channel()
	_build_farm()
	_build_farm_details()
	_build_camera_and_light()
	_build_player()
	GameState.water_level_changed.connect(_update_pool_water_level)
	_update_pool_water_level(GameState.pool_water_volume_m3 / 1000.0)

func _mat(key: String, color: Color, roughness: float = 1.0) -> void:
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.roughness = roughness
	mats[key] = material

func _create_materials() -> void:
	_mat("earth", Color(0.48, 0.37, 0.25))
	_mat("earth_dark", Color(0.30, 0.22, 0.15))
	_mat("asphalt", Color(0.105, 0.115, 0.12))
	_mat("road_edge", Color(0.63, 0.54, 0.40))
	_mat("plaster", Color(0.69, 0.57, 0.43))
	_mat("plaster_light", Color(0.79, 0.68, 0.53))
	_mat("roof", Color(0.32, 0.25, 0.19))
	_mat("dark", Color(0.10, 0.105, 0.10))
	_mat("glass", Color(0.13, 0.31, 0.36), 0.22)
	_mat("blue", Color(0.045, 0.28, 0.62))
	_mat("white", Color(0.83, 0.82, 0.75))
	_mat("red", Color(0.55, 0.12, 0.075))
	_mat("metal", Color(0.40, 0.43, 0.43))
	_mat("water", Color(0.045, 0.27, 0.34), 0.2)
	_mat("bank", Color(0.35, 0.27, 0.19))
	_mat("soil", Color(0.28, 0.19, 0.12))
	_mat("crop", Color(0.28, 0.39, 0.16))
	_mat("crop_light", Color(0.48, 0.49, 0.20))
	_mat("saffron_purple", Color(0.42, 0.16, 0.48))
	_mat("saffron_lilac", Color(0.68, 0.38, 0.67))
	_mat("saffron_yellow", Color(0.92, 0.67, 0.18))
	_mat("fence", Color(0.42, 0.39, 0.32))
	_mat("stone", Color(0.52, 0.50, 0.44))
	_mat("sheep", Color(0.78, 0.75, 0.66))
	_mat("wool_shadow", Color(0.61, 0.59, 0.53))
	_mat("wood", Color(0.30, 0.19, 0.10))
	_mat("gold", Color(0.78, 0.59, 0.20))
	_mat("mesh", Color(0.58, 0.60, 0.56))
	_mat("cement_dark", Color(0.24, 0.23, 0.20))
	_mat("fish", Color(0.66, 0.55, 0.32))

func _box(parent: Node3D, size: Vector3, pos: Vector3, material: Material, node_name: String = "Block") -> MeshInstance3D:
	var item := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = size
	item.mesh = mesh
	item.position = pos
	item.material_override = material
	item.name = node_name
	parent.add_child(item)
	return item

func _sphere(parent: Node3D, size: Vector3, pos: Vector3, material: Material, node_name: String = "RoundedDetail") -> MeshInstance3D:
	var item := MeshInstance3D.new()
	var mesh := SphereMesh.new()
	mesh.radius = 0.5
	mesh.height = 1.0
	item.mesh = mesh
	item.scale = size
	item.position = pos
	item.material_override = material
	item.name = node_name
	parent.add_child(item)
	return item

func _cylinder(parent: Node3D, radius: float, height: float, pos: Vector3, material: Material, node_name: String = "Column") -> MeshInstance3D:
	var item := MeshInstance3D.new()
	var mesh := CylinderMesh.new()
	mesh.top_radius = radius
	mesh.bottom_radius = radius
	mesh.height = height
	item.mesh = mesh
	item.position = pos
	item.material_override = material
	item.name = node_name
	parent.add_child(item)
	return item

func _build_environment() -> void:
	var world := WorldEnvironment.new()
	var environment := Environment.new()
	environment.background_mode = Environment.BG_SKY
	environment.sky = Sky.new()
	var sky_material := ProceduralSkyMaterial.new()
	sky_material.sky_top_color = Color(0.16, 0.34, 0.53)
	sky_material.sky_horizon_color = Color(0.78, 0.68, 0.52)
	sky_material.ground_bottom_color = Color(0.28, 0.24, 0.19)
	sky_material.ground_horizon_color = Color(0.62, 0.52, 0.39)
	environment.sky.sky_material = sky_material
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_SKY
	environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	world.environment = environment
	add_child(world)

func _build_ground() -> void:
	_box(self, Vector3(300, 1, 300), Vector3(0, -0.55, 0), mats["earth"], "Dry_Radkan_Ground")
	# Sparse dry scrub keeps the landscape arid rather than continuously green.
	for i in range(34):
		var x := float((i * 37) % 230) - 115.0
		var z := float((i * 53) % 220) - 105.0
		if absf(x) > 10.0 and not (x < -5.0 and z > 25.0 and z < 105.0):
			_sphere(self, Vector3(1.0, 0.32, 0.8), Vector3(x, 0.05, z), mats["earth_dark"], "Dry_Scrub")

func _build_village() -> void:
	# Main paved street through Radkan village.
	_box(self, Vector3(13, 0.14, 108), Vector3(0, 0.03, -73), mats["asphalt"], "Radkan_Asphalt_Street")
	_box(self, Vector3(18, 0.12, 108), Vector3(0, -0.015, -73), mats["road_edge"], "Street_Shoulder")
	_box(self, Vector3(13, 0.15, 108), Vector3(0, 0.08, -73), mats["asphalt"], "Street_Surface")
	# Narrow village sidewalks and low curbs separate shop fronts from the asphalt.
	for sidewalk_side: float in [-1.0, 1.0]:
		_box(self, Vector3(2.4, 0.16, 108), Vector3(sidewalk_side * 7.7, 0.12, -73), mats["stone"], "Village_Sidewalk")
		_box(self, Vector3(0.18, 0.22, 108), Vector3(sidewalk_side * 6.55, 0.15, -73), mats["white"], "Sidewalk_Curb")
	# Short broken center markings make the paved street read clearly at driving scale.
	for mark_index in range(12):
		var mark_z: float = -121.0 + float(mark_index) * 8.7
		_box(self, Vector3(0.16, 0.025, 3.8), Vector3(0, 0.17, mark_z), mats["white"], "Street_Center_Marking")
	for side: float in [-1.0, 1.0]:
		for i: int in range(4):
			var z: float = -116.0 + float(i) * 25.0
			var x: float = side * 14.5
			_box(self, Vector3(9.0, 5.2, 11.0), Vector3(x, 2.6, z), mats["plaster"], "Village_Shop")
			_box(self, Vector3(9.3, 0.45, 11.3), Vector3(x, 5.25, z), mats["roof"], "Shop_Roof")
			_box(self, Vector3(2.6, 2.3, 0.16), Vector3(x, 2.15, z + (1.0 if side > 0 else -1.0) * 5.58), mats["dark"], "Shop_Door")
			_box(self, Vector3(2.0, 1.5, 0.18), Vector3(x - side * 2.2, 3.0, z + (1.0 if side > 0 else -1.0) * 5.6), mats["glass"], "Shop_Window")
			_box(self, Vector3(3.2, 0.55, 0.28), Vector3(x, 4.35, z + (1.0 if side > 0 else -1.0) * 5.65), mats["blue"], "Shop_Signboard")
			var front: float = z + (1.0 if side > 0 else -1.0) * 5.72
			# Window frame and a shallow shade give the simple shop fronts more depth.
			_box(self, Vector3(0.12, 1.72, 0.22), Vector3(x - side * 3.28, 3.0, front), mats["wood"], "Shop_Window_Frame")
			_box(self, Vector3(0.12, 1.72, 0.22), Vector3(x - side * 1.12, 3.0, front), mats["wood"], "Shop_Window_Frame")
			_box(self, Vector3(2.28, 0.12, 0.22), Vector3(x - side * 2.2, 3.82, front), mats["wood"], "Shop_Window_Frame")
			_box(self, Vector3(2.28, 0.12, 0.22), Vector3(x - side * 2.2, 2.18, front), mats["wood"], "Shop_Window_Frame")
			_box(self, Vector3(2.7, 0.18, 1.0), Vector3(x - side * 2.2, 3.95, z + (1.0 if side > 0 else -1.0) * 6.05), mats["roof"], "Shop_Window_Shade")
			_box(self, Vector3(0.12, 0.12, 0.12), Vector3(x + side * 1.05, 2.2, front), mats["gold"], "Shop_Door_Handle")
	# Simple roadside lamps along the paved village street.
	for lamp_z: float in [-104.0, -76.0, -48.0]:
		for lamp_side: float in [-1.0, 1.0]:
			var lamp_x: float = lamp_side * 7.7
			_cylinder(self, 0.09, 5.2, Vector3(lamp_x, 2.6, lamp_z), mats["metal"], "Village_Lamp_Pole")
			_box(self, Vector3(0.85, 0.12, 0.32), Vector3(lamp_x, 5.15, lamp_z), mats["metal"], "Village_Lamp_Arm")
			_sphere(self, Vector3(0.42, 0.24, 0.38), Vector3(lamp_x, 5.02, lamp_z), mats["gold"], "Village_Lamp_Light")
	# Traditional Radkan ice-cream shop just beyond the main square, on the left.
	# Place the sign outside the generic shop sign so it remains visible from the street.
	_box(self, Vector3(3.8, 0.72, 0.22), Vector3(-14.5, 4.35, -122.05), mats["red"], "Radkan_Traditional_IceCream_Sign")
	_box(self, Vector3(3.5, 0.10, 0.12), Vector3(-14.5, 4.75, -122.12), mats["gold"], "IceCream_Sign_Trim")
	# Outdoor seating is positioned on the street-facing side of the storefront.
	for table_index in range(3):
		var table_x: float = -10.8 - float(table_index) * 2.25
		var table_z: float = -126.0
		_cylinder(self, 0.68, 0.16, Vector3(table_x, 0.96, table_z), mats["wood"], "IceCream_Cafe_Table")
		_cylinder(self, 0.10, 0.92, Vector3(table_x, 0.48, table_z), mats["metal"], "IceCream_Table_Pedestal")
		for chair_offset: float in [-0.95, 0.95]:
			var chair_x: float = table_x + chair_offset
			_box(self, Vector3(0.72, 0.14, 0.72), Vector3(chair_x, 0.50, table_z + 0.95), mats["blue"], "IceCream_Cafe_Chair_Seat")
			_box(self, Vector3(0.72, 0.72, 0.14), Vector3(chair_x, 0.84, table_z + 1.26), mats["blue"], "IceCream_Cafe_Chair_Back")
	# Small roundabout and Radkan astronomical tower landmark.
	_cylinder(self, 5.0, 0.18, Vector3(0, 0.12, -132), mats["stone"], "Village_Roundabout")
	_cylinder(self, 1.15, 5.0, Vector3(0, 2.7, -132), mats["plaster_light"], "Radkan_Tower_Base")
	_cylinder(self, 1.35, 0.55, Vector3(0, 5.35, -132), mats["gold"], "Tower_Cap")
	_cylinder(self, 0.16, 2.0, Vector3(0, 6.6, -132), mats["metal"], "Tower_Spire")
	for angle in range(8):
		var a := TAU * float(angle) / 8.0
		var p := Vector3(cos(a) * 1.2, 3.2, -132 + sin(a) * 1.2)
		_cylinder(self, 0.07, 1.5, p, mats["dark"], "Tower_Column")

func _build_roadside_life() -> void:
	# Blue rural pickup parked beside the village street.
	_box(self, Vector3(2.4, 1.15, 4.3), Vector3(8.8, 0.95, -82), mats["blue"], "Blue_Pickup_Body")
	_box(self, Vector3(2.15, 1.05, 1.8), Vector3(8.8, 1.85, -83.0), mats["glass"], "Pickup_Cabin")
	for x: float in [7.65, 9.95]:
		for z: float in [-83.5, -80.7]:
			_sphere(self, Vector3(0.72, 0.72, 0.32), Vector3(x, 0.48, z), mats["dark"], "Pickup_Wheel")
	# A simple tractor travelling along the village road.
	_box(self, Vector3(2.0, 1.2, 2.8), Vector3(-5.0, 0.95, -54), mats["red"], "Tractor_Body")
	_box(self, Vector3(1.7, 1.45, 1.5), Vector3(-5.0, 2.15, -54.4), mats["glass"], "Tractor_Cab")
	for x: float in [-6.15, -3.85]:
		_sphere(self, Vector3(0.95, 0.95, 0.42), Vector3(x, 0.55, -53.1), mats["dark"], "Tractor_Rear_Wheel")
		_sphere(self, Vector3(0.62, 0.62, 0.34), Vector3(x, 0.42, -55.4), mats["dark"], "Tractor_Front_Wheel")
	# Local sheep flock, shepherd and donkey at the start of the dirt track.
	for i in range(8):
		var sx := -8.0 + float(i % 4) * 2.2
		var sz := -13.0 + float(i / 4) * 2.7
		_sphere(self, Vector3(1.55, 1.05, 1.0), Vector3(sx, 0.85, sz), mats["sheep"], "Local_Sheep")
		_sphere(self, Vector3(0.55, 0.58, 0.58), Vector3(sx + 0.72, 0.95, sz + 0.12), mats["wool_shadow"], "Sheep_Head")
		for leg: float in [-0.38, 0.38]:
			_box(self, Vector3(0.13, 0.48, 0.14), Vector3(sx + leg, 0.28, sz + 0.2), mats["dark"], "Sheep_Leg")
	# Herd dog beside the flock.
	_sphere(self, Vector3(1.35, 0.72, 0.62), Vector3(2.2, 0.62, -12.8), mats["wood"], "Sheepdog_Body")
	_sphere(self, Vector3(0.55, 0.55, 0.52), Vector3(2.9, 0.78, -12.6), mats["wood"], "Sheepdog_Head")
	# Shepherd figure and pack donkey, kept clear of the vehicle lane.
	_box(self, Vector3(0.55, 1.35, 0.42), Vector3(5.2, 1.0, -15.0), mats["blue"], "Shepherd_Coat")
	_sphere(self, Vector3(0.48, 0.48, 0.45), Vector3(5.2, 1.95, -15.0), mats["plaster_light"], "Shepherd_Head")
	_box(self, Vector3(0.08, 2.2, 0.08), Vector3(5.9, 1.0, -14.8), mats["wood"], "Shepherd_Staff")
	_sphere(self, Vector3(1.65, 1.15, 0.7), Vector3(8.0, 0.85, -15.2), mats["wool_shadow"], "Donkey_Body")
	_sphere(self, Vector3(0.65, 0.8, 0.58), Vector3(8.75, 1.25, -15.0), mats["wool_shadow"], "Donkey_Head")
	for x: float in [7.5, 8.4]:
		_box(self, Vector3(0.16, 0.8, 0.18), Vector3(x, 0.4, -15.1), mats["dark"], "Donkey_Leg")

func _build_dirt_road_and_channel() -> void:
	_box(self, Vector3(8, 0.12, 115), Vector3(0, 0.02, 43), mats["earth_dark"], "Dirt_Road")
	# Open irrigation channel runs beside the road; it is not a buried pipe.
	_box(self, Vector3(2.3, 0.42, 112), Vector3(5.7, 0.03, 43), mats["bank"], "Open_Canal_Banks")
	_box(self, Vector3(1.35, 0.13, 112), Vector3(5.7, 0.27, 43), mats["water"], "Open_Canal_Water")
	# Entry bridge over the canal.
	_box(self, Vector3(6.0, 0.42, 5.0), Vector3(2.5, 0.5, 4), mats["stone"], "Small_Canal_Bridge")
	for x: float in [0.0, 5.0]:
		_box(self, Vector3(0.16, 0.75, 5.0), Vector3(x, 0.9, 4), mats["white"], "Bridge_Edge")
	# Farm sign on two posts, facing the approaching vehicle.
	for x: float in [0.0, 4.2]:
		_box(self, Vector3(0.16, 2.4, 0.16), Vector3(x, 1.35, 8.2), mats["wood"], "Farm_Sign_Post")
	_box(self, Vector3(4.5, 1.25, 0.18), Vector3(2.1, 2.35, 8.2), mats["crop"], "Farm_Sign_Board")
	_box(self, Vector3(4.2, 0.08, 0.08), Vector3(2.1, 2.92, 8.08), mats["gold"], "Sign_Gold_Trim")

func _build_farm() -> void:
	_box(self, Vector3(82, 0.18, 82), Vector3(-39, 0.08, 65), mats["soil"], "Saffron_Field")
	# Distinct planted saffron rows, with purple autumn flowers like the real field photo.
	for row in range(13):
		var z := 31.0 + float(row) * 5.6
		_box(self, Vector3(72, 0.22, 0.72), Vector3(-39, 0.28, z), mats["crop"], "Saffron_Row")
		for col in range(18):
			var x := -73.0 + float(col) * 4.0
			_sphere(self, Vector3(0.48, 0.34, 0.52), Vector3(x, 0.55, z), mats["crop_light"], "Saffron_Leaf_Clump")
			for petal_index in range(6):
				var angle := TAU * float(petal_index) / 6.0
				var petal_pos := Vector3(x + cos(angle) * 0.19, 0.78, z + sin(angle) * 0.19)
				_sphere(self, Vector3(0.22, 0.11, 0.14), petal_pos, mats["saffron_purple"] if petal_index % 2 == 0 else mats["saffron_lilac"], "Purple_Saffron_Petal")
			_sphere(self, Vector3(0.11, 0.12, 0.11), Vector3(x, 0.83, z), mats["saffron_yellow"], "Saffron_Flower_Center")
	# Open side branch carries canal water westward into the storage pool, matching the field layout.
	_box(self, Vector3(88, 0.38, 2.2), Vector3(-38.5, 0.05, 43), mats["bank"], "Open_Canal_Branch_Banks")
	_box(self, Vector3(86, 0.12, 1.25), Vector3(-38.5, 0.27, 43), mats["water"], "Open_Canal_Branch_Water")
	# Large 20 x 50 m storage pool footprint and independent perimeter fence.
	_box(self, Vector3(20, 0.42, 50), Vector3(-82, 0.2, 67), mats["stone"], "Pool_Rim_20x50m")
	_box(self, Vector3(18.5, 0.12, 48.5), Vector3(-82, 0.48, 67), mats["water"], "Pool_Water_Surface")
	for x in [-93.0, -71.0]:
		for z in [40.0, 94.0]:
			_box(self, Vector3(0.22, 1.7, 0.22), Vector3(x, 0.95, z), mats["fence"], "Pool_Fence_Corner")
	for x in range(9):
		var px := -93.0 + float(x) * 2.75
		_box(self, Vector3(0.16, 1.5, 0.16), Vector3(px, 0.85, 40), mats["fence"], "Pool_Fence_Post")
		_box(self, Vector3(0.16, 1.5, 0.16), Vector3(px, 0.85, 94), mats["fence"], "Pool_Fence_Post")
	_box(self, Vector3(0.18, 1.35, 54), Vector3(-93, 0.8, 67), mats["fence"], "Pool_Fence_Side")
	_box(self, Vector3(0.18, 1.35, 54), Vector3(-71, 0.8, 67), mats["fence"], "Pool_Fence_Side")
	# Separate access gate on the south-east side of the pool enclosure.
	_box(self, Vector3(3.2, 1.45, 0.14), Vector3(-71.0, 0.88, 96.0), mats["metal"], "Pool_Access_Gate")
	_box(self, Vector3(0.18, 1.7, 0.18), Vector3(-69.2, 0.95, 96.0), mats["fence"], "Pool_Gate_Post")
	# Worker room: dark cement/sand exterior and bitumen-like flat roof.
	_box(self, Vector3(10, 3.3, 4), Vector3(-96, 1.8, 34), mats["plaster"], "Worker_Room_10x4m")
	_box(self, Vector3(10.3, 0.28, 4.3), Vector3(-96, 3.58, 34), mats["dark"], "Worker_Room_Roof")
	# East-facing metal door and south-facing window.
	_box(self, Vector3(0.12, 2.2, 1.0), Vector3(-90.92, 1.15, 34), mats["metal"], "Worker_Room_Metal_Door")
	_box(self, Vector3(0.10, 0.72, 1.0), Vector3(-90.84, 2.55, 34), mats["glass"], "Door_Upper_Glass")
	_box(self, Vector3(2.4, 1.55, 0.12), Vector3(-96, 2.15, 31.92), mats["glass"], "Pool_Facing_Window")
	# Controllable white MVM X22 Pro IE; driving starts when the player enters it.
	var vehicle := CharacterBody3D.new()
	vehicle.name = "MVM_X22_Pro_IE_Player_Vehicle"
	vehicle.position = Vector3(-84, 0.65, 27)
	vehicle.set_script(load("res://scripts/vehicle_controller.gd"))
	var collision := CollisionShape3D.new()
	var collision_shape := BoxShape3D.new()
	collision_shape.size = Vector3(2.15, 1.35, 4.1)
	collision.shape = collision_shape
	vehicle.add_child(collision)
	_box(vehicle, Vector3(2.2, 1.05, 4.2), Vector3(0, 0.15, 0), mats["white"], "MVM_Body")
	_box(vehicle, Vector3(1.82, 0.92, 1.95), Vector3(0, 1.05, -0.18), mats["glass"], "MVM_Glass_Cabin")
	_box(vehicle, Vector3(1.95, 0.18, 0.55), Vector3(0, 0.42, -1.92), mats["dark"], "MVM_Front_Grille")
	_box(vehicle, Vector3(0.62, 0.16, 0.18), Vector3(-0.65, 0.65, -2.13), mats["white"], "MVM_Left_LED")
	_box(vehicle, Vector3(0.62, 0.16, 0.18), Vector3(0.65, 0.65, -2.13), mats["white"], "MVM_Right_LED")
	_box(vehicle, Vector3(2.12, 0.22, 0.48), Vector3(0, -0.25, -1.95), mats["dark"], "MVM_Front_Bumper")
	_box(vehicle, Vector3(2.12, 0.20, 0.42), Vector3(0, -0.25, 1.95), mats["dark"], "MVM_Rear_Bumper")
	_box(vehicle, Vector3(2.28, 0.16, 4.25), Vector3(0, 1.63, 0.02), mats["dark"], "MVM_Roof_Rack")
	for x in [-1.0, 1.0]:
		for z in [-1.38, 1.38]:
			var wheel := _sphere(vehicle, Vector3(0.72, 0.72, 0.34), Vector3(x, -0.30, z), mats["dark"], "MVM_Wheel")
			wheel.rotation.z = PI / 2.0
			_sphere(vehicle, Vector3(0.36, 0.36, 0.18), Vector3(x * 1.08, -0.30, z), mats["metal"], "MVM_Alloy_Rim")
	# A chase camera and a cabin camera are activated by entering the vehicle.
	var chase_camera := Camera3D.new()
	chase_camera.name = "Chase_Camera"
	chase_camera.position = Vector3(0, 4.0, 8.5)
	chase_camera.rotation_degrees = Vector3(-14, 180, 0)
	chase_camera.current = false
	vehicle.add_child(chase_camera)
	var cabin_camera := Camera3D.new()
	cabin_camera.name = "Cabin_Camera"
	cabin_camera.position = Vector3(0, 1.42, -0.42)
	cabin_camera.rotation_degrees = Vector3(-2, 0, 0)
	cabin_camera.fov = 78
	cabin_camera.current = false
	vehicle.add_child(cabin_camera)
	# Add the vehicle only after its cameras and collision are ready, so @onready references resolve.
	add_child(vehicle)


func _build_farm_details() -> void:
	# Fine mesh fence around the pool, with visible top and middle tension rails.
	for z: float in [40.0, 94.0]:
		for i in range(33):
			var x := -93.0 + float(i) * 0.6875
			_box(self, Vector3(0.035, 1.28, 0.035), Vector3(x, 0.88, z), mats["mesh"], "Pool_Wire_Mesh_Vertical")
		for y: float in [0.45, 1.25, 1.52]:
			_box(self, Vector3(22.0, 0.045, 0.045), Vector3(-82.0, y, z), mats["metal"], "Pool_Fence_Tension_Rail")
	for x: float in [-93.0, -71.0]:
		for i in range(25):
			var z := 40.0 + float(i) * 2.25
			_box(self, Vector3(0.035, 1.28, 0.035), Vector3(x, 0.88, z), mats["mesh"], "Pool_Wire_Mesh_Vertical")
		for y: float in [0.45, 1.25, 1.52]:
			_box(self, Vector3(0.045, 0.045, 54.0), Vector3(x, y, 67.0), mats["metal"], "Pool_Fence_Tension_Rail")
	# Gate leaf, diagonal brace, hinges and latch at the south-east access.
	_box(self, Vector3(3.0, 1.42, 0.09), Vector3(-72.5, 0.9, 96.0), mats["mesh"], "Pool_Gate_Mesh")
	_box(self, Vector3(0.08, 1.48, 0.12), Vector3(-74.0, 0.9, 96.0), mats["metal"], "Pool_Gate_Hinge_Post")
	_box(self, Vector3(0.08, 1.48, 0.12), Vector3(-71.0, 0.9, 96.0), mats["metal"], "Pool_Gate_Latch_Post")
	_box(self, Vector3(2.8, 0.07, 0.07), Vector3(-72.5, 0.9, 96.0), mats["metal"], "Pool_Gate_Diagonal_Brace")
	# Darker exterior render, roof edge, door hardware and window frame details.
	_box(self, Vector3(10.08, 0.16, 4.08), Vector3(-96.0, 3.48, 34.0), mats["cement_dark"], "Worker_Room_Roof_Fascia")
	for z: float in [31.9, 36.1]:
		_box(self, Vector3(10.15, 0.12, 0.12), Vector3(-96.0, 0.18, z), mats["cement_dark"], "Worker_Room_Foundation")
	for y: float in [1.32, 2.45]:
		_box(self, Vector3(0.10, 0.07, 1.18), Vector3(-90.78, y, 34.0), mats["metal"], "Door_Frame_Horizontal")
	for z: float in [33.42, 34.58]:
		_box(self, Vector3(0.10, 2.25, 0.07), Vector3(-90.78, 1.25, z), mats["metal"], "Door_Frame_Vertical")
	_box(self, Vector3(0.10, 0.10, 0.18), Vector3(-90.68, 0.95, 34.62), mats["gold"], "Door_Handle")
	_box(self, Vector3(0.12, 0.32, 0.16), Vector3(-90.65, 0.72, 34.62), mats["dark"], "Door_Padlock")
	for x: float in [-97.25, -94.75]:
		_box(self, Vector3(0.12, 1.72, 0.12), Vector3(x, 2.15, 31.82), mats["white"], "Window_Frame_Side")
	for y: float in [1.32, 2.98]:
		_box(self, Vector3(2.62, 0.12, 0.12), Vector3(-96.0, y, 31.82), mats["white"], "Window_Frame_Top_Bottom")
	_box(self, Vector3(0.10, 1.55, 0.12), Vector3(-96.0, 2.15, 31.78), mats["metal"], "Window_Mullion")
	# Wooden shade above the pool-facing window.
	_box(self, Vector3(2.9, 0.12, 0.85), Vector3(-96.0, 3.12, 31.35), mats["wood"], "Worker_Room_Window_Shade")
	# Farm sign text faces the approaching road; real readable lettering in 3D.
	var sign_text := Label3D.new()
	sign_text.text = "مزرعه زعفران شاهگلی"
	sign_text.font_size = 56
	sign_text.pixel_size = 0.012
	sign_text.modulate = Color(1.0, 0.82, 0.36)
	sign_text.position = Vector3(2.1, 2.38, 8.08)
	sign_text.rotation_degrees = Vector3(0, 180, 0)
	sign_text.billboard = BaseMaterial3D.BILLBOARD_DISABLED
	add_child(sign_text)
	# A few visible fish silhouettes below the surface of the storage pool.
	for i in range(5):
		var fx := -88.0 + float(i) * 2.8
		var fz := 53.0 + float((i * 7) % 29)
		_sphere(self, Vector3(0.72, 0.22, 0.34), Vector3(fx, 0.38, fz), mats["fish"], "River_Fish_Body")
		_sphere(self, Vector3(0.24, 0.12, 0.20), Vector3(fx - 0.43, 0.39, fz), mats["gold"], "River_Fish_Tail")
	# Dry boundary stones and scattered scrub around the farm perimeter.
	for i in range(28):
		var sx := -104.0 + float((i * 19) % 108)
		var sz := 18.0 + float((i * 13) % 100)
		if sx > -68.0 or sz < 30.0 or sz > 99.0:
			_sphere(self, Vector3(0.8, 0.34, 0.62), Vector3(sx, 0.10, sz), mats["stone"], "Farm_Boundary_Stone")

func _build_player() -> void:
	var player := CharacterBody3D.new()
	player.name = "Player"
	player.position = Vector3(-78.0, 0.9, 18.0)
	player.set_script(load("res://scripts/player_controller.gd"))
	var collision := CollisionShape3D.new()
	var shape := CapsuleShape3D.new()
	shape.radius = 0.38
	shape.height = 1.8
	collision.shape = shape
	player.add_child(collision)
	var torso := _box(player, Vector3(0.72, 0.95, 0.42), Vector3(0, 0.05, 0), mats["blue"], "Player_Torso")
	var head := _sphere(player, Vector3(0.42, 0.46, 0.42), Vector3(0, 0.78, 0), mats["plaster_light"], "Player_Head")
	var camera := Camera3D.new()
	camera.name = "Player_Camera"
	camera.position = Vector3(0, 3.4, -6.8)
	camera.rotation_degrees = Vector3(-18, 180, 0)
	camera.current = false
	player.add_child(camera)
	# Add the player after its camera exists; its _ready() activates the follow camera.
	add_child(player)

func _update_pool_water_level(level_m: float) -> void:
	var water := get_node_or_null("Pool_Water_Surface") as MeshInstance3D
	if water == null:
		return
	water.scale.y = maxf(0.1, level_m / 0.12)
	water.position.y = 0.42 + level_m * 0.5

func _build_camera_and_light() -> void:
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -32, 0)
	sun.light_energy = 1.25
	add_child(sun)
	# Overview remains available as a fallback; the player camera is activated on spawn.
	var camera := Camera3D.new()
	camera.name = "Farm_Overview_Camera"
	camera.position = Vector3(-42, 68, 175)
	camera.look_at(Vector3(-55, 1, 65), Vector3.UP)
	camera.fov = 52
	camera.current = true
	add_child(camera)
