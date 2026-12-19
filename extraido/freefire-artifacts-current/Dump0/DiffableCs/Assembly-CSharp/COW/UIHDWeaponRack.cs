// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHDWeaponRack : MonoBehaviour, IUIModelDataChangeObserver // TypeDefIndex: 16883
{

	// Fields
	private const string MODELROOTNAME = "HomeRoom_WeaponAll";
	[SerializeField]
	private Transform m_LogicRoot; // 0x20
	[SerializeField]
	private GameObject m_ModelRoot; // 0x28
	[SerializeField]
	private Transform[] m_WeaponSlot; // 0x30
	[SerializeField]
	private GameObject[] m_WeaponOnSlotVFX; // 0x38
	[SerializeField]
	private GameObject[] m_WeaponEquipedVFX; // 0x40
	[SerializeField]
	private GameObject m_WeaponRackCollider; // 0x48
	[SerializeField]
	private Transform m_LogicBind; // 0x50
	private Animator m_Animator; // 0x58
	private Transform[] m_Weapons; // 0x60
	private bool[] m_WeaponNeedRefresh; // 0x68
	private uint[] m_NeedEquipWeaponSkinIds; // 0x70
	private HashSet<uint> m_HDWeaponHideScabbardIDs; // 0x78

	// Methods

	// RVA: 0x1F859A8 Offset: 0x1F859A8 VA: 0x1F859A8
	private void Awake() { }

	// RVA: 0x1F85F70 Offset: 0x1F85F70 VA: 0x1F85F70
	private void OnDestroy() { }

	// RVA: 0x1F85868 Offset: 0x1F85868 VA: 0x1F85868
	public void StartPlay() { }

	// RVA: 0x1F8632C Offset: 0x1F8632C VA: 0x1F8632C
	private void OnWeaponShowInGunDoor(UiOnAddLobbyweaponContext ctx) { }

	// RVA: 0x1F86FDC Offset: 0x1F86FDC VA: 0x1F86FDC
	private void OnSwitchWeapons(int lastSlot, int slot) { }

	// RVA: 0x1F87748 Offset: 0x1F87748 VA: 0x1F87748
	public void OnWeaponInit() { }

	// RVA: 0x1F88630 Offset: 0x1F88630 VA: 0x1F88630
	private void OnRemoveSlotWeapon(int slot) { }

	// RVA: 0x1F8869C Offset: 0x1F8869C VA: 0x1F8869C
	private void OnDeleteSlotWeapon(int slot) { }

	// RVA: 0x1F86540 Offset: 0x1F86540 VA: 0x1F86540
	public void SetSlotWeapon(int slot, WeaponSkinData skin) { }

	// RVA: 0x1F88950 Offset: 0x1F88950 VA: 0x1F88950
	private Transform FindTransformInChildren(Transform root, string name) { }

	// RVA: 0x1F88AFC Offset: 0x1F88AFC VA: 0x1F88AFC
	private void OnWeaponOnSlot(int slot) { }

	// RVA: 0x1F88C30 Offset: 0x1F88C30 VA: 0x1F88C30
	private void OnWeaponLeaveSlot(int slot) { }

	// RVA: 0x1F88D64 Offset: 0x1F88D64 VA: 0x1F88D64
	public void ClearWeaponVFX() { }

	// RVA: 0x1F87A44 Offset: 0x1F87A44 VA: 0x1F87A44
	private bool IsWeaponOnRack() { }

	// RVA: 0x1F87BF4 Offset: 0x1F87BF4 VA: 0x1F87BF4
	public void EquipDefaultWeapon() { }

	// RVA: 0x1F88F18 Offset: 0x1F88F18 VA: 0x1F88F18
	public void CleanWeaponRack() { }

	// RVA: 0x1F890F8 Offset: 0x1F890F8 VA: 0x1F890F8
	public void DeEquipDefaultWeapon() { }

	// RVA: 0x1F891CC Offset: 0x1F891CC VA: 0x1F891CC
	public void SetWeaponRackClickState(bool flag) { }

	// RVA: 0x1F88850 Offset: 0x1F88850 VA: 0x1F88850
	private void ChangeLayer(Transform trans, string layerName) { }

	// RVA: 0x1F892C0 Offset: 0x1F892C0 VA: 0x1F892C0 Slot: 4
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F895F0 Offset: 0x1F895F0 VA: 0x1F895F0 Slot: 5
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F8967C Offset: 0x1F8967C VA: 0x1F8967C
	public void OnApplicationFocus(bool hasFocus) { }

	// RVA: 0x1F896F4 Offset: 0x1F896F4 VA: 0x1F896F4
	public void .ctor() { }
}
