// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class THoverCameraController : MonoBehaviour // TypeDefIndex: 2593
{

	// Fields
	private readonly string MouseHorizontalAxisName; // 0x20
	private readonly string MouseVerticalAxisName; // 0x28
	private readonly string MouseScrollAxisName; // 0x30
	public Transform TargetObject; // 0x38
	public float CurrentPanAngle; // 0x40
	public float CurrentTiltAngle; // 0x44
	public float CurrentDistance; // 0x48
	public float MinPanAngle; // 0x4C
	public float MaxPanAngle; // 0x50
	public float MinTiltAngle; // 0x54
	public float MaxTiltAngle; // 0x58
	public float PanMovementSensitivity; // 0x5C
	public float TiltMovementSensitivity; // 0x60
	public float DistanceMovementSensitivity; // 0x64
	public float UpOffset; // 0x68
	private Vector3 _lookAtPosition; // 0x6C

	// Methods

	// RVA: 0x241D53C Offset: 0x241D53C VA: 0x241D53C
	private void Start() { }

	// RVA: 0x241D640 Offset: 0x241D640 VA: 0x241D640
	private void Update() { }

	// RVA: 0x241D838 Offset: 0x241D838 VA: 0x241D838
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MouseButton // TypeDefIndex: 2592
{

	// Fields
	public int value__; // 0x0
	public const THoverCameraController.MouseButton Left = 0;
	public const THoverCameraController.MouseButton Right = 1;
	public const THoverCameraController.MouseButton Middle = 2;
	public const THoverCameraController.MouseButton None = 3;
}
