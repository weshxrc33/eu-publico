// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MiniMapVehicleHorse : MonoBehaviour // TypeDefIndex: 24470
{

	// Fields
	public UISprite vehicleIcon; // 0x20
	private HPJELKMOJNF m_subType; // 0x28

	// Methods

	// RVA: 0x43D0B0C Offset: 0x43D0B0C VA: 0x43D0B0C
	public bool NeedRotationWithPlayer() { }

	// RVA: 0x43D0C18 Offset: 0x43D0C18 VA: 0x43D0C18
	private bool IsMountableAni() { }

	// RVA: 0x43D0C78 Offset: 0x43D0C78 VA: 0x43D0C78
	public bool IsActive() { }

	// RVA: 0x43D0CE8 Offset: 0x43D0CE8 VA: 0x43D0CE8
	public void SetActive(bool active) { }

	// RVA: 0x43D0D58 Offset: 0x43D0D58 VA: 0x43D0D58
	public void SetMapTransform(Vector3 localPosition, Quaternion localRotation, Vector3 localScale, Quaternion mapIconRotation) { }

	// RVA: 0x43D0ED8 Offset: 0x43D0ED8 VA: 0x43D0ED8
	public void SetMapScale(Vector3 localScale) { }

	// RVA: 0x43D0F7C Offset: 0x43D0F7C VA: 0x43D0F7C
	public void SetMapRotation(Quaternion localRotation) { }

	// RVA: 0x43D104C Offset: 0x43D104C VA: 0x43D104C
	public void SetMapIconRotation(Quaternion mapIconRotation) { }

	// RVA: 0x43D1124 Offset: 0x43D1124 VA: 0x43D1124
	public Transform GetSpawnParent() { }

	// RVA: 0x43D1194 Offset: 0x43D1194 VA: 0x43D1194
	public void SetIconColor(Color color, bool isTeamMate = false) { }

	// RVA: 0x43D12CC Offset: 0x43D12CC VA: 0x43D12CC
	public void SetIconSpriteNameTeammate(string spriteName, uint subType) { }

	// RVA: 0x43D13C0 Offset: 0x43D13C0 VA: 0x43D13C0
	private void SetIconSpriteName(string spriteName) { }

	// RVA: 0x43D14D8 Offset: 0x43D14D8 VA: 0x43D14D8
	public void DestroySelf() { }

	// RVA: 0x43D1598 Offset: 0x43D1598 VA: 0x43D1598
	public void SetNearestVehicleIcon(string mapIcon, uint subType) { }

	// RVA: 0x43D1690 Offset: 0x43D1690 VA: 0x43D1690
	public void SetLastVehicleIcon(LDDOLCACKHH vehicledata, string mapIcon, Color flyVehicleColor) { }

	// RVA: 0x43CF294 Offset: 0x43CF294 VA: 0x43CF294
	public void SetVehicleIcon(uint subType) { }

	// RVA: 0x43D1868 Offset: 0x43D1868 VA: 0x43D1868
	public void .ctor() { }
}
