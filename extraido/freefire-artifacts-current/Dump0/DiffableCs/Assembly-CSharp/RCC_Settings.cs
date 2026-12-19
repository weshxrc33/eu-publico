// Dll : Assembly-CSharp.dll
// Namespace: 
public class RCC_Settings // TypeDefIndex: 611
{

	// Fields
	public static RCC_Settings instance; // 0x0
	public bool overrideFixedTimeStep; // 0x10
	[Range(0.005, 0.06)]
	public float fixedTimeStep; // 0x14
	[Range(0.5, 20)]
	public float maxAngularVelocity; // 0x18
	public RCC_Settings.BehaviorType behaviorType; // 0x1C
	public bool useFixedWheelColliders; // 0x20
	public RCC_Settings.ControllerType controllerType; // 0x24
	public string verticalInput; // 0x28
	public string horizontalInput; // 0x30
	public KeyCode handbrakeKB; // 0x38
	public KeyCode changeCameraKB; // 0x3C
	public KeyCode enterExitVehicleKB; // 0x40
	public bool useAutomaticGear; // 0x44
	public bool keepEnginesAlive; // 0x45
	public bool autoReverse; // 0x46
	public GameObject contactParticles; // 0x48
	public RCC_Settings.Units units; // 0x50
	public bool useTelemetry; // 0x54
	public bool useAccelerometerForSteering; // 0x55
	public bool useSteeringWheelForSteering; // 0x56
	public float UIButtonSensitivity; // 0x58
	public float UIButtonGravity; // 0x5C
	public float gyroSensitivity; // 0x60
	public bool useLightsAsVertexLights; // 0x64
	public bool useLightProjectorForLightingEffect; // 0x65
	public string RCCLayer; // 0x68
	public string RCCTag; // 0x70
	public bool tagAllChildrenGameobjects; // 0x78
	public GameObject chassisJoint; // 0x80
	public GameObject exhaustGas; // 0x88
	public GameObject projector; // 0x90
	public LayerMask projectorIgnoreLayer; // 0x98
	public GameObject headLights; // 0xA0
	public GameObject brakeLights; // 0xA8
	public GameObject reverseLights; // 0xB0
	public GameObject indicatorLights; // 0xB8
	public GameObject mirrors; // 0xC0
	public bool dontUseAnyParticleEffects; // 0xC8
	public bool dontUseChassisJoint; // 0xC9
	public bool dontUseSkidmarks; // 0xCA
	public bool foldGeneralSettings; // 0xCB
	public bool foldControllerSettings; // 0xCC
	public bool foldUISettings; // 0xCD
	public bool foldWheelPhysics; // 0xCE
	public bool foldSFX; // 0xCF
	public bool foldOptimization; // 0xD0

	// Properties
	public static RCC_Settings Instance { get; }

	// Methods

	// RVA: 0x54E7F7C Offset: 0x54E7F7C VA: 0x54E7F7C
	public static RCC_Settings get_Instance() { }

	// RVA: 0x54EE50C Offset: 0x54EE50C VA: 0x54EE50C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BehaviorType // TypeDefIndex: 608
{

	// Fields
	public int value__; // 0x0
	public const RCC_Settings.BehaviorType Simulator = 0;
	public const RCC_Settings.BehaviorType Racing = 1;
	public const RCC_Settings.BehaviorType SemiArcade = 2;
	public const RCC_Settings.BehaviorType Drift = 3;
	public const RCC_Settings.BehaviorType Fun = 4;
	public const RCC_Settings.BehaviorType Custom = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ControllerType // TypeDefIndex: 609
{

	// Fields
	public int value__; // 0x0
	public const RCC_Settings.ControllerType Keyboard = 0;
	public const RCC_Settings.ControllerType Mobile = 1;
	public const RCC_Settings.ControllerType Custom = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Units // TypeDefIndex: 610
{

	// Fields
	public int value__; // 0x0
	public const RCC_Settings.Units KMH = 0;
	public const RCC_Settings.Units MPH = 1;
}
