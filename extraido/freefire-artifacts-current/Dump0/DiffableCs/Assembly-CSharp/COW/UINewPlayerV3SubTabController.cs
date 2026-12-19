// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewPlayerV3SubTabController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 18125
{

	// Fields
	private NewPlayerSubTabData m_SubTabData; // 0xC8
	private UINewPlayerV3SubTabView m_View; // 0xD0

	// Properties
	private UINewPlayerV3SubTabController.ETabState TabState { get; }

	// Methods

	// RVA: 0x2649B84 Offset: 0x2649B84 VA: 0x2649B84
	private UINewPlayerV3SubTabController.ETabState get_TabState() { }

	// RVA: 0x2649E30 Offset: 0x2649E30 VA: 0x2649E30
	public static ResourceID GetResourceID() { }

	// RVA: 0x2649EDC Offset: 0x2649EDC VA: 0x2649EDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x264A160 Offset: 0x264A160 VA: 0x264A160 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x264A1C4 Offset: 0x264A1C4 VA: 0x264A1C4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x264A228 Offset: 0x264A228 VA: 0x264A228 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x264A28C Offset: 0x264A28C VA: 0x264A28C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x264A43C Offset: 0x264A43C VA: 0x264A43C
	private void SetTabStateView() { }

	// RVA: 0x264A588 Offset: 0x264A588 VA: 0x264A588 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x264A748 Offset: 0x264A748 VA: 0x264A748 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x264A814 Offset: 0x264A814 VA: 0x264A814 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x264A8A0 Offset: 0x264A8A0 VA: 0x264A8A0 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x264A980 Offset: 0x264A980 VA: 0x264A980
	public void .ctor() { }

	// RVA: 0x264A988 Offset: 0x264A988 VA: 0x264A988
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x264A990 Offset: 0x264A990 VA: 0x264A990
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x264A998 Offset: 0x264A998 VA: 0x264A998
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x264A9A0 Offset: 0x264A9A0 VA: 0x264A9A0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x264A9A8 Offset: 0x264A9A8 VA: 0x264A9A8
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x264A9B0 Offset: 0x264A9B0 VA: 0x264A9B0
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETabState // TypeDefIndex: 18124
{

	// Fields
	public int value__; // 0x0
	public const UINewPlayerV3SubTabController.ETabState Locked = 0;
	public const UINewPlayerV3SubTabController.ETabState Normal = 1;
	public const UINewPlayerV3SubTabController.ETabState Claimed = 2;
	public const UINewPlayerV3SubTabController.ETabState Updated = 3;
}
