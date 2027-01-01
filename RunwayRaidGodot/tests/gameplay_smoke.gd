extends SceneTree


func _initialize() -> void:
	call_deferred("_run")


func _run() -> void:
	var game: Variant = load("res://main.tscn").instantiate()
	root.add_child(game)
	await process_frame
	assert(game.models.size() == 3)
	assert(game.raiders.size() == 5)
	game._enter_phase(1)
	game.player.position = game.raiders[0]["root"].position
	game._on_action_pressed()
	assert(game.held_raider == 0)
	game._on_action_pressed()
	assert(game.models[0]["hearts"] == 2)
	game._enter_phase(2)
	assert(game.model_wins == 1)
	game._enter_phase(0)
	assert(game.models[0]["hearts"] == 3)
	assert(not game.models[0]["star"].visible)
	print("Runway Raid gameplay smoke test passed")
	quit()
