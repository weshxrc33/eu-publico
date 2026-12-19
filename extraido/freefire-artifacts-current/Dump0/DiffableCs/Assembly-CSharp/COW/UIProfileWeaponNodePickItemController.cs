// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIProfileWeaponNodePickItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23162
{

	// Fields
	private WeaponPowerTitleRecordInfo m_TitleInfo; // 0xC8
	private UIProfileWeaponNodePickItemController.UIProfileWeaponPowerTitleController m_WeaponPowerTitleController; // 0xD0
	private UIProfileWeaponNodeController m_ProfileWeaponNodeController; // 0xD8
	private UIModelProfile m_ModelProfile; // 0xE0
	private UIModelWeaponProficiency m_ModelWeaponProficiency; // 0xE8
	private UIModelCollection m_ModelCollection; // 0xF0
	private UIModelInventory m_ModelInventory; // 0xF8
	private UIModelWeaponPower m_ModelWeaponPower; // 0x100
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0x108
	private UIProfileWeaponNodePickItemView m_View; // 0x110

	// Properties
	private UIProfileWeaponNodeController ProfileWeaponNodeController { get; }

	// Methods

	// RVA: 0x3E5E44C Offset: 0x3E5E44C VA: 0x3E5E44C
	private UIProfileWeaponNodeController get_ProfileWeaponNodeController() { }

	// RVA: 0x3E5E5A4 Offset: 0x3E5E5A4 VA: 0x3E5E5A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E5E650 Offset: 0x3E5E650 VA: 0x3E5E650 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E5EA18 Offset: 0x3E5EA18 VA: 0x3E5EA18 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3E5EA7C Offset: 0x3E5EA7C VA: 0x3E5EA7C
	private void RefreshView() { }

	// RVA: 0x3E5EB04 Offset: 0x3E5EB04 VA: 0x3E5EB04
	private void RefreshTitleView() { }

	// RVA: 0x3E5EBE0 Offset: 0x3E5EBE0 VA: 0x3E5EBE0
	private void RefreshWeaponSkinView() { }

	// RVA: 0x3E5F0CC Offset: 0x3E5F0CC VA: 0x3E5F0CC
	private void RefreshDetailDataView() { }

	// RVA: 0x3E5FA70 Offset: 0x3E5FA70 VA: 0x3E5FA70
	private void OnButtonItemClick() { }

	// RVA: 0x3E5FE0C Offset: 0x3E5FE0C VA: 0x3E5FE0C
	private ELeaderBoardTitleRegionType SelectLowestRegionType() { }

	// RVA: 0x3E600A4 Offset: 0x3E600A4 VA: 0x3E600A4
	private void OpenNextTargetPopupByLeaderboardID(ulong leaderboardID) { }

	// RVA: 0x3E5FEE0 Offset: 0x3E5FEE0 VA: 0x3E5FEE0
	private void OpenNextTargetPopupByNextSore(uint nextScore) { }

	// RVA: 0x3E602F8 Offset: 0x3E602F8 VA: 0x3E602F8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3E603EC Offset: 0x3E603EC VA: 0x3E603EC Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E60574 Offset: 0x3E60574 VA: 0x3E60574 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E60600 Offset: 0x3E60600 VA: 0x3E60600
	public void .ctor() { }

	// RVA: 0x3E60608 Offset: 0x3E60608 VA: 0x3E60608
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E60610 Offset: 0x3E60610 VA: 0x3E60610
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UIProfileWeaponPowerTitleController // TypeDefIndex: 23160
{

	// Fields
	private UIProfileWeaponNodePickItemController m_PickItemController; // 0x10
	private WeaponPowerTitleRecordInfo m_TitleInfo; // 0x18
	private WeaponExpInfo m_ExpInfo; // 0x20
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0x28
	private UIModelWeaponPower m_ModelWeaponPower; // 0x30
	private UIModelProfile m_ModelProfile; // 0x38
	private UIModelWeaponProficiency m_ModelWeaponProficiency; // 0x40
	private UILeaderBoardTitleIconController m_LeaderBoardTitleIconController; // 0x48
	private bool m_HasWeaponPowerTitle; // 0x50

	// Methods

	// RVA: 0x3E5F830 Offset: 0x3E5F830 VA: 0x3E5F830
	public void .ctor(UIProfileWeaponNodePickItemController pickItemController) { }

	// RVA: 0x3E5F864 Offset: 0x3E5F864 VA: 0x3E5F864
	public void SetData(WeaponPowerTitleRecordInfo info) { }

	// RVA: 0x3E60618 Offset: 0x3E60618 VA: 0x3E60618
	private void InitData() { }

	// RVA: 0x3E606C0 Offset: 0x3E606C0 VA: 0x3E606C0
	private void RefreshView() { }

	// RVA: 0x3E60738 Offset: 0x3E60738 VA: 0x3E60738
	private void SetBG() { }

	// RVA: 0x3E60840 Offset: 0x3E60840 VA: 0x3E60840
	private void SetLabel() { }

	// RVA: 0x3E609EC Offset: 0x3E609EC VA: 0x3E609EC
	private void SetIcon() { }

	// RVA: 0x3E60C6C Offset: 0x3E60C6C VA: 0x3E60C6C
	private void SetUIActive() { }

	// RVA: 0x3E60D60 Offset: 0x3E60D60 VA: 0x3E60D60
	public void SetExpData(uint exp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 23161
{

	// Fields
	public UIModelRandomCollection modelRandomCollection; // 0x10
	public UIProfileWeaponNodePickItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x3E5FA68 Offset: 0x3E5FA68 VA: 0x3E5FA68
	public void .ctor() { }

	// RVA: 0x3E611E4 Offset: 0x3E611E4 VA: 0x3E611E4
	internal bool <RefreshWeaponSkinView>b__0(WeaponSkinBaseInfo info) { }
}
