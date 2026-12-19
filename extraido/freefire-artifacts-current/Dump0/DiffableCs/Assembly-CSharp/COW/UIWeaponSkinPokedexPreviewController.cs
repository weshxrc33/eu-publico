// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWeaponSkinPokedexPreviewController : UIPreviewPopUpWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23879
{

	// Fields
	private UIWeaponSkinPokedexPreviewView m_View; // 0x118
	private uint m_WeaponSkinId; // 0x120
	private uint m_WeaponId; // 0x124
	private WeaponSkinData m_WeaponSkinData; // 0x128
	private UIModelCollection m_ModelCollection; // 0x130

	// Methods

	// RVA: 0x417B52C Offset: 0x417B52C VA: 0x417B52C
	public static ResourceID GetResourceID() { }

	// RVA: 0x417B5D8 Offset: 0x417B5D8 VA: 0x417B5D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x417B998 Offset: 0x417B998 VA: 0x417B998 Slot: 97
	protected override bool NeedForceBGBlur() { }

	// RVA: 0x417B9F8 Offset: 0x417B9F8 VA: 0x417B9F8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x417BAC4 Offset: 0x417BAC4 VA: 0x417BAC4 Slot: 76
	public override void OnNavigationClosed() { }

	// RVA: 0x417BB34 Offset: 0x417BB34 VA: 0x417BB34
	public void SetPreviewInfo(uint itemID, BaseItemInfo itemInfo) { }

	// RVA: 0x417BF0C Offset: 0x417BF0C VA: 0x417BF0C
	private void RefreshZoomBtn() { }

	// RVA: 0x417C038 Offset: 0x417C038 VA: 0x417C038
	private void OnEquipBtnClick() { }

	// RVA: 0x417C1D4 Offset: 0x417C1D4 VA: 0x417C1D4
	private bool IsWeaponSkinExpired() { }

	// RVA: 0x417BC88 Offset: 0x417BC88 VA: 0x417BC88
	private void RefreshEquipBtn() { }

	// RVA: 0x417C3D4 Offset: 0x417C3D4 VA: 0x417C3D4
	private void SetEquipBtnActive(bool wantActive) { }

	// RVA: 0x417C2F4 Offset: 0x417C2F4 VA: 0x417C2F4
	private bool CanShowEquipBtn() { }

	// RVA: 0x417C49C Offset: 0x417C49C VA: 0x417C49C Slot: 113
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x417C568 Offset: 0x417C568 VA: 0x417C568 Slot: 114
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x417C5F4 Offset: 0x417C5F4 VA: 0x417C5F4 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x417C654 Offset: 0x417C654 VA: 0x417C654 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x417C6B4 Offset: 0x417C6B4 VA: 0x417C6B4 Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x417C71C Offset: 0x417C71C VA: 0x417C71C
	public void .ctor() { }

	// RVA: 0x417C724 Offset: 0x417C724 VA: 0x417C724
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x417C72C Offset: 0x417C72C VA: 0x417C72C
	public bool <>iFixBaseProxy_NeedForceBGBlur() { }

	// RVA: 0x417C734 Offset: 0x417C734 VA: 0x417C734
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x417C73C Offset: 0x417C73C VA: 0x417C73C
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x417C744 Offset: 0x417C744 VA: 0x417C744
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
