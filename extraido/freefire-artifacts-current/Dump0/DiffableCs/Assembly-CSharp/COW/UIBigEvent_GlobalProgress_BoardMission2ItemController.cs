// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_GlobalProgress_BoardMission2ItemController : UIBigEvent_Template_MissionItemBaseController, IBigEventTemplateIdentifier // TypeDefIndex: 14787
{

	// Fields
	private UIBigEvent_GlobalProgress_BoardMission2ItemView m_View; // 0x138
	private UIBigEvent_GlobalProgress_Mission2Data m_PVE_MissionData; // 0x140

	// Properties
	protected override UICommonRewardWndController.WndStyleEnum WndStyle { get; }

	// Methods

	// RVA: 0x172AE64 Offset: 0x172AE64 VA: 0x172AE64
	public static ResourceID GetResourceID() { }

	// RVA: 0x172AF08 Offset: 0x172AF08 VA: 0x172AF08 Slot: 67
	protected override UICommonRewardWndController.WndStyleEnum get_WndStyle() { }

	// RVA: 0x172AF60 Offset: 0x172AF60 VA: 0x172AF60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x172B32C Offset: 0x172B32C VA: 0x172B32C Slot: 76
	protected virtual void OnClickUpGotoBtn() { }

	// RVA: 0x172B9C4 Offset: 0x172B9C4 VA: 0x172B9C4 Slot: 77
	protected virtual void OnClickDownGotoBtn() { }

	// RVA: 0x172BEBC Offset: 0x172BEBC VA: 0x172BEBC Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x172C578 Offset: 0x172C578 VA: 0x172C578 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x172C6CC Offset: 0x172C6CC VA: 0x172C6CC Slot: 71
	protected override bool RefreshView() { }

	// RVA: 0x172D49C Offset: 0x172D49C VA: 0x172D49C
	private string GetMissionText(ActivityClientInfo activityInfo, ClientActivityDesc clientActivityDesc) { }

	// RVA: 0x172D5C8 Offset: 0x172D5C8 VA: 0x172D5C8 Slot: 72
	protected override void RefreshAward() { }

	// RVA: 0x172D9F4 Offset: 0x172D9F4 VA: 0x172D9F4
	public void .ctor() { }

	// RVA: 0x172D9FC Offset: 0x172D9FC VA: 0x172D9FC
	public UICommonRewardWndController.WndStyleEnum <>iFixBaseProxy_get_WndStyle() { }

	// RVA: 0x172DA04 Offset: 0x172DA04 VA: 0x172DA04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x172DA0C Offset: 0x172DA0C VA: 0x172DA0C
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x172DA14 Offset: 0x172DA14 VA: 0x172DA14
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x172DA1C Offset: 0x172DA1C VA: 0x172DA1C
	public bool <>iFixBaseProxy_RefreshView() { }

	// RVA: 0x172DA24 Offset: 0x172DA24 VA: 0x172DA24
	public void <>iFixBaseProxy_RefreshAward() { }
}
