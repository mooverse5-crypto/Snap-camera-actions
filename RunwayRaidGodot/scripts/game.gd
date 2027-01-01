extends Node3D

const SHOW_TIME := 45.0
const RAID_TIME := 60.0
const MESS_TIME := 25.0
const DOLL_SCENE := preload("res://assets/Doll.glb")

enum Phase { SHOW, RAID, MESS }

var phase = Phase.SHOW
var phase_elapsed := 0.0
var match_time := 0.0
var model_wins := 0
var static_wins := 0
var models: Array[Dictionary] = []
var raiders: Array[Dictionary] = []
var player: Node3D
var held_raider := -1
var move_keys := {"left": false, "right": false, "up": false, "down": false}
var camera: Camera3D
var hud: Label
var announcement: Label
var action_button: Button
var status_text := "Move close to a raider, then grab and throw it at a model."

const MODEL_STARTS := [Vector3(-0.55, 0.0, 1.2), Vector3(0.0, 0.0, 3.1), Vector3(0.55, 0.0, 5.0)]
const RAIDER_STARTS := [
	Vector3(-3.2, 0.0, 0.0),
	Vector3(3.2, 0.0, 1.8),
	Vector3(-3.3, 0.0, 4.2),
	Vector3(3.3, 0.0, 6.4),
	Vector3(3.4, 0.0, 9.0)
]


func _ready() -> void:
	_build_arena()
	_spawn_models()
	_spawn_raiders()
	_spawn_player()
	_build_hud()
	_enter_phase(Phase.SHOW)


func _process(delta: float) -> void:
	match_time += delta
	phase_elapsed += delta
	var duration := _phase_duration()
	if phase_elapsed >= duration:
		_advance_phase()
	_update_characters(delta)
	_update_hud()


func _physics_process(delta: float) -> void:
	if player == null:
		return
	var x := float(move_keys["right"]) - float(move_keys["left"])
	var z := float(move_keys["down"]) - float(move_keys["up"])
	if Input.is_key_pressed(KEY_A) or Input.is_key_pressed(KEY_LEFT):
		x -= 1.0
	if Input.is_key_pressed(KEY_D) or Input.is_key_pressed(KEY_RIGHT):
		x += 1.0
	if Input.is_key_pressed(KEY_W) or Input.is_key_pressed(KEY_UP):
		z -= 1.0
	if Input.is_key_pressed(KEY_S) or Input.is_key_pressed(KEY_DOWN):
		z += 1.0
	var direction := Vector3(x, 0.0, z)
	if direction.length_squared() > 1.0:
		direction = direction.normalized()
	player.position.x = clampf(player.position.x + direction.x * delta * 4.2, -4.1, 4.1)
	player.position.z = clampf(player.position.z + direction.z * delta * 4.2, -1.5, 11.0)


func _phase_duration() -> float:
	match phase:
		Phase.SHOW:
			return SHOW_TIME
		Phase.RAID:
			return RAID_TIME
		_:
			return MESS_TIME


func _advance_phase() -> void:
	match phase:
		Phase.SHOW:
			_enter_phase(Phase.RAID)
		Phase.RAID:
			_enter_phase(Phase.MESS)
		Phase.MESS:
			_enter_phase(Phase.SHOW)


func _enter_phase(next_phase) -> void:
	phase = next_phase
	phase_elapsed = 0.0
	if phase == Phase.SHOW:
		held_raider = -1
		for i in models.size():
			models[i]["hearts"] = 3
			models[i]["safe_until"] = 0.0
			models[i]["root"].position = MODEL_STARTS[i]
			models[i]["root"].rotation = Vector3.ZERO
			models[i]["root"].visible = true
			models[i]["star"].visible = false
			var wig: Node = models[i]["root"].find_child("Wig", true, false)
			if wig != null:
				wig.visible = true
		for i in raiders.size():
			raiders[i]["root"].position = RAIDER_STARTS[i]
			raiders[i]["stunned_until"] = 0.0
			raiders[i]["next_hit"] = 0.0
		announcement.text = "THE SHOW"
		status_text = "Showtime. Keep the models standing when the raid begins."
	elif phase == Phase.RAID:
		announcement.text = "RUNWAY RAID!"
		status_text = "Grab a raider and throw it at a model before time runs out."
	else:
		announcement.text = "THE VENUE IS A MESS"
		var standing := _standing_models()
		if standing > 0:
			model_wins += 1
			status_text = "MODELS WIN! %d of 3 made it through." % standing
		else:
			static_wins += 1
			status_text = "GOLDEN STATIC WINS! The runway was cleared."


