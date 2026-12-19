// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIPresetSideLoadoutItemController : UIBaseLoadoutItemController // TypeDefIndex: 23022
{

	// Fields
	public Action LoadoutItemBtnAction; // 0x150
	private UILoadoutV2GuideController m_GuideController; // 0x158
	private UIPresetSideLoadoutItemView m_View; // 0x160
	private const string LOADOUT_SIDE_GUIDE = "LOADOUT_SIDE_GUIDE";
	private UILockController m_LockCtrl; // 0x168

	// Methods

	// RVA: 0x3D80DDC Offset: 0x3D80DDC VA: 0x3D80DDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D80E88 Offset: 0x3D80E88 VA: 0x3D80E88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D8119C Offset: 0x3D8119C VA: 0x3D8119C Slot: 56
	protected override void InitView() { }

	// RVA: 0x3D80FF4 Offset: 0x3D80FF4 VA: 0x3D80FF4
	private void ShowLoadoutV2Guide() { }

	// RVA: 0x3D81448 Offset: 0x3D81448 VA: 0x3D81448
	private void OnLoadOutClick() { }

	// RVA: 0x3D8162C Offset: 0x3D8162C VA: 0x3D8162C Slot: 57
	public override void SetData(uint id, bool isV2Open = false, uint loadoutV2Id = 0) { }

	// RVA: 0x3D818F0 Offset: 0x3D818F0 VA: 0x3D818F0
	private void OnClickMask() { }

	// RVA: 0x3D819A0 Offset: 0x3D819A0 VA: 0x3D819A0
	public void SetLoadoutBannedStatus(bool isShow) { }

	// RVA: 0x3D81A14 Offset: 0x3D81A14 VA: 0x3D81A14
	public UIButton GetGuideButton() { }

	// RVA: 0x3D81A7C Offset: 0x3D81A7C VA: 0x3D81A7C
	public void .ctor() { }

	// RVA: 0x3D81A84 Offset: 0x3D81A84 VA: 0x3D81A84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D81A8C Offset: 0x3D81A8C VA: 0x3D81A8C
	public void <>iFixBaseProxy_InitView() { }

	// RVA: 0x3D81A94 Offset: 0x3D81A94 VA: 0x3D81A94
	public void <>iFixBaseProxy_SetData(uint P0, bool P1, uint P2) { }
}
