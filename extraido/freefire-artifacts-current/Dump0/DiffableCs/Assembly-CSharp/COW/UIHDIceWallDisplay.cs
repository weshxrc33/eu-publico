// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHDIceWallDisplay : MonoBehaviour, IUIModelDataChangeObserver // TypeDefIndex: 16855
{

	// Fields
	private const string MODELROOTNAME = "HomeRoom_Rotating_Table";
	public Transform m_LogicRoot; // 0x20
	public GameObject m_ModelRoot; // 0x28
	[SerializeField]
	private Transform m_IceWallRoot; // 0x30
	[SerializeField]
	private GameObject m_IceWallCollider; // 0x38
	[SerializeField]
	private GameObject m_IceWallEquipedVFX; // 0x40
	private Transform m_IceTrans; // 0x48
	private uint m_currenticedalaycall; // 0x50
	private uint m_CurrentIceWallSkinID; // 0x54
	private uint m_NeedEquipIceWallSkinID; // 0x58
	private float m_CurrentIceWallRotate; // 0x5C
	private const string HDIceWallDISPLAYANGLE = "HDIceWallDISPLAYANGLE_";
	private bool m_IceWallAbReady; // 0x60
	private PrimePrivilegeIceWallUI m_PrimeIceWallUI; // 0x68

	// Methods

	// RVA: 0x1F6D33C Offset: 0x1F6D33C VA: 0x1F6D33C
	private void Awake() { }

	// RVA: 0x1F6D9DC Offset: 0x1F6D9DC VA: 0x1F6D9DC
	private void OnDestroy() { }

	// RVA: 0x1F6DC88 Offset: 0x1F6DC88 VA: 0x1F6DC88
	public void OnIceWallInit() { }

	// RVA: 0x1F6E12C Offset: 0x1F6E12C VA: 0x1F6E12C
	public void EquipIceWallSkin(WeaponSkinData info, bool needSFX = false) { }

	// RVA: 0x1F6F388 Offset: 0x1F6F388 VA: 0x1F6F388
	private void TryAddPrimeSpriteToPrimePrivilege(GameObject go) { }

	// RVA: 0x1F6F5AC Offset: 0x1F6F5AC VA: 0x1F6F5AC
	private void RefreshPrimeIconForIceWall() { }

	// RVA: 0x1F6DF7C Offset: 0x1F6DF7C VA: 0x1F6DF7C
	public void DeEquipIceWallSkin() { }

	// RVA: 0x1F6F6DC Offset: 0x1F6F6DC VA: 0x1F6F6DC
	private void RemoveIceWall() { }

	// RVA: 0x1F6F75C Offset: 0x1F6F75C VA: 0x1F6F75C
	private void ChangeIceWall(WeaponSkinData ctx) { }

	// RVA: 0x1F6EBD0 Offset: 0x1F6EBD0 VA: 0x1F6EBD0
	public void EquipDefaultIceWall() { }

	// RVA: 0x1F6DE7C Offset: 0x1F6DE7C VA: 0x1F6DE7C
	private float GetIceWallRotate() { }

	// RVA: 0x1F6F8BC Offset: 0x1F6F8BC VA: 0x1F6F8BC
	private void RefreshIceWall() { }

	// RVA: 0x1F6D6F4 Offset: 0x1F6D6F4 VA: 0x1F6D6F4
	private void InitDisplayObjectInputHandler() { }

	// RVA: 0x1F6FAC0 Offset: 0x1F6FAC0 VA: 0x1F6FAC0
	public void SetIceWallRotate() { }

	// RVA: 0x1F6FC4C Offset: 0x1F6FC4C VA: 0x1F6FC4C
	public void SetIceWallDisplayClickState(bool flag) { }

	// RVA: 0x1F6F4AC Offset: 0x1F6F4AC VA: 0x1F6F4AC
	private void ChangeLayer(Transform trans, string layerName) { }

	// RVA: 0x1F6FD40 Offset: 0x1F6FD40 VA: 0x1F6FD40 Slot: 4
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F6FEBC Offset: 0x1F6FEBC VA: 0x1F6FEBC Slot: 5
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F6FF78 Offset: 0x1F6FF78 VA: 0x1F6FF78
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F6FF80 Offset: 0x1F6FF80 VA: 0x1F6FF80
	private void <EquipIceWallSkin>b__17_0() { }
}
