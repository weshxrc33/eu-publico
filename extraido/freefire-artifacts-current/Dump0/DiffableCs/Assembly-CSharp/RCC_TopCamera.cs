// Dll : Assembly-CSharp.dll
// Namespace: 
[AddComponentMenu("BoneCracker Games/Realistic Car Controller/Camera/Top Camera")]
public class RCC_TopCamera : MonoBehaviour // TypeDefIndex: 612
{

	// Fields
	public Transform playerCar; // 0x20
	private Rigidbody playerRigid; // 0x28
	private Camera cam; // 0x30
	public GameObject pivot; // 0x38
	public float distance; // 0x40
	private float distanceOffset; // 0x44
	public float maximumDistanceOffset; // 0x48
	private float targetFieldOfView; // 0x4C
	public float minimumOrtSize; // 0x50
	public float maximumOrtSize; // 0x54
	private Vector3 targetPosition; // 0x58
	private Vector3 pastFollowerPosition; // 0x64
	private Vector3 pastTargetPosition; // 0x70
	private float speed; // 0x7C

	// Properties
	public Transform _playerCar { get; set; }

	// Methods

	// RVA: 0x54EE5E4 Offset: 0x54EE5E4 VA: 0x54EE5E4
	public Transform get__playerCar() { }

	// RVA: 0x54EE5EC Offset: 0x54EE5EC VA: 0x54EE5EC
	public void set__playerCar(Transform value) { }

	// RVA: 0x54EE834 Offset: 0x54EE834 VA: 0x54EE834
	private void Awake() { }

	// RVA: 0x54EE614 Offset: 0x54EE614 VA: 0x54EE614
	private void GetPlayerCar() { }

	// RVA: 0x54EE898 Offset: 0x54EE898 VA: 0x54EE898
	public void SetPlayerCar(GameObject player) { }

	// RVA: 0x54EE8DC Offset: 0x54EE8DC VA: 0x54EE8DC
	private void Update() { }

	// RVA: 0x54EEC68 Offset: 0x54EEC68 VA: 0x54EEC68
	private Vector3 SmoothApproach(Vector3 pastPosition, Vector3 pastTargetPosition, Vector3 targetPosition, float delta) { }

	// RVA: 0x54EEEA0 Offset: 0x54EEEA0 VA: 0x54EEEA0
	public void .ctor() { }
}
