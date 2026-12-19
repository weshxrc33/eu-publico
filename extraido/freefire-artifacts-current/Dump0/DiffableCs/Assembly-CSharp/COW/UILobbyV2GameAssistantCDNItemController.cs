// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyV2GameAssistantCDNItemController : UILobbyV2GameAssistNormalItemController // TypeDefIndex: 22574
{

	// Fields
	private UILobbyV2GameAssistantCDNItemView m_View; // 0xD0
	private UIModelGameAssistantIntroduction m_ModelGameAssistantIntroduction; // 0xD8
	private GameAssistSystemRuleInfo m_RuleInfo; // 0xE0
	private GameAssistantStatusData m_StatusData; // 0xE8
	private HelperMessageDesc m_ConfigData; // 0xF0
	private const string DEFAULT_JUMP_KEY = "T_42_MF_HELPER_JUMP";
	private Vector3 m_OriginContainerPos; // 0xF8
	private int m_OriginBoxHeight; // 0x104

	// Methods

	// RVA: 0x3B713C4 Offset: 0x3B713C4 VA: 0x3B713C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B71470 Offset: 0x3B71470 VA: 0x3B71470 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B71838 Offset: 0x3B71838 VA: 0x3B71838 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3B7189C Offset: 0x3B7189C VA: 0x3B7189C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3B71900 Offset: 0x3B71900 VA: 0x3B71900 Slot: 33
	protected override void OnUIDestroy() { }

	[IDTag(0)]
	// RVA: 0x3B71964 Offset: 0x3B71964 VA: 0x3B71964
	public void SetViewData() { }

	// RVA: 0x3B719C0 Offset: 0x3B719C0 VA: 0x3B719C0 Slot: 61
	public override void SetTable2Visible(bool visible) { }

	// RVA: 0x3B71A7C Offset: 0x3B71A7C VA: 0x3B71A7C Slot: 60
	protected override void SetRead() { }

	// RVA: 0x3B71C98 Offset: 0x3B71C98 VA: 0x3B71C98
	private void OnWebGopos1Click() { }

	// RVA: 0x3B71E94 Offset: 0x3B71E94 VA: 0x3B71E94
	private void OnTipGotoClick() { }

	// RVA: 0x3B7206C Offset: 0x3B7206C VA: 0x3B7206C
	private void OnWebGopos2Click() { }

	// RVA: 0x3B72268 Offset: 0x3B72268 VA: 0x3B72268
	private void OnWebGopos3Click() { }

	// RVA: 0x3B72464 Offset: 0x3B72464 VA: 0x3B72464
	private void RefreshView() { }

	// RVA: 0x3B728F0 Offset: 0x3B728F0 VA: 0x3B728F0
	private void RefreshPosAndHeight(int index) { }

	[IDTag(1)]
	// RVA: 0x3B72A54 Offset: 0x3B72A54 VA: 0x3B72A54 Slot: 59
	protected override void SetViewData(object data, int index) { }

	// RVA: 0x3B72C08 Offset: 0x3B72C08 VA: 0x3B72C08
	public void .ctor() { }

	// RVA: 0x3B72C10 Offset: 0x3B72C10 VA: 0x3B72C10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B72C18 Offset: 0x3B72C18 VA: 0x3B72C18
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3B72C20 Offset: 0x3B72C20 VA: 0x3B72C20
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3B72C28 Offset: 0x3B72C28 VA: 0x3B72C28
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3B72C30 Offset: 0x3B72C30 VA: 0x3B72C30
	public void <>iFixBaseProxy_SetTable2Visible(bool P0) { }

	// RVA: 0x3B72C38 Offset: 0x3B72C38 VA: 0x3B72C38
	public void <>iFixBaseProxy_SetRead() { }

	// RVA: 0x3B72C40 Offset: 0x3B72C40 VA: 0x3B72C40
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }
}
