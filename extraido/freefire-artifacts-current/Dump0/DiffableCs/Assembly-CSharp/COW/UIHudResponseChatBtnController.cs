// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudResponseChatBtnController : UIBaseController // TypeDefIndex: 21924
{

	// Fields
	private UIHudResponseChatBtnView m_View; // 0xB0
	private uint m_DisappearCallID; // 0xB8
	private uint m_ResponseChatID; // 0xBC
	private HMGPJFPFGNN m_PlayerID; // 0xC0
	private uint m_LevelObjectType; // 0xD8
	private uint m_ItemID; // 0xDC
	private IngameQuickChatData m_quickChatData; // 0xE0
	private Vector3 m_AutoEnemyMarkPos; // 0xE8
	private KOIFGIOEOBH m_AutoEnemyMarkState; // 0xF4
	private bool m_IsAutoEnemyMarkState; // 0xF8
	private uint m_AutoEnemyMarkDelayCallId; // 0xFC
	private float m_MarkCD; // 0x100

	// Properties
	private UIHudQuickChatV2ComboController ComboCtrl { get; }

	// Methods

	// RVA: 0x38622F8 Offset: 0x38622F8 VA: 0x38622F8
	private UIHudQuickChatV2ComboController get_ComboCtrl() { }

	// RVA: 0x38623C0 Offset: 0x38623C0 VA: 0x38623C0
	private bool CanUseCommunicationFeatures() { }

	// RVA: 0x38624C0 Offset: 0x38624C0 VA: 0x38624C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x386256C Offset: 0x386256C VA: 0x386256C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3862F40 Offset: 0x3862F40 VA: 0x3862F40 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3863220 Offset: 0x3863220 VA: 0x3863220
	private void RefreshTeammateEighthIcon(uint PlayerID, uint iconType) { }

	// RVA: 0x3862C78 Offset: 0x3862C78 VA: 0x3862C78
	private void RefreshEightInLandState() { }

	// RVA: 0x3862DD4 Offset: 0x3862DD4 VA: 0x3862DD4
	private void RefreshIIV1v1BattleSceneLikeHUD(GEvent data) { }

	// RVA: 0x386329C Offset: 0x386329C VA: 0x386329C
	private void RefreshIIVFloatingLandHUD(uint PlayerID, uint joinTime) { }

	// RVA: 0x3863410 Offset: 0x3863410 VA: 0x3863410
	private void OnRecvQuickChatMsg(HudRecvQuickChatMessageContext ctx) { }

	// RVA: 0x38644D4 Offset: 0x38644D4 VA: 0x38644D4 Slot: 39
	public override void Show() { }

	// RVA: 0x3864540 Offset: 0x3864540 VA: 0x3864540 Slot: 40
	public override void Hide() { }

	// RVA: 0x3864038 Offset: 0x3864038 VA: 0x3864038
	private void SetResponseBg(int playerIndex, byte teamId) { }

	// RVA: 0x38647E0 Offset: 0x38647E0 VA: 0x38647E0
	private void OnBtnClick() { }

	// RVA: 0x3864CD0 Offset: 0x3864CD0 VA: 0x3864CD0
	private bool HasTeammateInTeam() { }

	// RVA: 0x3864E2C Offset: 0x3864E2C VA: 0x3864E2C
	private void OnHitEnemyByServer(HitEnemyByServerNotifyContext ctx) { }

	// RVA: 0x38651C0 Offset: 0x38651C0 VA: 0x38651C0
	private void OnAutoEnemyMarkBtnClick() { }

	// RVA: 0x38655F8 Offset: 0x38655F8 VA: 0x38655F8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38642A0 Offset: 0x38642A0 VA: 0x38642A0
	private void NotifyComboShow() { }

	// RVA: 0x38645AC Offset: 0x38645AC VA: 0x38645AC
	private void NotifyComboHide() { }

	// RVA: 0x38656F4 Offset: 0x38656F4 VA: 0x38656F4
	private void OnAutoEnemyMarkEnterCD() { }

	// RVA: 0x386585C Offset: 0x386585C VA: 0x386585C
	private void OnUGCFactionChange(UgcPlayerFactionquickmessageChangedContext ctx) { }

	// RVA: 0x3865B88 Offset: 0x3865B88 VA: 0x3865B88
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3865C7C Offset: 0x3865C7C VA: 0x3865C7C
	private void <OnRecvQuickChatMsg>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x3865CBC Offset: 0x3865CBC VA: 0x3865CBC
	private void <OnHitEnemyByServer>b__28_0() { }

	// RVA: 0x3865E20 Offset: 0x3865E20 VA: 0x3865E20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3865E28 Offset: 0x3865E28 VA: 0x3865E28
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3865E30 Offset: 0x3865E30 VA: 0x3865E30
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3865E38 Offset: 0x3865E38 VA: 0x3865E38
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3865E40 Offset: 0x3865E40 VA: 0x3865E40
	public void <>iFixBaseProxy_OnUIDestory() { }
}
