// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewVaultPortraitItemController : UIEasyListItemController, IUINewVaultLovableItem // TypeDefIndex: 22870
{

	// Fields
	private UINewVaultPortraitItemView m_View; // 0xC8
	private bool m_IsPlatformHeadpic; // 0xD0
	private UINewVaultItemViewData m_data; // 0xD8

	// Methods

	// RVA: 0x3CFC3F0 Offset: 0x3CFC3F0 VA: 0x3CFC3F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CFC49C Offset: 0x3CFC49C VA: 0x3CFC49C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CFC740 Offset: 0x3CFC740 VA: 0x3CFC740 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3CFC9AC Offset: 0x3CFC9AC VA: 0x3CFC9AC Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3CFCA2C Offset: 0x3CFCA2C VA: 0x3CFCA2C Slot: 62
	protected override void AfterSelectItem() { }

	// RVA: 0x3CFCC80 Offset: 0x3CFCC80 VA: 0x3CFCC80 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3CFD718 Offset: 0x3CFD718 VA: 0x3CFD718
	public void RefreshABReady() { }

	// RVA: 0x3CFD49C Offset: 0x3CFD49C VA: 0x3CFD49C
	public void RefreshEquipState() { }

	// RVA: 0x3CFD828 Offset: 0x3CFD828 VA: 0x3CFD828
	public void RefreshNewGetState() { }

	// RVA: 0x3CFD980 Offset: 0x3CFD980 VA: 0x3CFD980 Slot: 64
	public void RefreshIsLoved(bool playVFX = false) { }

	// RVA: 0x3CFD2B8 Offset: 0x3CFD2B8 VA: 0x3CFD2B8
	private void SetPlatformIcon() { }

	// RVA: 0x3CFD518 Offset: 0x3CFD518 VA: 0x3CFD518
	private void ProcessPlatformHeadpicEquipShow() { }

	// RVA: 0x3CFDA98 Offset: 0x3CFDA98 VA: 0x3CFDA98
	public void .ctor() { }

	// RVA: 0x3CFDAA0 Offset: 0x3CFDAA0 VA: 0x3CFDAA0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CFDAA8 Offset: 0x3CFDAA8 VA: 0x3CFDAA8
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3CFDAB0 Offset: 0x3CFDAB0 VA: 0x3CFDAB0
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x3CFDAB8 Offset: 0x3CFDAB8 VA: 0x3CFDAB8
	public void <>iFixBaseProxy_AfterSelectItem() { }
}
