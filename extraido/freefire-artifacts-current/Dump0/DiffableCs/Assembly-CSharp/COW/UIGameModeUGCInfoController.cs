// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameModeUGCInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21012
{

	// Fields
	private UIGameModeCasualInfoView m_View; // 0xB0
	private List<MapModeData> m_Data; // 0xB8
	private UIModelMapOpeningInfo m_ModelMap; // 0xC0
	private MapModeData m_SelectedMapModeData; // 0xC8
	private UIUGCGameModeMapPickWndController m_Ctrl; // 0xD0

	// Methods

	// RVA: 0x3372364 Offset: 0x3372364 VA: 0x3372364 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x33723C0 Offset: 0x33723C0 VA: 0x33723C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x337246C Offset: 0x337246C VA: 0x337246C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x337292C Offset: 0x337292C VA: 0x337292C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3372B08 Offset: 0x3372B08 VA: 0x3372B08 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3372B6C Offset: 0x3372B6C VA: 0x3372B6C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3372BEC Offset: 0x3372BEC VA: 0x3372BEC
	public void SetUIData(List<MapModeData> dataList) { }

	// RVA: 0x337304C Offset: 0x337304C VA: 0x337304C
	private void OnHelpBtnCLick() { }

	// RVA: 0x337326C Offset: 0x337326C VA: 0x337326C
	private void ShowHelpBtn(MapModeData data) { }

	// RVA: 0x3372CB0 Offset: 0x3372CB0 VA: 0x3372CB0
	private void SetSelectedMapUIData(MapModeData data) { }

	// RVA: 0x3373398 Offset: 0x3373398 VA: 0x3373398
	private void SetTagVfxState() { }

	// RVA: 0x33729C4 Offset: 0x33729C4 VA: 0x33729C4
	private void RefreshOpeningUI() { }

	// RVA: 0x33734B4 Offset: 0x33734B4 VA: 0x33734B4
	public void OnSwitchMapModeClick() { }

	// RVA: 0x3373800 Offset: 0x3373800 VA: 0x3373800
	public void OnSwitchBtnAniEnable() { }

	// RVA: 0x337388C Offset: 0x337388C VA: 0x337388C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3373914 Offset: 0x3373914 VA: 0x3373914
	private void <OnUIInit>b__7_0() { }

	// RVA: 0x3373A14 Offset: 0x3373A14 VA: 0x3373A14
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3373A90 Offset: 0x3373A90 VA: 0x3373A90
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3373A98 Offset: 0x3373A98 VA: 0x3373A98
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