func _standing_models() -> int:
	var total := 0
	for model in models:
		if int(model["hearts"]) > 0:
			total += 1
	return total


func _build_arena() -> void:
	var environment := WorldEnvironment.new()
	var world := Environment.new()
	world.background_mode = Environment.BG_SKY
	world.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	world.ambient_light_color = Color(0.48, 0.4, 0.62)
	world.ambient_light_energy = 0.8
	environment.environment = world
	add_child(environment)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48.0, -28.0, 0.0)
	sun.light_energy = 1.25
	sun.shadow_enabled = true
	add_child(sun)

	_add_box("Venue Floor", Vector3(0, -0.22, 5), Vector3(14, 0.4, 21), Color(0.045, 0.035, 0.075), 0.25)
	_add_box("Catwalk", Vector3(0, 0.06, 5), Vector3(2.7, 0.18, 14), Color(0.08, 0.075, 0.12), 0.35)
	_add_box("Gold Catwalk Edge L", Vector3(-1.4, 0.17, 5), Vector3(0.08, 0.06, 14), Color(0.92, 0.62, 0.18), 0.65)
	_add_box("Gold Catwalk Edge R", Vector3(1.4, 0.17, 5), Vector3(0.08, 0.06, 14), Color(0.92, 0.62, 0.18), 0.65)
	_add_box("Back Screen", Vector3(0, 3.1, 12.2), Vector3(8.5, 4.2, 0.22), Color(0.16, 0.075, 0.19), 0.25)
	_add_box("Screen Glow", Vector3(0, 3.1, 12.05), Vector3(7.8, 3.5, 0.04), Color(0.2, 0.8, 0.92), 0.0, 0.4)

	for side in [-1.0, 1.0]:
		_add_box("Queue Rope", Vector3(side * 2.0, 0.9, 5), Vector3(0.07, 0.07, 14), Color(0.94, 0.68, 0.22), 0.45)
		for z in [-2.0, 0.0, 2.0, 4.0, 6.0, 8.0, 10.0, 12.0]:
			_add_box("Rope Post", Vector3(side * 2.0, 0.5, z), Vector3(0.12, 1.0, 0.12), Color(0.88, 0.59, 0.19), 0.6)

	_add_signs()
	_add_flower_beds()

	camera = Camera3D.new()
	camera.position = Vector3(0, 13.8, 21)
	camera.fov = 48.0
	add_child(camera)
	camera.look_at(Vector3(0, 0.6, 5.0), Vector3.UP)
	camera.current = true


func _add_signs() -> void:
	for i in range(1, 6):
		var texture := load("res://assets/sign%d.png" % i) as Texture2D
		if texture == null:
			continue
		var sign := Sprite3D.new()
		sign.texture = texture
		sign.pixel_size = 0.003
		sign.billboard = BaseMaterial3D.BILLBOARD_ENABLED
		sign.position = Vector3(-3.3 if i % 2 == 0 else 3.3, 1.45, float(i) * 2.0 - 1.0)
		add_child(sign)
	var flag_texture := load("res://assets/flag.png") as Texture2D
	if flag_texture != null:
		var flag := Sprite3D.new()
		flag.texture = flag_texture
		flag.pixel_size = 0.0032
		flag.billboard = BaseMaterial3D.BILLBOARD_ENABLED
		flag.position = Vector3(-4.3, 2.0, 9.0)
		add_child(flag)


func _add_flower_beds() -> void:
	var rng := RandomNumberGenerator.new()
	rng.seed = 60421
	var colors := [Color(0.05, 0.8, 0.94), Color(0.16, 0.55, 0.98), Color(0.18, 0.92, 0.88)]
	for i in 48:
		var side := -1.0 if i % 2 == 0 else 1.0
		var x := side * rng.randf_range(2.5, 5.9)
		var z := rng.randf_range(-2.0, 12.0)
		var size := rng.randf_range(0.10, 0.2)
		var flower := Node3D.new()
		flower.position = Vector3(x, 0.0, z)
		add_child(flower)
		var petal_color: Color = colors[rng.randi_range(0, colors.size() - 1)]
		for petal in 5:
			var angle := TAU * float(petal) / 5.0
			var offset := Vector3(cos(angle) * size * 0.8, size * 0.75, sin(angle) * size * 0.8)
			_add_sphere("Petal", flower, offset, Vector3(size, size * 0.45, size), petal_color, 0.0)
		_add_sphere("Flower Center", flower, Vector3(0, size * 0.8, 0), Vector3(size * 0.45, size * 0.45, size * 0.45), Color(1.0, 0.84, 0.42), 0.0)
		_add_cylinder("Stem", flower, Vector3(0, 0.24, 0), Vector3(0.035, 0.42, 0.035), Color(0.12, 0.54, 0.31))


