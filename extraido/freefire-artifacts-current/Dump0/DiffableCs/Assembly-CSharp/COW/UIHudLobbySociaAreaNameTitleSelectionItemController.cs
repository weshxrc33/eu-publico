// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLobbySociaAreaNameTitleSelectionItemController : UIEasyListItemController // TypeDefIndex: 21613
{

	// Fields
	private UIHudLobbySociaAreaNameTitleSelectionItemView m_View; // 0xC8
	private UILobbySocialAreaTitleCommonController m_LobbySocialTitleCtrl; // 0xD0
	private ESocialHall.TitleType m_TitleType; // 0xD8
	private bool m_Selected; // 0xDC

	// Properties
	public ESocialHall.TitleType TitleType { get; }

	// Methods

	// RVA: 0x36BA788 Offset: 0x36BA788 VA: 0x36BA788
	public ESocialHall.TitleType get_TitleType() { }

	// RVA: 0x36BA7E8 Offset: 0x36BA7E8 VA: 0x36BA7E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x36BA89C Offset: 0x36BA89C VA: 0x36BA89C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36BAB44 Offset: 0x36BAB44 VA: 0x36BAB44 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x36BAC38 Offset: 0x36BAC38 VA: 0x36BAC38
	private void RefreshTitle() { }

	// RVA: 0x36BB0B0 Offset: 0x36BB0B0 VA: 0x36BB0B0
	private void OnSelectBtnClick() { }

	// RVA: 0x36BB3C8 Offset: 0x36BB3C8 VA: 0x36BB3C8 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x36BB588 Offset: 0x36BB588 VA: 0x36BB588 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x36B9AD0 Offset: 0x36B9AD0 VA: 0x36B9AD0
	public void SetSelected(bool selected) { }

	// RVA: 0x36BB5F8 Offset: 0x36BB5F8 VA: 0x36BB5F8
	public void .ctor() { }

	// RVA: 0x36BB600 Offset: 0x36BB600 VA: 0x36BB600
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36BB608 Offset: 0x36BB608 VA: 0x36BB608
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x36BB610 Offset: 0x36BB610 VA: 0x36BB610
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
