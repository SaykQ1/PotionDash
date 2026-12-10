# Potion Dash

Potion Dash is a small top-down maze game made in Unity. You move a white cube through the maze and collect all the yellow coins to win.
Red enemies walk back and forth in the corridors and take your health when they touch you, and green potions give health back.

## Roles

- **Main character** = `PlayerController` (the white cube, moves with WASD / arrow keys)
- **Protected value** = `Health` in `PlayerController` (the setter keeps it between 0 and `maxHealth`; `IsAlive` is the calculated property)
- **Decreases it** = `Enemy` (red cubes, each touch takes 25 health)
- **Increases it** = `HealthPickup` (green potions, give 20 health)
- **Data class** = `Potion(name, healAmount)` (created with `new` in `HealthPickup.Start()`)

## How to play

Open `Assets/Scenes/Main.unity` in Unity 6000.5.10f1 and press Play.
