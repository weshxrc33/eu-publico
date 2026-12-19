// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarCameraMoveComp : MonoBehaviour // TypeDefIndex: 15903
{

	// Fields
	private Vector3 lerpstart; // 0x20
	private Vector3 lerpend; // 0x2C
	private float lerpbgstart; // 0x38
	private float lerpbgend; // 0x3C
	private Vector3 currentPos; // 0x40
	private float currentBgPos; // 0x4C
	private GameObject BgObj; // 0x50
	private GameObject CameraObj; // 0x58
	public float currentmovetime; // 0x60
	private bool IsMoving; // 0x64
	private float m_Movetime; // 0x68
	private float m_orignbg; // 0x6C
	private Vector3 m_orignpos; // 0x70

	// Methods

	// RVA: 0x1B3C9E0 Offset: 0x1B3C9E0 VA: 0x1B3C9E0
	public void SetOriginInfo(Vector3 prePos, float preBgSize, GameObject bgObj, GameObject camObj, float moveDuration = 1) { }

	// RVA: 0x1B3CAC8 Offset: 0x1B3CAC8 VA: 0x1B3CAC8
	public void SetSimpleLerpInfo(Vector3 start, Vector3 end, float bgstart, float bgend) { }

	// RVA: 0x1B3CBA4 Offset: 0x1B3CBA4 VA: 0x1B3CBA4
	public void SetMoveing() { }

	// RVA: 0x1B3CC0C Offset: 0x1B3CC0C VA: 0x1B3CC0C
	private void OnEnable() { }

	// RVA: 0x1B3CC60 Offset: 0x1B3CC60 VA: 0x1B3CC60
	private void OnDisable() { }

	// RVA: 0x1B3CE18 Offset: 0x1B3CE18 VA: 0x1B3CE18
	private void Update() { }

	// RVA: 0x1B3D1DC Offset: 0x1B3D1DC VA: 0x1B3D1DC
	public void .ctor() { }
}
