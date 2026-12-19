// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyNotificationGetGiftController : UILobbyNotificationPopUpContentBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22551
{

	// Fields
	private UILobbyNotificationGetGiftView m_View; // 0xB8
	private UIModelMail m_ModelMail; // 0xC0
	private FriendInfo m_SenderInfo; // 0xC8
	private UIMallV2IntimacyProfileInfoController m_CallsignCtrl; // 0xD0
	private bool m_IsIgnore; // 0xD8
	private bool m_IsInfoReady; // 0xD9
	private bool m_IsMailReady; // 0xDA
	private bool m_IsRequestingAccountInfo; // 0xDB
	private bool m_IsRequestingMailList; // 0xDC
	private bool m_IsMailNtfRegistered; // 0xDD
	private ulong m_SenderAccountID; // 0xE0
	private uint m_ItemID; // 0xE8
	private uint m_ItemCnt; // 0xEC
	private ulong m_MailID; // 0xF0
	private MailInfo m_GiftMail; // 0xF8

	// Properties
	private bool IsMailNtfRegistered { get; set; }
	protected override ENotificationPopUpType NotificationType { get; }

	// Methods

	// RVA: 0x3B5B548 Offset: 0x3B5B548 VA: 0x3B5B548
	private bool get_IsMailNtfRegistered() { }

	// RVA: 0x3B5B5A8 Offset: 0x3B5B5A8 VA: 0x3B5B5A8
	private void set_IsMailNtfRegistered(bool value) { }

	// RVA: 0x3B5B738 Offset: 0x3B5B738 VA: 0x3B5B738 Slot: 56
	protected override ENotificationPopUpType get_NotificationType() { }

	// RVA: 0x3B5B798 Offset: 0x3B5B798 VA: 0x3B5B798
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B5B84C Offset: 0x3B5B84C VA: 0x3B5B84C Slot: 61
	protected override void InitView() { }

	// RVA: 0x3B5BC88 Offset: 0x3B5BC88 VA: 0x3B5BC88 Slot: 62
	protected override UIButton InitInteractionButton() { }

	// RVA: 0x3B5BCE8 Offset: 0x3B5BCE8 VA: 0x3B5BCE8 Slot: 58
	protected override void OnSetViewData(object data) { }

	// RVA: 0x3B5BEC0 Offset: 0x3B5BEC0 VA: 0x3B5BEC0 Slot: 63
	protected override void OnInteractionBtnClick() { }

	// RVA: 0x3B5C22C Offset: 0x3B5C22C VA: 0x3B5C22C
	private void OnCloseBtnClick() { }

	// RVA: 0x3B5C418 Offset: 0x3B5C418 VA: 0x3B5C418
	private void AddAssistReceiveGiftInfo() { }

	// RVA: 0x3B5C550 Offset: 0x3B5C550 VA: 0x3B5C550 Slot: 57
	protected override void OnReset() { }

	// RVA: 0x3B5C604 Offset: 0x3B5C604 VA: 0x3B5C604
	private void RefreshFrameView(bool isPrime) { }

	// RVA: 0x3B5C69C Offset: 0x3B5C69C VA: 0x3B5C69C
	private void RefreshCallsignView() { }

	// RVA: 0x3B5C818 Offset: 0x3B5C818 VA: 0x3B5C818
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x3B5CA24 Offset: 0x3B5CA24 VA: 0x3B5CA24
	private void GetGiftMail() { }

	// RVA: 0x3B5CE50 Offset: 0x3B5CE50 VA: 0x3B5CE50
	private void OnGetMailNtf(bool flag) { }

	// RVA: 0x3B5CFA8 Offset: 0x3B5CFA8 VA: 0x3B5CFA8 Slot: 67
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B5D064 Offset: 0x3B5D064 VA: 0x3B5D064 Slot: 66
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B5D250 Offset: 0x3B5D250 VA: 0x3B5D250 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B5D2C0 Offset: 0x3B5D2C0 VA: 0x3B5D2C0
	public void .ctor() { }

	// RVA: 0x3B5D34C Offset: 0x3B5D34C VA: 0x3B5D34C
	public void <>iFixBaseProxy_OnInteractionBtnClick() { }

	// RVA: 0x3B5D350 Offset: 0x3B5D350 VA: 0x3B5D350
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 22550
{

	// Fields
	public UILobbyNotificationGetGiftController <>4__this; // 0x10
	public MailInfo mail; // 0x18

	// Methods

	// RVA: 0x3B5C224 Offset: 0x3B5C224 VA: 0x3B5C224
	public void .ctor() { }

	// RVA: 0x3B5D358 Offset: 0x3B5D358 VA: 0x3B5D358
	internal void <OnInteractionBtnClick>b__0() { }
}
