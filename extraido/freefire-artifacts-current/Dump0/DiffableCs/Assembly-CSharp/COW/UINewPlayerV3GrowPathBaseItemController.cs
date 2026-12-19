// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINewPlayerV3GrowPathBaseItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 18104
{

	// Fields
	protected UIModelNewPlayerV3 m_ModelNewPlayerV3; // 0xB0
	private UINewPlayerV3GrowPathAwardItemController m_ItemAwardController; // 0xB8
	protected NewPlayerGrowPathData m_GrowPathData; // 0xC0
	protected NewPlayerGrowPathBaseItemView m_BaseView; // 0xC8
	private int m_DefaultItemWidth; // 0xD0
	private int m_Index; // 0xD4
	private UINewPlayerV3GrowPathController m_ParentCtrl; // 0xD8
	private Action<Vector3, List<AwardDesc>, uint> m_DetailAwardPopAction; // 0xE0
	private int SINGLE_OFFSET; // 0xE8
	private int DOUBLE_OFFSET; // 0xEC
	private int HEAD_OFFSET; // 0xF0

	// Properties
	protected NewPlayerGrowPathBaseItemView BaseView { get; }
	private UINewPlayerV3GrowPathController ParentCtrl { get; }

	// Methods

	// RVA: 0x2639E8C Offset: 0x2639E8C VA: 0x2639E8C
	protected NewPlayerGrowPathBaseItemView get_BaseView() { }

	// RVA: 0x2639FA4 Offset: 0x2639FA4 VA: 0x2639FA4
	private UINewPlayerV3GrowPathController get_ParentCtrl() { }

	// RVA: 0x263A130 Offset: 0x263A130 VA: 0x263A130
	public static ResourceID GetResourceID() { }

	// RVA: 0x263A1DC Offset: 0x263A1DC VA: 0x263A1DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x263A33C Offset: 0x263A33C VA: 0x263A33C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x263A3C0 Offset: 0x263A3C0 VA: 0x263A3C0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x263A424 Offset: 0x263A424 VA: 0x263A424 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x263A488 Offset: 0x263A488 VA: 0x263A488 Slot: 59
	public virtual void RefreshView(object data, int index) { }

	// RVA: 0x263ABF8 Offset: 0x263ABF8 VA: 0x263ABF8
	private void ResetProgressWidth() { }

	// RVA: 0x263AD0C Offset: 0x263AD0C VA: 0x263AD0C
	private void SetProgressUI() { }

	// RVA: 0x263AEB0 Offset: 0x263AEB0 VA: 0x263AEB0
	private void SetProgressOffset() { }

	// RVA: 0x263B144 Offset: 0x263B144 VA: 0x263B144
	private void SetMainOffset() { }

	// RVA: 0x263B23C Offset: 0x263B23C VA: 0x263B23C
	private void SetTransformPosX(int offestX, Transform transform) { }

	// RVA: 0x263AB10 Offset: 0x263AB10 VA: 0x263AB10
	private int GetLastSelectIndex() { }

	// RVA: 0x263B2D0 Offset: 0x263B2D0 VA: 0x263B2D0 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x263B378 Offset: 0x263B378 VA: 0x263B378 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x263B410 Offset: 0x263B410 VA: 0x263B410 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x263B48C Offset: 0x263B48C VA: 0x263B48C
	private void ShowPreview() { }

	// RVA: 0x263B62C Offset: 0x263B62C VA: 0x263B62C
	private void OnSelectButtonClick() { }

	// RVA: 0x263B718 Offset: 0x263B718 VA: 0x263B718
	public void OnItemBtnSelect() { }

	// RVA: 0x263B7F0 Offset: 0x263B7F0 VA: 0x263B7F0
	public void OnItemBtnUnSelect() { }

	// RVA: 0x263B8A4 Offset: 0x263B8A4 VA: 0x263B8A4
	public void SetDetailAwardPopOpenAction(Action<Vector3, List<AwardDesc>, uint> action) { }

	// RVA: 0x2639C84 Offset: 0x2639C84 VA: 0x2639C84
	public void DetailAwardPopOpenCallBack(Vector3 startfrom, List<AwardDesc> awardDescs, uint level) { }

	// RVA: 0x263B914 Offset: 0x263B914 VA: 0x263B914
	public void .ctor() { }

	// RVA: 0x263B9A4 Offset: 0x263B9A4 VA: 0x263B9A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x263B9AC Offset: 0x263B9AC VA: 0x263B9AC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x263B9B4 Offset: 0x263B9B4 VA: 0x263B9B4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x263B9BC Offset: 0x263B9BC VA: 0x263B9BC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