func _spawn_models() -> void:
	for i in MODEL_STARTS.size():
		var root := DOLL_SCENE.instantiate() as Node3D
		root.name = "RunwayModel%d" % (i + 1)
		root.position = MODEL_STARTS[i]
		root.scale = Vector3.ONE * 0.88
		_set_model_tint(root, Color.WHITE)
		add_child(root)
		var knockout_star := _add_sphere("Knockout Star", root, Vector3(0, 2.1, 0), Vector3(0.35, 0.35, 0.35), Color(1.0, 0.82, 0.2), 0.0)
		knockout_star.visible = false
		models.append({
			"root": root,
			"hearts": 3,
			"safe_until": 0.0,
			"home": MODEL_STARTS[i],
			"walk_offset": float(i) * 1.7,
			"star": knockout_star
		})


func _spawn_raiders() -> void:
	for i in RAIDER_STARTS.size():
		var root := DOLL_SCENE.instantiate() as Node3D
		root.name = "GoldenStaticRaider%d" % (i + 1)
		root.position = RAIDER_STARTS[i]
		root.scale = Vector3.ONE * 0.78
		_set_model_tint(root, Color.WHITE)
		add_child(root)
		_add_sphere("Raider Marker", root, Vector3(0, 2.05, 0), Vector3(0.18, 0.18, 0.18), Color(1.0, 0.22, 0.32), 0.1)
		raiders.append({
			"root": root,
			"home": RAIDER_STARTS[i],
			"stunned_until": 0.0,
			"next_hit": 0.0,
			"walk_offset": float(i) * 0.9
		})


func _spawn_player() -> void:
	player = DOLL_SCENE.instantiate() as Node3D
	player.name = "Player"
	player.position = Vector3(-4.3, 0.0, 9.2)
	player.scale = Vector3.ONE * 0.68
	_set_model_tint(player, Color(0.62, 0.94, 1.0))
	add_child(player)


func _set_model_tint(root: Node, tint: Color) -> void:
	for child in root.find_children("*", "MeshInstance3D", true, false):
		var mesh_instance := child as MeshInstance3D
		if mesh_instance.mesh == null:
			continue
		for surface in mesh_instance.mesh.get_surface_count():
			var original := mesh_instance.get_active_material(surface)
			if original is StandardMaterial3D:
				if tint != Color.WHITE:
					var material := (original as StandardMaterial3D).duplicate() as StandardMaterial3D
					material.albedo_color = material.albedo_color.lerp(tint, 0.28)
					mesh_instance.set_surface_override_material(surface, material)
			elif original == null:
				mesh_instance.set_surface_override_material(surface, _material(tint, 0.0, 0.7, 0.0))


func _update_characters(delta: float) -> void:
	for i in models.size():
		var model: Dictionary = models[i]
		var root: Node3D = model["root"]
		if int(model["hearts"]) <= 0:
			continue
		if phase == Phase.SHOW:
			var stride := sin(match_time * 1.3 + float(model["walk_offset"]))
			root.position.z = float(model["home"].z) + stride * 1.5
			root.rotation.y = 0.0 if cos(match_time * 1.3 + float(model["walk_offset"])) > 0.0 else PI
		elif phase == Phase.RAID:
			root.position.y = absf(sin(match_time * 8.0 + float(model["walk_offset"]))) * 0.035

	for i in raiders.size():
		var raider: Dictionary = raiders[i]
		var root: Node3D = raider["root"]
		if held_raider == i:
			root.position = player.position + Vector3(0.0, 0.9, 0.45)
			root.rotation = player.rotation
			continue
		if phase != Phase.RAID or match_time < float(raider["stunned_until"]):
			continue
		var target := _nearest_standing_model(root.position)
		if target < 0:
			continue
		var target_position: Vector3 = models[target]["root"].position
		var flat_to_target := Vector3(target_position.x - root.position.x, 0.0, target_position.z - root.position.z)
		if flat_to_target.length() > 0.95:
			root.position += flat_to_target.normalized() * delta * 1.15
			root.rotation.y = atan2(flat_to_target.x, flat_to_target.z)
			root.position.y = absf(sin(match_time * 8.0 + float(raider["walk_offset"]))) * 0.025
		elif match_time >= float(raider["next_hit"]):
			_damage_model(target)
			raider["next_hit"] = match_time + 2.8


