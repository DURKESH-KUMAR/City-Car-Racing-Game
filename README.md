# City Car Racing Game

> A 3D city racing game with AI opponents, built in Unity.

Race AI cars through a city to the finish line. Input goes through the SimpleInput plugin, so the same controls work with a keyboard and with on-screen buttons.

## Features

- `WheelCollider` car physics with engine sound
- AI opponents that follow waypoints
- Countdown start and finish-line result screen
- Garage main menu, pause, restart and quit

## Controls

| Action | Input |
| --- | --- |
| Accelerate / reverse | W / S or up / down |
| Steer | A / D or left / right |
| Brake | On-screen brake button |

## Files

- `Assets/Scripts/PlayerCarController.cs` - player car physics, braking and sound
- `Assets/Scripts/OpponentCar.cs`, `Assets/Scripts/OpponentCarWaypoints.cs`, `Assets/Scripts/Waypoint.cs` - AI driving
- `Assets/Scripts/Timer.cs`, `Assets/Scripts/Finish.cs` - start countdown and finish line
- `Assets/Scripts/MainMenu.cs`, `Assets/Scripts/Menu.cs` - main and pause menus
- `Assets/Garage/Garage.unity` - main menu scene
- `Assets/Classical_city/scene_day.unity` - race scene

## Getting started

```bash
git clone https://github.com/DURKESH-KUMAR/City-Car-Racing-Game.git
cd City-Car-Racing-Game
git lfs pull
```

Large files are stored with [Git LFS](https://git-lfs.com/), so install it first.

1. Install Unity **6000.2.2f1** through Unity Hub.
2. In Unity Hub choose **Add project from disk** and select the project folder.
3. Open `Assets/Garage/Garage.unity` and press **Play**.

## Related project

[Nitro Rush](https://github.com/DURKESH-KUMAR/Nitro-Rush) is built from the same code and assets.

## Author

**Durkesh Kumar S** - [GitHub](https://github.com/DURKESH-KUMAR) | [LinkedIn](https://www.linkedin.com/in/durkeshkumar)
