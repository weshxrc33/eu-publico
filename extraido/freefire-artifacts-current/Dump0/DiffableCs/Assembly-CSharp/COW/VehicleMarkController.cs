// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class VehicleMarkController : MonoBehaviour // TypeDefIndex: 13648
{

	// Fields
	private LevelVehicle m_BindVehicle; // 0x20
	private Func<bool> m_ShowCond; // 0x28
	private Camera m_mainCamera; // 0x30
	private Vector3 m_invisiblePos; // 0x38
	public Vector3 scaleOrg; // 0x44
	public float FixedSize; // 0x50
	public float MinScale; // 0x54
	public float MaxScale; // 0x58
	private Vector3 m_TargetPos; // 0x5C

	// Methods

	// RVA: 0x64D9594 Offset: 0x64D9594 VA: 0x64D9594
	private void Awake() { }

	// RVA: 0x64D9608 Offset: 0x64D9608 VA: 0x64D9608
	public void SetScaleOrg(float x, float y, float z) { }

	// RVA: 0x64D9694 Offset: 0x64D9694 VA: 0x64D9694
	public void BindVehicle(LevelVehicle lvVehicle, Func<bool> cond) { }

	// RVA: 0x64D9720 Offset: 0x64D9720 VA: 0x64D9720
	protected Vector3 TargetPosition() { }

	// RVA: 0x64D99A8 Offset: 0x64D99A8 VA: 0x64D99A8
	private void LateUpdate() { }

	// RVA: 0x64D9C8C Offset: 0x64D9C8C VA: 0x64D9C8C
	public void .ctor() { }
}
