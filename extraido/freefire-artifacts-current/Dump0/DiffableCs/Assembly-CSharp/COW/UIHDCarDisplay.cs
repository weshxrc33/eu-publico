// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHDCarDisplay : MonoBehaviour, IUIModelDataChangeObserver // TypeDefIndex: 16851
{

	// Fields
	private const string MODELROOTNAME = "HomeRoom_Mobile_Platform_Dummy";
	private const string VEHICLEOOTNAME = "HomeRoom_Mobile_Platform_Dummy01";
	[SerializeField]
	private Transform m_LogicRoot; // 0x20
	[SerializeField]
	private GameObject m_ModelRoot; // 0x28
	[SerializeField]
	private GameObject m_VehicleEquipedVFX; // 0x30
	[SerializeField]
	private GameObject m_VehicleCollider; // 0x38
	[SerializeField]
	private Transform m_LogicBind; // 0x40
	[SerializeField]
	private Transform m_VehicleBind; // 0x48
	private Animator m_Animator; // 0x50
	private Transform m_VehicleTrans; // 0x58
	private uint m_CurrentVehicleSkinID; // 0x60
	private uint m_NeedEquipVehicleSkinID; // 0x64
	private float m_CurrentVehicleRotate; // 0x68
	private const string HDVEHICLEDISPLAYANGLE = "HDVEHICLEDISPLAYANGLE_";
	private bool m_VehicleAbReady; // 0x6C

	// Methods

	// RVA: 0x1F69994 Offset: 0x1F69994 VA: 0x1F69994
	private void Awake() { }

	// RVA: 0x1F6A1FC Offset: 0x1F6A1FC VA: 0x1F6A1FC
	private void OnDestroy() { }

	// RVA: 0x1F6A470 Offset: 0x1F6A470 VA: 0x1F6A470
	public void StartPlay() { }

	// RVA: 0x1F6A560 Offset: 0x1F6A560 VA: 0x1F6A560
	public void OnVehicleInit() { }

	// RVA: 0x1F6A620 Offset: 0x1F6A620 VA: 0x1F6A620
	public void ShowVehicleSkinOrDefault(uint vehicleSkinId, bool needSFX = false, bool useSavedRotate = false) { }

	// RVA: 0x1F6B278 Offset: 0x1F6B278 VA: 0x1F6B278
	public void EquipDefaultVehicle() { }

	// RVA: 0x1F6AAD8 Offset: 0x1F6AAD8 VA: 0x1F6AAD8
	public void EquipVehicleSkin(VehicleSkinData info, bool needSFX = false) { }

	// RVA: 0x1F6A928 Offset: 0x1F6A928 VA: 0x1F6A928
	public void DeEquipVehicleSkin() { }

	// RVA: 0x1F6B8C0 Offset: 0x1F6B8C0 VA: 0x1F6B8C0
	private void RemoveVehicle() { }

	// RVA: 0x1F6B940 Offset: 0x1F6B940 VA: 0x1F6B940
	private void ChangeVehicle(VehicleSkinData ctx) { }

	// RVA: 0x1F6A828 Offset: 0x1F6A828 VA: 0x1F6A828
	private float GetVehicleRotate() { }

	// RVA: 0x1F6BA60 Offset: 0x1F6BA60 VA: 0x1F6BA60
	private void RefreshVehicleSkin() { }

	// RVA: 0x1F6BBD0 Offset: 0x1F6BBD0 VA: 0x1F6BBD0
	public void SetVehicleRotate() { }

	// RVA: 0x1F69F14 Offset: 0x1F69F14 VA: 0x1F69F14
	private void InitDisplayObjectInputHandler() { }

	// RVA: 0x1F6BE24 Offset: 0x1F6BE24 VA: 0x1F6BE24
	public void SetCarDisplayClickState(bool flag) { }

	// RVA: 0x1F6B7C0 Offset: 0x1F6B7C0 VA: 0x1F6B7C0
	private void ChangeLayer(Transform trans, string layerName) { }

	// RVA: 0x1F6BF18 Offset: 0x1F6BF18 VA: 0x1F6BF18 Slot: 4
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F6BFD0 Offset: 0x1F6BFD0 VA: 0x1F6BFD0 Slot: 5
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F6C05C Offset: 0x1F6C05C VA: 0x1F6C05C
	public void .ctor() { }
}
