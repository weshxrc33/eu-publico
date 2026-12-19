// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudFollowEmoteController : UIBaseController, INotifyHudConfigChanged // TypeDefIndex: 21390
{

	// Fields
	private UIHudFollowEmoteView m_View; // 0xB0
	public static int UPDATE_INTERVAL_FRAME_COUNT; // 0x0
	private HMGPJFPFGNN m_FollowBtnFollowPlayerID; // 0xB8
	private int m_FollowTeamIndex; // 0xD0
	private const string FOLLOW_EMOTE_GLOW_ONCE_EFFECT = "UIFX_UIHUDFOLLOWEMOTE_GLOWONCE";
	private const string FOLLOW_EMOTE_LOADING_EFFECT = "UIFX_UIHUDFOLLOWEMOTE_LOADING";
	private const float FOLLOW_EMOTE_GLOW_ONCE_LIFETIME = 0.5;
	private ResourceID m_FollowEmoteGlowOnceEffect; // 0xD4
	private ResourceID m_FollowEmoteLoadingEffect; // 0xD8
	private uint m_FollowLoadingEffect; // 0xDC
	private bool m_HaveShowFollowBtn; // 0xE0
	private bool m_HideByCabinCountdown; // 0xE1

	// Methods

	// RVA: 0x351C6E4 Offset: 0x351C6E4 VA: 0x351C6E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x351C790 Offset: 0x351C790 VA: 0x351C790 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x351C90C Offset: 0x351C90C VA: 0x351C90C Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x351CEC0 Offset: 0x351CEC0 VA: 0x351CEC0
	private void OnCabinWaitingTimeLessThenFiveSecond(int remainSecond) { }

	// RVA: 0x351CF58 Offset: 0x351CF58 VA: 0x351CF58
	private void OnUIChangeFromWaitingToBattle() { }

	// RVA: 0x351CFE8 Offset: 0x351CFE8 VA: 0x351CFE8 Slot: 56
	public void NotifyHudConfigChanged(HudConfigItem config) { }

	// RVA: 0x351D068 Offset: 0x351D068 VA: 0x351D068
	private void ApplyAlpha(float alpha) { }

	// RVA: 0x351D150 Offset: 0x351D150 VA: 0x351D150
	private void ApplyButtonAlpha(UIButton btn, float alpha) { }

	// RVA: 0x351CC94 Offset: 0x351CC94 VA: 0x351CC94
	private void HideAllBtn() { }

	// RVA: 0x351D2D8 Offset: 0x351D2D8 VA: 0x351D2D8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x351D46C Offset: 0x351D46C VA: 0x351D46C
	private void Update() { }

	// RVA: 0x351D700 Offset: 0x351D700 VA: 0x351D700
	private void UpdateFollowEmoteBtnState(Player localPlayer, MatchTeam localTeam) { }

	// RVA: 0x351DD54 Offset: 0x351DD54 VA: 0x351DD54
	private int GetFollowingTargetIndex(Player localPlayer, MatchTeam localTeam) { }

	// RVA: 0x351E1D0 Offset: 0x351E1D0 VA: 0x351E1D0
	private bool CanFollowEmoteTarget(Player target, Player localPlayer) { }

	// RVA: 0x351E9E8 Offset: 0x351E9E8 VA: 0x351E9E8
	private static HMGPJFPFGNN GetLocalFollowQueueLeaderId(Player localPlayer) { }

	// RVA: 0x351E608 Offset: 0x351E608 VA: 0x351E608
	private bool IsTargetInLocalFollowQueue(Player target, Player localPlayer) { }

	// RVA: 0x351EB58 Offset: 0x351EB58 VA: 0x351EB58
	private void OnDriverBtnClick() { }

	// RVA: 0x351EC1C Offset: 0x351EC1C VA: 0x351EC1C
	private void OnFollowBtnClick() { }

	// RVA: 0x351CB70 Offset: 0x351CB70 VA: 0x351CB70
	private bool IsFollowBtnDisabledInUGC() { }

	// RVA: 0x351E350 Offset: 0x351E350 VA: 0x351E350
	private void ShowFollowBtn(int followIndex) { }

	// RVA: 0x351E070 Offset: 0x351E070 VA: 0x351E070
	private void ShowFollowingBtn(int followIndex) { }

	// RVA: 0x351F128 Offset: 0x351F128 VA: 0x351F128
	private void HideAllFollowTarget() { }

	// RVA: 0x351F29C Offset: 0x351F29C VA: 0x351F29C
	private void ShowFollowingTarget(int followIndex) { }

	// RVA: 0x351DC28 Offset: 0x351DC28 VA: 0x351DC28
	private void HideFollowBtn() { }

	// RVA: 0x351F408 Offset: 0x351F408 VA: 0x351F408
	private void HideDriverBtn() { }

	// RVA: 0x351EE28 Offset: 0x351EE28 VA: 0x351EE28
	private void PlayGlowOnceEffect(GameObject effectRoot) { }

	// RVA: 0x351CDB8 Offset: 0x351CDB8 VA: 0x351CDB8
	private void InitLoadingEffects() { }

	// RVA: 0x351F4E4 Offset: 0x351F4E4 VA: 0x351F4E4
	private void InitLoadingEffect(Transform root, ref uint holder) { }

	// RVA: 0x351D398 Offset: 0x351D398 VA: 0x351D398
	private void DetachLoadingEffects() { }

	// RVA: 0x351F79C Offset: 0x351F79C VA: 0x351F79C
	public void .ctor() { }

	// RVA: 0x351F86C Offset: 0x351F86C VA: 0x351F86C
	private static void .cctor() { }

	// RVA: 0x351F8BC Offset: 0x351F8BC VA: 0x351F8BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x351F8C4 Offset: 0x351F8C4 VA: 0x351F8C4
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x351F8CC Offset: 0x351F8CC VA: 0x351F8CC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
