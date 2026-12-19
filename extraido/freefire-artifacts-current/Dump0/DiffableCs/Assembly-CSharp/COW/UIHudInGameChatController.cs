// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudInGameChatController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21509
{

	// Fields
	private const int ITEM_COUNT_MAX = 50;
	private const float BULLETSCREENCD = 5;
	private const float AutoShowBubbleSecond = 2;
	private bool m_IsInCD; // 0xAA
	private uint m_CheckCDDelayCallID; // 0xAC
	private int m_CharacterLimit; // 0xB0
	private float m_CurerntCDTime; // 0xB4
	private TouchScreenKeyboard m_CurKeyBoard; // 0xB8
	private string m_CachedText; // 0xC0
	private UIModelInGameChat m_Model; // 0xC8
	private UIHudInGameChatView m_View; // 0xD0
	private List<ClientInGameChatMessage> m_MessageList; // 0xD8
	private List<ClientInGameChatMessage> m_AllMessageList; // 0xE0
	private List<UILabel> m_LabelList; // 0xE8
	private Queue<UILabel> m_LabelPool; // 0xF0
	private float lastItemPosY; // 0xF8
	private float firstItemPosY; // 0xFC
	private int lastItemIndex; // 0x100
	private int firstItemIndex; // 0x104
	private int m_NewMessageCount; // 0x108
	private bool m_ShowState; // 0x10C
	private List<UILabel> m_ChatItemTemplates; // 0x110
	private float m_TemplateXPos; // 0x118
	private uint m_BulletScreenDelayCall; // 0x11C
	private uint testIndex; // 0x120

	// Methods

	// RVA: 0x35ECFC4 Offset: 0x35ECFC4 VA: 0x35ECFC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x35ED070 Offset: 0x35ED070 VA: 0x35ED070 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35ED5B8 Offset: 0x35ED5B8 VA: 0x35ED5B8
	private void Update() { }

	// RVA: 0x35EDB04 Offset: 0x35EDB04 VA: 0x35EDB04 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x35EDFB8 Offset: 0x35EDFB8 VA: 0x35EDFB8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x35EE0C0 Offset: 0x35EE0C0 VA: 0x35EE0C0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x35EDD64 Offset: 0x35EDD64 VA: 0x35EDD64
	protected void RebuildMessageList() { }

	// RVA: 0x35EE7E0 Offset: 0x35EE7E0 VA: 0x35EE7E0
	protected void UpdateNewMessageList(bool isInternal = false) { }

	// RVA: 0x35EF078 Offset: 0x35EF078 VA: 0x35EF078 Slot: 58
	protected virtual UILabel GetAnInstance() { }

	// RVA: 0x35EECF0 Offset: 0x35EECF0 VA: 0x35EECF0
	private void RefreshAllContent() { }

	// RVA: 0x35EE158 Offset: 0x35EE158 VA: 0x35EE158
	private void WrapInitializeItem(int fromIndex, int toIndex) { }

	// RVA: 0x35EF264 Offset: 0x35EF264 VA: 0x35EF264
	private void OnChatBtnClick() { }

	// RVA: 0x35EF324 Offset: 0x35EF324 VA: 0x35EF324
	private void StartMsgCD() { }

	// RVA: 0x35EF57C Offset: 0x35EF57C VA: 0x35EF57C
	private void OnHideQuickViewBtnClick() { }

	// RVA: 0x35EF7B8 Offset: 0x35EF7B8 VA: 0x35EF7B8
	private void OnSendBtnClick() { }

	// RVA: 0x35EFABC Offset: 0x35EFABC VA: 0x35EFABC
	private void OnBubbleClick() { }

	// RVA: 0x35EF5E8 Offset: 0x35EF5E8 VA: 0x35EF5E8
	private void SetChatPanelVisible(bool show) { }

	// RVA: 0x35EEBD8 Offset: 0x35EEBD8 VA: 0x35EEBD8
	private bool IsAtBottom() { }

	// RVA: 0x35EFB30 Offset: 0x35EFB30 VA: 0x35EFB30
	private bool IsAtTop() { }

	// RVA: 0x35EE724 Offset: 0x35EE724 VA: 0x35EE724
	private void ScrollToBottom() { }

	// RVA: 0x35EFC48 Offset: 0x35EFC48 VA: 0x35EFC48
	private void OnStopMoving() { }

	// RVA: 0x35EDB78 Offset: 0x35EDB78 VA: 0x35EDB78
	protected void GetMessageList() { }

	// RVA: 0x35EFD48 Offset: 0x35EFD48 VA: 0x35EFD48
	private string Validate(string val) { }

	// RVA: 0x35ED9A0 Offset: 0x35ED9A0 VA: 0x35ED9A0
	private void UpdateCD() { }

	// RVA: 0x35ED620 Offset: 0x35ED620 VA: 0x35ED620
	private void UpdateKeyBoard() { }

	// RVA: 0x35EFF7C Offset: 0x35EFF7C VA: 0x35EFF7C Slot: 59
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x35F0008 Offset: 0x35F0008 VA: 0x35F0008 Slot: 60
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x35F0104 Offset: 0x35F0104 VA: 0x35F0104
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x35F02F0 Offset: 0x35F02F0 VA: 0x35F02F0
	private void <UpdateNewMessageList>b__32_0() { }

	[CompilerGenerated]
	// RVA: 0x35F0350 Offset: 0x35F0350 VA: 0x35F0350
	private void <StartMsgCD>b__37_0() { }

	// RVA: 0x35F03C0 Offset: 0x35F03C0 VA: 0x35F03C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35F03C8 Offset: 0x35F03C8 VA: 0x35F03C8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x35F03D0 Offset: 0x35F03D0 VA: 0x35F03D0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x35F03D8 Offset: 0x35F03D8 VA: 0x35F03D8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
