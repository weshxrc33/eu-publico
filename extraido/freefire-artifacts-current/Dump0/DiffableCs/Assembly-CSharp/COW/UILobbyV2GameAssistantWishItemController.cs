// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyV2GameAssistantWishItemController : UILobbyV2GameAssistNormalItemController // TypeDefIndex: 22577
{

	// Fields
	private UILobbyV2GameAssistantWishItemView m_View; // 0xD0
	private WishItemOutputInfoNtf m_Info; // 0xD8
	private UIStandardItemMAXBController m_ItemCtrl; // 0xE0
	private CSSharedItemData m_ItemInfo; // 0xE8
	private ChannelGoposSummaryData m_GoposData; // 0xF0
	private WishlistOutItemChannelInfo m_ChannelInfo; // 0xF8
	private UIModelGameAssistantIntroduction m_ModelGameAssist; // 0x100
	private UIModelWishList m_ModelWishList; // 0x108
	private long m_EndTime; // 0x110
	private bool m_HasAllChannelExpired; // 0x118

	// Methods

	// RVA: 0x3B73A30 Offset: 0x3B73A30 VA: 0x3B73A30
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B73ADC Offset: 0x3B73ADC VA: 0x3B73ADC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B73D94 Offset: 0x3B73D94 VA: 0x3B73D94 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3B73DF8 Offset: 0x3B73DF8 VA: 0x3B73DF8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3B73E5C Offset: 0x3B73E5C VA: 0x3B73E5C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B73EC0 Offset: 0x3B73EC0 VA: 0x3B73EC0 Slot: 60
	protected override void SetRead() { }

	// RVA: 0x3B74258 Offset: 0x3B74258 VA: 0x3B74258
	private void RefreshItemIcon() { }

	// RVA: 0x3B744EC Offset: 0x3B744EC VA: 0x3B744EC
	private void RefreshItemDesc() { }

	// RVA: 0x3B745C8 Offset: 0x3B745C8 VA: 0x3B745C8
	private void RefreshItemGoPos() { }

	// RVA: 0x3B74CA0 Offset: 0x3B74CA0 VA: 0x3B74CA0
	private void RefreshItemSign() { }

	// RVA: 0x3B74EA8 Offset: 0x3B74EA8 VA: 0x3B74EA8
	private void OnChannelGotoBtnClick() { }

	// RVA: 0x3B74AFC Offset: 0x3B74AFC VA: 0x3B74AFC
	private void SetItemData(ChannelGoposSummaryData data) { }

	// RVA: 0x3B75180 Offset: 0x3B75180 VA: 0x3B75180 Slot: 59
	protected override void SetViewData(object data, int index) { }

	// RVA: 0x3B75334 Offset: 0x3B75334 VA: 0x3B75334
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3B75344 Offset: 0x3B75344 VA: 0x3B75344
	private void <RefreshItemSign>b__19_0() { }

	// RVA: 0x3B75370 Offset: 0x3B75370 VA: 0x3B75370
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B75378 Offset: 0x3B75378 VA: 0x3B75378
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3B75380 Offset: 0x3B75380 VA: 0x3B75380
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3B75388 Offset: 0x3B75388 VA: 0x3B75388
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3B75390 Offset: 0x3B75390 VA: 0x3B75390
	public void <>iFixBaseProxy_SetRead() { }

	// RVA: 0x3B75398 Offset: 0x3B75398 VA: 0x3B75398
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }
}
