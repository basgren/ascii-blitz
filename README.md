# ASCII Blitz

A tank game that runs in a terminal. It is my diploma project for a C# course: I wanted to find out how a game engine
works inside, so it uses no ready-made engine or libraries, only .NET and the console.

![A green tank fires at a red one across a map with grass, a river and a bridge](Docs/Images/game-screen.png)

Destroy all enemy tanks to get to the next level, where the map is bigger. Enemies wander around the maze and shoot as
soon as they see you in front of them. Some walls can be shot down, the solid ones cannot.

## Run

You need the [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0) and a terminal with 256 colors, at
least 120×30 characters. On Linux and macOS any xterm-compatible one should work. On Windows use
[Windows Terminal](https://aka.ms/terminal): the old console window and the consoles built into some IDEs do not draw the
game correctly.

```bash
git clone https://github.com/basgren/ascii-blitz.git
cd ascii-blitz
dotnet run --project AsciiBlitz
```

Do not resize the window during the game.

## Controls

| Key     | Action                    |
| ------- | ------------------------- |
| `↑` `↓` | Move forward and backward |
| `←` `→` | Turn                      |
| `Space` | Fire                      |
| `Esc`   | Back to the menu          |

The menu also has a map generator: change the size and the seed of a map, look around it and play it.

## How it works

`Core` is a small engine: the loop, the input, the rendering, maps and collisions. `Game` is the tanks, the tiles, the
map generator and the screens.

- **Rendering.** The frame is drawn into a buffer and compared with the previous one. Only the rows that have changed go
  to the console, and a color code is written only where the color changes. This is what keeps the picture from
  flickering at about 60 frames per second.
- **Maps.** A maze is generated from a seed, so the same seed always gives the same map. The camera follows the player
  over maps that do not fit on the screen.
- **Objects.** Moving, shooting and taking damage of a tank are separate state machines. The player and the enemies are
  the same tank with different controllers.
- **Details.** Wind in the grass, moving water, tracks behind the tanks and explosions made of particles.

## License

[MIT](LICENSE)
