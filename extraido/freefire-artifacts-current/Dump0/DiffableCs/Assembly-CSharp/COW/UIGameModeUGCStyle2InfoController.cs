// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameModeUGCStyle2InfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21013
{

	// Fields
	private UIGameModeCasualInfoView m_View; // 0xB0
	private UIModelMapOpeningInfo m_ModelMap; // 0xB8
	private MapModeData m_SelectedMapModeData; // 0xC0
	private WorkshopUGCOpeningInfoDesc m_WorkshopUGCOpeningInfoDesc; // 0xC8
	private UIPopupWindowController m_Ctrl; // 0xD0
	public Action onSelectedCodeChanged; // 0xD8

	// Methods

	// RVA: 0x3373AA0 Offset: 0x3373AA0 VA: 0x3373AA0 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3373AFC Offset: 0x3373AFC VA: 0x3373AFC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3373BA8 Offset: 0x3373BA8 VA: 0x3373BA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3374010 Offset: 0x3374010 VA: 0x3374010 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x33741EC Offset: 0x33741EC VA: 0x33741EC
	public void SetUIData(List<MapModeData> dataList, WorkshopUGCOpeningInfoDesc desc) { }

	// RVA: 0x337440C Offset: 0x337440C VA: 0x337440C
	private void OnHelpBtnCLick() { }

	// RVA: 0x33742B8 Offset: 0x33742B8 VA: 0x33742B8
	private void SetSelectedMapUIData(MapModeData data) { }

	// RVA: 0x3374AF8 Offset: 0x3374AF8 VA: 0x3374AF8
	private void SetTagVfxState() { }

	// RVA: 0x33746E4 Offset: 0x33746E4 VA: 0x33746E4
	private void RefreshDesc(MapModeData data) { }

	// RVA: 0x33740A8 Offset: 0x33740A8 VA: 0x33740A8
	private void RefreshOpeningUI() { }

	// RVA: 0x3374C14 Offset: 0x3374C14 VA: 0x3374C14
	public void OnSwitchMapModeClick() { }

	// RVA: 0x33750B8 Offset: 0x33750B8 VA: 0x33750B8
	public void OnWndConfirm(string mapName) { }

	// RVA: 0x337519C Offset: 0x337519C VA: 0x337519C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3375228 Offset: 0x3375228 VA: 0x3375228 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3375304 Offset: 0x3375304 VA: 0x3375304
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x337538C Offset: 0x337538C VA: 0x337538C
	private void <OnUIInit>b__8_0() { }

	[CompilerGenerated]
	// RVA: 0x337548C Offset: 0x337548C VA: 0x337548C
	private void <RefreshDesc>b__14_0(WorkshopBasicInfo res) { }

	// RVA: 0x337553C Offset: 0x337553C VA: 0x337553C
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x33755B8 Offset: 0x33755B8 VA: 0x33755B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33755C0 Offset: 0x33755C0 VA: 0x33755C0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
