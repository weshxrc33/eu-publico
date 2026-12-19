// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[DisallowMultipleComponent]
public class HorseColliderOpt : MonoBehaviour // TypeDefIndex: 38601
{

	// Fields
	[Tooltip("use for 1p")]
	public Collider[] collidersFor1p; // 0x20
	[Tooltip("use for 3p")]
	public Collider[] collidersFor3p; // 0x28
	[Tooltip("collider effect")]
	public Collider[] collidersForEffect; // 0x30
	[SerializeField]
	[Tooltip("water effect")]
	private VehicleEffect[] collidersForWater; // 0x38
	[Tooltip("dust effect")]
	public Collider[] colliderForDust; // 0x40
	private bool isLocalPlayerDriver; // 0x48
	private bool hasDriver; // 0x49

	// Methods

	// RVA: 0x70E1B20 Offset: 0x70E1B20 VA: 0x70E1B20
	public void OnDriverGetOn(bool localPlayer) { }

	// RVA: 0x70E1CC8 Offset: 0x70E1CC8 VA: 0x70E1CC8
	public void OnDriverGetOff(bool localPlayer) { }

	// RVA: 0x70E1BE8 Offset: 0x70E1BE8 VA: 0x70E1BE8
	private void EnableColliders(Collider[] colliders, bool enabled) { }

	// RVA: 0x70E1D84 Offset: 0x70E1D84 VA: 0x70E1D84
	public void OnAwake() { }

	// RVA: 0x70E1EC8 Offset: 0x70E1EC8 VA: 0x70E1EC8
	public void SetEnterLevelTrigger(string tag, bool enter) { }

	// RVA: 0x70E2044 Offset: 0x70E2044 VA: 0x70E2044
	public void .ctor() { }
}
