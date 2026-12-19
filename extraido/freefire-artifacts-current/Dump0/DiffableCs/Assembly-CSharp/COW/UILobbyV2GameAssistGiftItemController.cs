// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2GameAssistGiftItemController : UILobbyV2GameAssistNormalItemController // TypeDefIndex: 22585
{

	// Fields
	private UILobbyV2GameAssistGiftItemView m_View; // 0xD0
	private AssistReceiveGiftInfo m_Info; // 0xD8
	private FriendInfo m_SenderInfo; // 0xE0
	private MailInfo m_GiftMail; // 0xE8
	private UIMallV2IntimacyProfileInfoController m_CallsignCtrl; // 0xF0
	private UIStandardItemMiniController m_ItemCtrl; // 0xF8
	private UIModelGameAssistantIntroduction m_ModelGameAssistantIntroduction; // 0x100
	private bool m_IsNeedSendLog; // 0x108
	private bool m_IsRequestingAccountInfo; // 0x109

	// Methods

	// RVA: 0x3B7BE2C Offset: 0x3B7BE2C VA: 0x3B7BE2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B7BEE0 Offset: 0x3B7BEE0 VA: 0x3B7BEE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B7C220 Offset: 0x3B7C220 VA: 0x3B7C220 Slot: 60
	protected override void SetRead() { }

	// RVA: 0x3B7C358 Offset: 0x3B7C358 VA: 0x3B7C358
	private void OnClaimBtnClick() { }

	// RVA: 0x3B7C8F8 Offset: 0x3B7C8F8 VA: 0x3B7C8F8 Slot: 59
	protected override void SetViewData(object data, int index) { }

	// RVA: 0x3B7CAA4 Offset: 0x3B7CAA4 VA: 0x3B7CAA4
	private void RefreshGiftMail() { }

	// RVA: 0x3B7D104 Offset: 0x3B7D104 VA: 0x3B7D104
	private void RefreshCallsignView() { }

	// RVA: 0x3B7D288 Offset: 0x3B7D288 VA: 0x3B7D288
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x3B7CD4C Offset: 0x3B7CD4C VA: 0x3B7CD4C
	private void RefreshGiftView() { }

	// RVA: 0x3B7D490 Offset: 0x3B7D490 VA: 0x3B7D490
	public void .ctor() { }

	// RVA: 0x3B7D498 Offset: 0x3B7D498 VA: 0x3B7D498
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B7D4A0 Offset: 0x3B7D4A0 VA: 0x3B7D4A0
	public void <>iFixBaseProxy_SetRead() { }

	// RVA: 0x3B7D4A8 Offset: 0x3B7D4A8 VA: 0x3B7D4A8
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 22583
{

	// Fields
	public UIModelMail modelMail; // 0x10

	// Methods

	// RVA: 0x3B7C8E8 Offset: 0x3B7C8E8 VA: 0x3B7C8E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_1 // TypeDefIndex: 22584
{

	// Fields
	public MailInfo giftMail; // 0x10
	public UILobbyV2GameAssistGiftItemController.<>c__DisplayClass12_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x3B7C8F0 Offset: 0x3B7C8F0 VA: 0x3B7C8F0
	public void .ctor() { }

	// RVA: 0x3B7D4B0 Offset: 0x3B7D4B0 VA: 0x3B7D4B0
	internal void <OnClaimBtnClick>b__0() { }
}
