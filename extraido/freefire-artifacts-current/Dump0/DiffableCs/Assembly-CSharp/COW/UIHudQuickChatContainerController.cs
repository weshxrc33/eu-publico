// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudQuickChatContainerController : UIBaseController // TypeDefIndex: 21846
{

	// Fields
	private const int QuickChatViewPrewarmCount = 2;
	private UIHudQuickChatContainerView m_View; // 0xB0
	private List<QuickChatShowItem> m_ShowQueue; // 0xB8
	private Queue<QuickChatView> m_LabelPool; // 0xC0
	private uint m_UpdateCallID; // 0xC8
	private uint m_LayoutRefreshDelayCallID; // 0xCC
	private int m_BGOrigHeight; // 0xD0
	private bool m_IsQuickChatLayoutDirty; // 0xD4
	private QuickChatView m_CommunicationRestrictionHintView; // 0xD8
	private uint m_uMutliThumbHideDelayCallID; // 0xE0
	private int m_nMutliThumbTimes; // 0xE4
	private bool m_IsStartMatchEndShow; // 0xE8
	private int m_MatchEndThumbUpCount; // 0xEC
	public static float BR_MATCHENDLIKE_HEIGHT_WITH_FEEDBACK; // 0x0
	public static float BR_MATCHENDLIKE_HEIGHT_WITH_NO_FEEDBACK; // 0x4
	public static float CS_MATCHENDLIKE_HEIGHT_WITH_FEEDBACK; // 0x8
	public static float CS_MATCHENDLIKE_HEIGHT_WITH_NO_FEEDBACK; // 0xC
	private bool m_DisabledByAdminSession; // 0xF0
	private Dictionary<uint, LevelObjectQuickChatData> m_LevelObjectQuickChatData; // 0xF8

	// Methods

	// RVA: 0x380D93C Offset: 0x380D93C VA: 0x380D93C
	public void DisableForAdminSession() { }

	// RVA: 0x380DAD4 Offset: 0x380DAD4 VA: 0x380DAD4
	private void RecycleAllShowItems() { }

	// RVA: 0x380DD9C Offset: 0x380DD9C VA: 0x380DD9C
	private void RecycleCommunicationMessageShowItems() { }

	// RVA: 0x380DFE8 Offset: 0x380DFE8 VA: 0x380DFE8
	internal static bool CanUseCommunicationFeatures() { }

	// RVA: 0x380E0D8 Offset: 0x380E0D8 VA: 0x380E0D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x380EC8C Offset: 0x380EC8C VA: 0x380EC8C
	private void TryShowCommunicationRestrictionHint() { }

	// RVA: 0x380F13C Offset: 0x380F13C VA: 0x380F13C
	private void UpdateCommunicationRestrictionHintVisibility() { }

	// RVA: 0x380DC18 Offset: 0x380DC18 VA: 0x380DC18
	private void HideCommunicationRestrictionHint(bool refreshLayout = true) { }

	// RVA: 0x380E978 Offset: 0x380E978 VA: 0x380E978
	private void PrewarmQuickChatViewPool() { }

	// RVA: 0x380EF18 Offset: 0x380EF18 VA: 0x380EF18
	private QuickChatView GetQuickChatViewFromPool() { }

	// RVA: 0x380F2E8 Offset: 0x380F2E8 VA: 0x380F2E8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x380F860 Offset: 0x380F860 VA: 0x380F860
	public static ResourceID GetResourceID() { }

	// RVA: 0x380F90C Offset: 0x380F90C VA: 0x380F90C
	private static void OnCSMvpLikeEffectAttached(uint uniqueID, ResourceID resourceID, GameObject instance) { }

	// RVA: 0x380FA08 Offset: 0x380FA08 VA: 0x380FA08
	internal static bool IsCSRoundMvpPraise(GHCFMAEHCOF res, bool isThumbUp) { }

	// RVA: 0x380FA98 Offset: 0x380FA98 VA: 0x380FA98
	private void OnRecvQuickChat(HudRecvQuickChatMessageContext ctx) { }

	// RVA: 0x38121E4 Offset: 0x38121E4 VA: 0x38121E4
	private void OnRecvTeamChat(HudRecvTeamChatMessageContext ctx) { }

	// RVA: 0x3812920 Offset: 0x3812920 VA: 0x3812920
	private void OnRecvQuickChatV2Message(InGameQuickChatV2Message msg) { }

	// RVA: 0x3812C5C Offset: 0x3812C5C VA: 0x3812C5C
	private string GetQuickChatV2ShowText(InGameQuickChatV2Message msg, InGameQuickChatV2 config, Player sender) { }

	// RVA: 0x38130B0 Offset: 0x38130B0 VA: 0x38130B0
	private void TryShowQuickChatV2Text(Player sender, string txt) { }

	// RVA: 0x38125C4 Offset: 0x38125C4 VA: 0x38125C4
	private void TryShowTeamChatText(ClientInGameChatMessage msg, Player p) { }

	// RVA: 0x3811D7C Offset: 0x3811D7C VA: 0x3811D7C
	private void TryShowQuickChatText(GHCFMAEHCOF res, Player p, string txt, string responseIcon = "") { }

	// RVA: 0x3813660 Offset: 0x3813660 VA: 0x3813660
	public bool TryShowSystemMessage(string message) { }

	// RVA: 0x380DB38 Offset: 0x380DB38 VA: 0x380DB38
	private void HideThumbUpViewAndClearTimes() { }

	// RVA: 0x3811C1C Offset: 0x3811C1C VA: 0x3811C1C
	private void DelayHideThumbUpView() { }

	// RVA: 0x3813410 Offset: 0x3813410 VA: 0x3813410
	private void AddQuickChatShowItem(QuickChatShowItem showItem) { }

	// RVA: 0x38138EC Offset: 0x38138EC VA: 0x38138EC
	private void UpdateQuickChatShow() { }

	// RVA: 0x3814230 Offset: 0x3814230 VA: 0x3814230
	private void UpdateQuickChatHelpPurchaseShow(AskCSPurchaseInfo ctx) { }

	// RVA: 0x3813C84 Offset: 0x3813C84 VA: 0x3813C84
	private void UpdateTeamParachuteMarkPOIDistance() { }

	// RVA: 0x3814704 Offset: 0x3814704 VA: 0x3814704
	private void UpdateQuickChatTeamParachuteMarkPOI(UiTeamParachuteModeChangeContext ctx) { }

	// RVA: 0x380F070 Offset: 0x380F070 VA: 0x380F070
	private void ResetPositionAndScrollToBottom() { }

	// RVA: 0x3814B50 Offset: 0x3814B50 VA: 0x3814B50
	private void MarkQuickChatLayoutRefreshDirty() { }

	// RVA: 0x3814F68 Offset: 0x3814F68 VA: 0x3814F68
	private void FlushQuickChatLayoutRefresh() { }

	// RVA: 0x3814C9C Offset: 0x3814C9C VA: 0x3814C9C
	private void ApplyQuickChatLayoutRefresh() { }

	// RVA: 0x3814FE0 Offset: 0x3814FE0 VA: 0x3814FE0
	private void OnStartMatchEndShow() { }

	// RVA: 0x38150F0 Offset: 0x38150F0 VA: 0x38150F0
	private void OnMatchEnd() { }

	// RVA: 0x380F664 Offset: 0x380F664 VA: 0x380F664
	private void ClearQuickChatDelay() { }

	// RVA: 0x3815198 Offset: 0x3815198 VA: 0x3815198 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3811B14 Offset: 0x3811B14 VA: 0x3811B14
	private void RecordAndShowMatchEndThumbUp(int count) { }

	// RVA: 0x380F608 Offset: 0x380F608 VA: 0x380F608
	private void LogRequestMatchEndThumbUp() { }

	// RVA: 0x3815230 Offset: 0x3815230 VA: 0x3815230
	private void OnUGCFactionChange(UgcPlayerFactionquickmessageChangedContext ctx) { }

	// RVA: 0x3815974 Offset: 0x3815974 VA: 0x3815974
	private void OnCancelSendQuickChat(uint value) { }

	// RVA: 0x3815AA0 Offset: 0x3815AA0 VA: 0x3815AA0
	private void OnSendQuickChat(uint value, uint objectId) { }

	// RVA: 0x3815DBC Offset: 0x3815DBC VA: 0x3815DBC
	private void DelaySendQuickChat(uint value) { }

	// RVA: 0x3816120 Offset: 0x3816120 VA: 0x3816120
	public void .ctor() { }

	// RVA: 0x381622C Offset: 0x381622C VA: 0x381622C
	private static void .cctor() { }

	// RVA: 0x3816280 Offset: 0x3816280 VA: 0x3816280
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3816288 Offset: 0x3816288 VA: 0x3816288
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3816290 Offset: 0x3816290 VA: 0x3816290
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 21845
{

	// Fields
	public UIHudQuickChatContainerController <>4__this; // 0x10
	public uint value; // 0x18

	// Methods

	// RVA: 0x3816298 Offset: 0x3816298 VA: 0x3816298
	public void .ctor() { }

	// RVA: 0x38162A0 Offset: 0x38162A0 VA: 0x38162A0
	internal void <OnSendQuickChat>b__0() { }
}
