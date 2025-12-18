# Stress System
A stress/trauma system for Unity that provides camera shake, object shake, and gamepad vibration effects. Useful for adding impact feedback and screen shake to your games.

## Features
- **IStressReceiver**: Interface for objects that can receive stress input to trigger effects.
- **MonoBehaviorStressReceiver**: Abstract MonoBehaviour base class implementing IStressReceiver for easy component creation.
- **ObjectShakeStressReceiver**: Applies shake effects to GameObjects using Perlin noise for smooth, natural-looking camera or object shake with configurable angular and translation shake parameters.
- **GamePadShakeStressReceiver**: Triggers gamepad vibration/rumble effects when stress is induced (requires Unity Input System).

## Installation
To install this package, you can use the Unity Package Manager. To do so, open the Unity Package Manager and click on the `+` button in the top left corner. Then select `Add package from git URL...` and enter the following URL:

```
https://github.com/AwesomeProjectionGames/StressSystem.git
```

Or you can manually add the following line to your `manifest.json` file located in your project's `Packages` directory.

```json
{
  "dependencies": {
    "com.awesomeprojection.stresssystem": "https://github.com/AwesomeProjectionGames/StressSystem.git"
  }
}
```

## Usage

### Object/Camera Shake
Attach the `ObjectShakeStressReceiver` component to a camera or any GameObject you want to shake:

```csharp
// Get the stress receiver component
var shakeReceiver = GetComponent<ObjectShakeStressReceiver>();

// Induce stress (0-1 range) to trigger shake
shakeReceiver.InduceStress(0.5f);
```

Configure the shake parameters in the Inspector:
- **Trauma Exponent**: Controls how the shake intensity fades out
- **Maximum Angular Shake**: Maximum rotation shake in euler angles
- **Maximum Translation Shake**: Maximum position offset during shake

### Gamepad Vibration
Attach the `GamePadShakeStressReceiver` component to trigger gamepad rumble:

```csharp
var vibrationReceiver = GetComponent<GamePadShakeStressReceiver>();
vibrationReceiver.InduceStress(0.8f); // Triggers vibration with intensity and duration based on stress value
```

**Note**: Gamepad vibration requires the Unity Input System package to be installed and enabled.

### Custom Stress Receivers
Create your own stress receivers by implementing `IStressReceiver` or extending `MonoBehaviorStressReceiver`:

```csharp
public class MyCustomStressReceiver : MonoBehaviorStressReceiver
{
    public override void InduceStress(float stress)
    {
        // Your custom stress effect implementation
    }
}
```