func _nearest_standing_model(from: Vector3) -> int:
	var best := -1
	var best_distance := INF
	for i in models.size():
		if int(models[i]["hearts"]) <= 0:
			continue
		var distance := from.distance_squared_to(models[i]["root"].position)
		if distance < best_distance:
			best = i
			best_distance = distance
	return best


func _damage_model(index: int) -> void:
	if index < 0 or index >= models.size():
		return
	var model: Dictionary = models[index]
	if int(model["hearts"]) <= 0 or match_time < float(model["safe_until"]):
		return
	model["hearts"] = int(model["hearts"]) - 1
	model["safe_until"] = match_time + 1.0
	if int(model["hearts"]) == 0:
		var root: Node3D = model["root"]
		root.rotation.z = deg_to_rad(70.0)
		root.position.y = 0.05
		model["star"].visible = true
		status_text = "A model is out! %d still standing." % _standing_models()
	elif int(model["hearts"]) == 1:
		var wig: Node = model["root"].find_child("Wig", true, false)
		if wig != null:
			wig.visible = false


func _on_action_pressed() -> void:
	if phase != Phase.RAID:
		status_text = "The runway is only open during the raid."
		return
	if held_raider < 0:
		var closest := -1
		var closest_distance := 3.0
		for i in raiders.size():
			var root: Node3D = raiders[i]["root"]
			var distance := Vector2(root.position.x - player.position.x, root.position.z - player.position.z).length()
			if distance < closest_distance and match_time >= float(raiders[i]["stunned_until"]):
				closest = i
				closest_distance = distance
		if closest < 0:
			status_text = "Move within reach of a raider to grab it."
			return
		held_raider = closest
		status_text = "Raider grabbed. Press THROW to hurl it at the nearest model."
		return

	var target := _nearest_standing_model(player.position)
	if target < 0:
		status_text = "There are no models left to hit."
		held_raider = -1
		return
	var raider_root: Node3D = raiders[held_raider]["root"]
	raider_root.position = models[target]["root"].position + Vector3(0, 0, 0.8)
	raiders[held_raider]["stunned_until"] = match_time + 4.0
	_damage_model(target)
	held_raider = -1
	status_text = "Direct hit! %d models remain." % _standing_models()


func _build_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	hud = Label.new()
	hud.position = Vector2(26, 18)
	hud.size = Vector2(760, 116)
	hud.add_theme_font_size_override("font_size", 25)
	hud.add_theme_color_override("font_color", Color(1.0, 0.85, 0.48))
	hud.add_theme_color_override("font_shadow_color", Color(0.02, 0.01, 0.05, 0.9))
	hud.add_theme_constant_override("shadow_offset_x", 2)
	hud.add_theme_constant_override("shadow_offset_y", 2)
	layer.add_child(hud)

	announcement = Label.new()
	announcement.position = Vector2(0, 145)
	announcement.size = Vector2(1280, 60)
	announcement.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	announcement.add_theme_font_size_override("font_size", 34)
	announcement.add_theme_color_override("font_color", Color(0.55, 0.95, 1.0))
	layer.add_child(announcement)

	var directions := [
		["up", "▲", Vector2(72, -224)],
		["left", "◀", Vector2(0, -152)],
		["down", "▼", Vector2(72, -152)],
		["right", "▶", Vector2(144, -152)]
	]
	for item in directions:
		_add_move_button(layer, String(item[0]), String(item[1]), item[2])

	action_button = Button.new()
	action_button.text = "GRAB / THROW"
	action_button.position = Vector2(-244, -120)
	action_button.size = Vector2(220, 82)
	action_button.anchor_left = 1.0
	action_button.anchor_right = 1.0
	action_button.anchor_top = 1.0
	action_button.anchor_bottom = 1.0
	action_button.add_theme_font_size_override("font_size", 24)
	action_button.add_theme_color_override("font_color", Color(0.1, 0.04, 0.08))
	action_button.add_theme_stylebox_override("normal", _button_style(Color(0.12, 0.86, 0.91)))
	action_button.add_theme_stylebox_override("hover", _button_style(Color(0.36, 0.94, 0.92)))
	action_button.pressed.connect(_on_action_pressed)
	layer.add_child(action_button)

	var footer := Label.new()
	footer.text = "WASD / arrows to move  •  Space / button to grab and throw"
	footer.position = Vector2(24, 680)
	footer.size = Vector2(920, 30)
	footer.add_theme_font_size_override("font_size", 17)
	footer.add_theme_color_override("font_color", Color(0.78, 0.75, 0.84))
	layer.add_child(footer)


