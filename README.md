# Roll-A-Ball

Roll-A-Ball is a Unity-based 3D game where players control a ball to collect objects while avoiding obstacles. The game is designed to be simple yet engaging, making it a great project for learning Unity game development. I wrote it during my time at Carlow Institute in 2022.

## Gameplay

- **Objective**: Collect all the objects in the scene while avoiding enemies and obstacles.
- **Controls**: Use the arrow keys or WASD to move the ball.
- **Challenges**: Navigate through moving platforms, spinning enemies, and other dynamic elements.

## Features

- Smooth ball movement mechanics.
- Dynamic obstacles like spinning enemies and moving platforms.
- Stopwatch to track the time taken to complete the level.
- Game over and win scenes for a complete gameplay experience.

## Screenshots

### Gameplay Highlights

#### Starting Scene

![Starting Scene](/Captures/frame%20at%200m0s.webp)

#### Side stepping enemies

![Mid-Game Action](/Captures/frame%20at%200m16s.webp)

#### Spinning Obstacles

![Challenging Obstacles](/Captures/frame%20at%200m19s.webp)

#### Moving Platforms

![Near Victory](/Captures/frame%20at%200m29s.webp)

#### Victory Scene

![Victory Scene](/Captures/frame%20at%200m38s.webp)

## Video Preview

Check out the gameplay video:

[Gameplay Video](/Captures/gameplay.mp4)

## How to Play

You can download and play the latest version of Roll-A-Ball by visiting the [Releases](https://github.com/DarianByrne/Roll-A-Ball/releases/latest) tab on this repository. Simply download the latest release build for Windows or MacOS, extract the files, and run the game.

### Windows

1. Download and extract the _Roll-A-Ball-Darian-**win**-XXX.zip_ file.
2. In the extracted folder, run `Roll-A-Ball [Darian].exe`

### MacOS

1. Download and extract the _Roll-A-Ball-Darian-**mac**-XXX.zip_ file.
2. Run the downloaded `Roll-A-Ball [Darian].app`.
3. MacOS will prompt you that the app can't be opened, continue anyway: ![macos prompt](/Docs/macos%20prompt.webp)
4. You'll have to follow the steps from [Apple Support - Open a Mac app from an unknown developer](https://support.apple.com/en-ie/guide/mac-help/mh40616/mac#:~:text=On%20your%20Mac,then%20click%20OK.). ![macos settings](/Docs/macos%20settings.webp)

## How to Build

1. Clone the repository:
   ```bash
   git clone https://github.com/DarianByrne/Roll-A-Ball.git
   ```
2. Add the cloned folder to your Unity Hub projects.
3. You may need to install Unity 2022.1.22f1.
4. Open the project in Unity 2022.1.22f1.
5. Press the `Play` button in the Unity Editor to start the game.
6. Press `File` -> `Build And Run` to build the game.

## Development

My document that details every development step is included in [/Docs/design.pdf](/Docs/design.pdf).

This project is structured as follows:

- **Assets/Scripts**: Contains all the C# scripts for game mechanics.
- **Assets/Scenes**: Unity scenes for different levels and menus.
- **Assets/Prefabs**: Reusable game objects.
- **Assets/Materials**: Materials for visual elements.
- **Assets/Skybox**: Skybox assets for the game environment.
- **Assets/Sprites**: Sprites used in the game.

## AI Disclosure

Code in this repository is written by Darian Byrne. This README was generated with the help of GitHub Copilot running GPT-4o.
