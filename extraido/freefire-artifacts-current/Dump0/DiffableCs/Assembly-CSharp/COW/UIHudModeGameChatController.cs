// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudModeGameChatController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21699
{

	// Fields
	private const int ITEM_COUNT_MAX = 50;
	private bool m_IsInCD; // 0xAA
	private uint m_CheckCDDelayCallID; // 0xAC
	private int m_CharacterLimit; // 0xB0
	private float m_CurerntCDTime; // 0xB4
	private TouchScreenKeyboard m_CurKeyBoard; // 0xB8
	private string m_CachedText; // 0xC0
	private UIModelInGameChat m_Model; // 0xC8
	private UIHudModeGameChatView m_View; // 0xD0
	private List<ClientInGameChatMessage> m_MessageList; // 0xD8
	private List<UILabel> m_LabelList; // 0xE0
	private Queue<UILabel> m_LabelPool; // 0xE8
	private float lastItemPosY; // 0xF0
	private float firstItemPosY; // 0xF4
	private int lastItemIndex; // 0xF8
	private int firstItemIndex; // 0xFC
	private bool m_ShowState; // 0x100
	private List<UILabel> m_ChatItemTemplates; // 0x108
	private float m_TemplateXPos; // 0x110
	private uint testIndex; // 0x114

	// Methods

	// RVA: 0x3717EBC Offset: 0x3717EBC VA: 0x3717EBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3717F68 Offset: 0x3717F68 VA: 0x3717F68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37183FC Offset: 0x37183FC VA: 0x37183FC
	private void Update() { }

	// RVA: 0x371892C Offset: 0x371892C VA: 0x371892C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3718CD4 Offset: 0x3718CD4 VA: 0x3718CD4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3718DA0 Offset: 0x3718DA0 VA: 0x3718DA0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3718A80 Offset: 0x3718A80 VA: 0x3718A80
	protected void RebuildMessageList() { }

	// RVA: 0x3719490 Offset: 0x3719490 VA: 0x3719490
	protected void UpdateNewMessageList(bool isInternal = false) { }

	// RVA: 0x3719AE8 Offset: 0x3719AE8 VA: 0x3719AE8 Slot: 58
	protected virtual UILabel GetAnInstance() { }

	// RVA: 0x3719764 Offset: 0x3719764 VA: 0x3719764
	private void RefreshAllContent() { }

	// RVA: 0x3718E38 Offset: 0x3718E38 VA: 0x3718E38
	private void WrapInitializeItem(int fromIndex, int toIndex) { }

	// RVA: 0x3719CD4 Offset: 0x3719CD4 VA: 0x3719CD4
	private void OnChatBtnClick() { }

	// RVA: 0x3719D88 Offset: 0x3719D88 VA: 0x3719D88
	private void StartMsgCD() { }

	// RVA: 0x3719FE0 Offset: 0x3719FE0 VA: 0x3719FE0
	private void OnHideQuickViewBtnClick() { }

	// RVA: 0x371A200 Offset: 0x371A200 VA: 0x371A200
	private void OnSendBtnClick() { }

	// RVA: 0x371A04C Offset: 0x371A04C VA: 0x371A04C
	private void SetChatPanelVisible(bool show) { }

	// RVA: 0x371964C Offset: 0x371964C VA: 0x371964C
	private bool IsAtBottom() { }

	// RVA: 0x371A4EC Offset: 0x371A4EC VA: 0x371A4EC
	private bool IsAtTop() { }

	// RVA: 0x3719404 Offset: 0x3719404 VA: 0x3719404
	private void ScrollToBottom() { }

	// RVA: 0x371A604 Offset: 0x371A604 VA: 0x371A604
	private void OnStopMoving() { }

	// RVA: 0x37189A0 Offset: 0x37189A0 VA: 0x37189A0
	protected void GetMessageList() { }

	// RVA: 0x371A6D0 Offset: 0x371A6D0 VA: 0x371A6D0
	private string Validate(string val) { }

	// RVA: 0x37187C8 Offset: 0x37187C8 VA: 0x37187C8
	private void UpdateCD() { }

	// RVA: 0x3718464 Offset: 0x3718464 VA: 0x3718464
	private void UpdateKeyBoard() { }

	// RVA: 0x371A904 Offset: 0x371A904 VA: 0x371A904 Slot: 59
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x371A990 Offset: 0x371A990 VA: 0x371A990 Slot: 60
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x371AA68 Offset: 0x371AA68 VA: 0x371AA68
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x371AC30 Offset: 0x371AC30 VA: 0x371AC30
	private void <StartMsgCD>b__32_0() { }

	// RVA: 0x371ACA0 Offset: 0x371ACA0 VA: 0x371ACA0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x371ACA8 Offset: 0x371ACA8 VA: 0x371ACA8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x371ACB0 Offset: 0x371ACB0 VA: 0x371ACB0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x371ACB8 Offset: 0x371ACB8 VA: 0x371ACB8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
