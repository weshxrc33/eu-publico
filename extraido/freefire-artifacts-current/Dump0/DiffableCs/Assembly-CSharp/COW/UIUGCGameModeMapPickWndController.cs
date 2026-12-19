// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCGameModeMapPickWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23700
{

	// Fields
	private UIUGCGameModeMapPickWndView m_View; // 0xF0
	private List<uint> m_Selected; // 0xF8
	private List<uint> m_InitialSelected; // 0x100
	private UIModelSceneEdit m_Model; // 0x108
	private List<UIUGCGameModeMapPickItemController> m_PickItemCtrls; // 0x110
	public List<int> Tags; // 0x118
	private bool m_IsNew; // 0x120
	private bool m_HasInit; // 0x121
	private EUGCScene m_src; // 0x124

	// Methods

	// RVA: 0x409A7D4 Offset: 0x409A7D4 VA: 0x409A7D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x409A880 Offset: 0x409A880 VA: 0x409A880 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x409ABD8 Offset: 0x409ABD8 VA: 0x409ABD8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x409ADA0 Offset: 0x409ADA0 VA: 0x409ADA0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x409AC44 Offset: 0x409AC44 VA: 0x409AC44
	public void InitCloseUI() { }

	// RVA: 0x409B0AC Offset: 0x409B0AC VA: 0x409B0AC
	private void OnMyClose() { }

	// RVA: 0x409B2D4 Offset: 0x409B2D4 VA: 0x409B2D4
	private void InitView() { }

	// RVA: 0x409C168 Offset: 0x409C168 VA: 0x409C168
	private void OnTipBtnClick() { }

	// RVA: 0x409C394 Offset: 0x409C394 VA: 0x409C394 Slot: 56
	public override string Rule() { }

	// RVA: 0x409C41C Offset: 0x409C41C VA: 0x409C41C Slot: 57
	public override bool OverrideRuleBtnClick() { }

	// RVA: 0x409C650 Offset: 0x409C650 VA: 0x409C650
	private void OnPreferClick() { }

	// RVA: 0x409C95C Offset: 0x409C95C VA: 0x409C95C
	public void SetData(bool isNew, EUGCScene src = 0) { }

	// RVA: 0x409CA94 Offset: 0x409CA94 VA: 0x409CA94
	private void OnClickConfirm() { }

	// RVA: 0x409CCD0 Offset: 0x409CCD0 VA: 0x409CCD0
	private void OnClickSelectAll() { }

	// RVA: 0x4099F7C Offset: 0x4099F7C VA: 0x4099F7C
	public void OnItemSelect(bool select, uint tagId) { }

	// RVA: 0x409C6B0 Offset: 0x409C6B0 VA: 0x409C6B0
	public void SaveAll() { }

	// RVA: 0x409BDB0 Offset: 0x409BDB0 VA: 0x409BDB0
	private void RefreshAllPickTick() { }

	// RVA: 0x409CF38 Offset: 0x409CF38 VA: 0x409CF38
	private bool IsPickAll() { }

	// RVA: 0x409D040 Offset: 0x409D040 VA: 0x409D040
	public void OnBtnGoToClick() { }

	// RVA: 0x409BE90 Offset: 0x409BE90 VA: 0x409BE90
	private void RefreshUI() { }

	// RVA: 0x409D198 Offset: 0x409D198 VA: 0x409D198
	private void RefreshOptionalMapRes() { }

	// RVA: 0x409D3A4 Offset: 0x409D3A4 VA: 0x409D3A4 Slot: 79
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x409D490 Offset: 0x409D490 VA: 0x409D490 Slot: 78
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x409D614 Offset: 0x409D614 VA: 0x409D614
	public void .ctor() { }

	// RVA: 0x409D76C Offset: 0x409D76C VA: 0x409D76C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x409D774 Offset: 0x409D774 VA: 0x409D774
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x409D77C Offset: 0x409D77C VA: 0x409D77C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x409D784 Offset: 0x409D784 VA: 0x409D784
	public string <>iFixBaseProxy_Rule() { }

	// RVA: 0x409D7D0 Offset: 0x409D7D0 VA: 0x409D7D0
	public bool <>iFixBaseProxy_OverrideRuleBtnClick() { }
}
