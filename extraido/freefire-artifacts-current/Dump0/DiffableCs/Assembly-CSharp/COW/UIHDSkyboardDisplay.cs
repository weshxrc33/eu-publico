// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHDSkyboardDisplay : MonoBehaviour, IUIModelDataChangeObserver // TypeDefIndex: 16870
{

	// Fields
	[SerializeField]
	private Transform m_SkyboardRoot; // 0x20
	[SerializeField]
	private GameObject m_SkyboardCollider; // 0x28
	[SerializeField]
	private GameObject m_SkyboardEquipedVFX; // 0x30
	private Transform m_SkyboardTrans; // 0x38
	private uint m_currentSkyboardDelaycall; // 0x40
	private uint m_CurrentSkyboardSkinID; // 0x44
	private uint m_NeedEquipSkyboardSkinID; // 0x48
	private float m_CurrentSkyboardRotate; // 0x4C
	private bool m_SkyBoardAbReady; // 0x50
	private const string HDSKYBOARDDISPLAYANGLE = "HDSKYBOARDDISPLAYANGLE_";
	private static uint NoneSkyboardSkinID; // 0x0

	// Methods

	// RVA: 0x1F77980 Offset: 0x1F77980 VA: 0x1F77980
	private void Awake() { }

	// RVA: 0x1F77EE4 Offset: 0x1F77EE4 VA: 0x1F77EE4
	private void OnDestroy() { }

	// RVA: 0x1F78158 Offset: 0x1F78158 VA: 0x1F78158
	public void OnSkyboardInit() { }

	// RVA: 0x1F785E8 Offset: 0x1F785E8 VA: 0x1F785E8
	public void EquipSkyboardSkin(SkyboardData skyboardInfo, bool needSFX = false) { }

	// RVA: 0x1F78FBC Offset: 0x1F78FBC VA: 0x1F78FBC
	public void EquipDefaultSkyboard() { }

	// RVA: 0x1F78438 Offset: 0x1F78438 VA: 0x1F78438
	public void DeEquipSkyboardSkin() { }

	// RVA: 0x1F79888 Offset: 0x1F79888 VA: 0x1F79888
	private void RemoveSkyboard() { }

	// RVA: 0x1F79908 Offset: 0x1F79908 VA: 0x1F79908
	private void ChangeSkyboard(UiHdChangeLobbySkyboardContext ctx) { }

	// RVA: 0x1F78338 Offset: 0x1F78338 VA: 0x1F78338
	private float GetSkyboardRotate() { }

	// RVA: 0x1F79A70 Offset: 0x1F79A70 VA: 0x1F79A70
	private void RefreshSkyBoard() { }

	// RVA: 0x1F77BFC Offset: 0x1F77BFC VA: 0x1F77BFC
	private void InitDisplayObjectInputHandler() { }

	// RVA: 0x1F79C74 Offset: 0x1F79C74 VA: 0x1F79C74
	public void SetSkyboardRotate() { }

	// RVA: 0x1F79E00 Offset: 0x1F79E00 VA: 0x1F79E00
	public void SetSkyboardDisplayClickState(bool flag) { }

	// RVA: 0x1F79788 Offset: 0x1F79788 VA: 0x1F79788
	private void ChangeLayer(Transform trans, string layerName) { }

	// RVA: 0x1F79EF4 Offset: 0x1F79EF4 VA: 0x1F79EF4 Slot: 4
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F7A028 Offset: 0x1F7A028 VA: 0x1F7A028 Slot: 5
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F7A0B4 Offset: 0x1F7A0B4 VA: 0x1F7A0B4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F7A0BC Offset: 0x1F7A0BC VA: 0x1F7A0BC
	private void <EquipSkyboardSkin>b__14_0() { }
}
