// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_GlobalProgress_Mission2ItemController : UIBigEvent_Template_MissionItemBaseController // TypeDefIndex: 14799
{

	// Fields
	private UIBigEvent_GlobalProgress_Mission2ItemView m_View; // 0x138
	private UIBigEvent_GlobalProgress_Mission2Data m_PVE_MissionData; // 0x140

	// Properties
	protected override UICommonRewardWndController.WndStyleEnum WndStyle { get; }

	// Methods

	// RVA: 0x173A350 Offset: 0x173A350 VA: 0x173A350
	public static ResourceID GetResourceID() { }

	// RVA: 0x173A3F4 Offset: 0x173A3F4 VA: 0x173A3F4 Slot: 67
	protected override UICommonRewardWndController.WndStyleEnum get_WndStyle() { }

	// RVA: 0x173A44C Offset: 0x173A44C VA: 0x173A44C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x173A800 Offset: 0x173A800 VA: 0x173A800 Slot: 76
	protected virtual void OnClickUpGotoBtn() { }

	// RVA: 0x173ACF8 Offset: 0x173ACF8 VA: 0x173ACF8 Slot: 77
	protected virtual void OnClickDownGotoBtn() { }

	// RVA: 0x173B1F0 Offset: 0x173B1F0 VA: 0x173B1F0 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x173B840 Offset: 0x173B840 VA: 0x173B840 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x173B994 Offset: 0x173B994 VA: 0x173B994 Slot: 71
	protected override bool RefreshView() { }

	// RVA: 0x173C764 Offset: 0x173C764 VA: 0x173C764
	private string GetMissionText(ActivityClientInfo activityInfo, ClientActivityDesc clientActivityDesc) { }

	// RVA: 0x173C890 Offset: 0x173C890 VA: 0x173C890 Slot: 72
	protected override void RefreshAward() { }

	// RVA: 0x173CCBC Offset: 0x173CCBC VA: 0x173CCBC
	public void .ctor() { }

	// RVA: 0x173CCC4 Offset: 0x173CCC4 VA: 0x173CCC4
	public UICommonRewardWndController.WndStyleEnum <>iFixBaseProxy_get_WndStyle() { }

	// RVA: 0x173CCCC Offset: 0x173CCCC VA: 0x173CCCC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x173CCD4 Offset: 0x173CCD4 VA: 0x173CCD4
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x173CCDC Offset: 0x173CCDC VA: 0x173CCDC
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x173CCE4 Offset: 0x173CCE4 VA: 0x173CCE4
	public bool <>iFixBaseProxy_RefreshView() { }

	// RVA: 0x173CCEC Offset: 0x173CCEC VA: 0x173CCEC
	public void <>iFixBaseProxy_RefreshAward() { }
}