func _add_move_button(layer: CanvasLayer, action: String, caption: String, offset: Vector2) -> void:
	var button := Button.new()
	button.text = caption
	button.anchor_top = 1.0
	button.anchor_bottom = 1.0
	button.position = offset + Vector2(24, 0)
	button.size = Vector2(66, 66)
	button.add_theme_font_size_override("font_size", 25)
	button.add_theme_color_override("font_color", Color(1.0, 0.92, 0.8))
	button.add_theme_stylebox_override("normal", _button_style(Color(0.24, 0.17, 0.32, 0.9)))
	button.add_theme_stylebox_override("hover", _button_style(Color(0.36, 0.25, 0.45, 0.95)))
	button.button_down.connect(_set_move.bind(action, true))
	button.button_up.connect(_set_move.bind(action, false))
	layer.add_child(button)


func _set_move(action: String, pressed: bool) -> void:
	move_keys[action] = pressed


func _button_style(color: Color) -> StyleBoxFlat:
	var style := StyleBoxFlat.new()
	style.bg_color = color
	style.corner_radius_top_left = 16
	style.corner_radius_top_right = 16
	style.corner_radius_bottom_left = 16
	style.corner_radius_bottom_right = 16
	style.content_margin_left = 10
	style.content_margin_right = 10
	return style


func _update_hud() -> void:
	var phase_name: String = ["THE SHOW", "RUNWAY RAID", "THE MESS"][phase]
	var seconds_left := ceili(_phase_duration() - phase_elapsed)
	hud.text = "%s   %02d:%02d\nModels standing  %d / %d\nModels %d  -  %d Golden Static" % [
		phase_name,
		seconds_left / 60,
		seconds_left % 60,
		_standing_models(),
		models.size(),
		model_wins,
		static_wins
	]
	if action_button != null:
		action_button.text = "THROW" if held_raider >= 0 else "GRAB"
	announcement.text = ["THE SHOW", status_text, status_text][phase]


func _add_box(label: String, position_3d: Vector3, size: Vector3, color: Color, metallic: float = 0.0, emission: float = 0.0) -> MeshInstance3D:
	var mesh := BoxMesh.new()
	mesh.size = size
	var instance := MeshInstance3D.new()
	instance.name = label
	instance.mesh = mesh
	instance.position = position_3d
	instance.material_override = _material(color, metallic, 0.38, emission)
	add_child(instance)
	return instance


func _add_sphere(label: String, parent: Node3D, position_3d: Vector3, size: Vector3, color: Color, metallic: float) -> MeshInstance3D:
	var mesh := SphereMesh.new()
	mesh.radius = 0.5
	mesh.height = 1.0
	var instance := MeshInstance3D.new()
	instance.name = label
	instance.mesh = mesh
	instance.position = position_3d
	instance.scale = size
	instance.material_override = _material(color, metallic, 0.42, 0.0)
	parent.add_child(instance)
	return instance


func _add_cylinder(label: String, parent: Node3D, position_3d: Vector3, size: Vector3, color: Color) -> MeshInstance3D:
	var mesh := CylinderMesh.new()
	mesh.top_radius = 0.5
	mesh.bottom_radius = 0.5
	mesh.height = 1.0
	var instance := MeshInstance3D.new()
	instance.name = label
	instance.mesh = mesh
	instance.position = position_3d
	instance.scale = size
	instance.material_override = _material(color, 0.0, 0.6, 0.0)
	parent.add_child(instance)
	return instance


func _material(color: Color, metallic: float, roughness: float, emission: float) -> StandardMaterial3D:
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.metallic = metallic
	material.roughness = roughness
	if emission > 0.0:
		material.emission_enabled = true
		material.emission = color
		material.emission_energy_multiplier = emission
	return material


func _unhandled_key_input(event: InputEvent) -> void:
	if event is InputEventKey and event.pressed and not event.echo and event.keycode == KEY_SPACE:
		_on_action_pressed()
