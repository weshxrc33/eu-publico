// Dll : Assembly-CSharp.dll
// Namespace: 
public class RCC_Camera : MonoBehaviour // TypeDefIndex: 602
{

	// Fields
	public Transform playerCar; // 0x20
	private Rigidbody playerRigid; // 0x28
	private Camera cam; // 0x30
	public GameObject pivot; // 0x38
	private GameObject boundCenter; // 0x40
	public RCC_Camera.CameraMode cameraMode; // 0x48
	public float distance; // 0x4C
	public float height; // 0x50
	private float heightDamping; // 0x54
	private float rotationDamping; // 0x58
	public float targetFieldOfView; // 0x5C
	public float minimumFOV; // 0x60
	public float maximumFOV; // 0x64
	public float hoodCameraFOV; // 0x68
	public float wheelCameraFOV; // 0x6C
	public float maximumTilt; // 0x70
	private float tiltAngle; // 0x74
	internal int cameraSwitchCount; // 0x78
	private Vector3 targetPosition; // 0x7C
	private float speed; // 0x88
	private Vector3 localVector; // 0x8C
	private Vector3 collisionPos; // 0x98
	private Quaternion collisionRot; // 0xA4
	private float index; // 0xB4

	// Properties
	public Transform _playerCar { get; set; }

	// Methods

	// RVA: 0x54E6110 Offset: 0x54E6110 VA: 0x54E6110
	public Transform get__playerCar() { }

	// RVA: 0x54E6118 Offset: 0x54E6118 VA: 0x54E6118
	public void set__playerCar(Transform value) { }

	// RVA: 0x54E6460 Offset: 0x54E6460 VA: 0x54E6460
	private void Awake() { }

	// RVA: 0x54E6140 Offset: 0x54E6140 VA: 0x54E6140
	private void GetPlayerCar() { }

	// RVA: 0x54E6598 Offset: 0x54E6598 VA: 0x54E6598
	public void SetPlayerCar(GameObject player) { }

	// RVA: 0x54E65DC Offset: 0x54E65DC VA: 0x54E65DC
	private void Update() { }

	// RVA: 0x54E6808 Offset: 0x54E6808 VA: 0x54E6808
	private void LateUpdate() { }

	// RVA: 0x54E690C Offset: 0x54E690C VA: 0x54E690C
	private void TPS() { }

	// RVA: 0x54E72F0 Offset: 0x54E72F0 VA: 0x54E72F0
	public void Collision(Collision collision) { }

	// RVA: 0x54E7704 Offset: 0x54E7704 VA: 0x54E7704
	public void FixShake() { }

	[IteratorStateMachine]
	// RVA: 0x54E7760 Offset: 0x54E7760 VA: 0x54E7760
	private IEnumerator FixShakeDelayed() { }

	// RVA: 0x54E7804 Offset: 0x54E7804 VA: 0x54E7804
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CameraMode // TypeDefIndex: 600
{

	// Fields
	public int value__; // 0x0
	public const RCC_Camera.CameraMode TPS = 0;
	public const RCC_Camera.CameraMode FPS = 1;
	public const RCC_Camera.CameraMode WHEEL = 2;
	public const RCC_Camera.CameraMode FIXED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <FixShakeDelayed>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 601
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public RCC_Camera <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x54E77D8 Offset: 0x54E77D8 VA: 0x54E77D8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x54E7898 Offset: 0x54E7898 VA: 0x54E7898 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x54E789C Offset: 0x54E789C VA: 0x54E789C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x54E7AA4 Offset: 0x54E7AA4 VA: 0x54E7AA4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x54E7AAC Offset: 0x54E7AAC VA: 0x54E7AAC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x54E7AEC Offset: 0x54E7AEC VA: 0x54E7AEC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
