// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudEmotionEntryController : UIHudButtonBaseController // TypeDefIndex: 21341
{

	// Fields
	private UIHudEmotionEntryView m_View; // 0xB8
	private bool m_HasHandledFirstFollowInMatch; // 0xC0
	private bool m_HasShownFollowEmoteOpenTips; // 0xC1
	private uint m_FollowMoveEffectDelayCall; // 0xC4
	private uint m_FollowEmoteButtonEffectDelayCall; // 0xC8
	private bool m_IsShowingFollowEmoteButtonEffect; // 0xCC
	private VisualInstanceHolder m_FollowMoveEffectHolder; // 0xD0
	private static readonly ResourceID FOLLOW_MOVE_EFFECT_RES_ID; // 0x0
	private static readonly ResourceID FOLLOW_EMOTE_BUTTON_EFFECT_RES_ID; // 0x4
	private const float FOLLOW_EMOTE_OPEN_EMOTE_TIPS_DURATION = 5;
	private const string FOLLOW_EMOTE_OPEN_EMOTE_TIPS_KEY = "T_54_SY_FOLLEWEMOTE_OPENEMOTE";
	private const string FOLLOW_EMOTE_OPEN_EMOTE_TIPS_ICON = "UI_Emote_Privilege_01_MoveEmote";
	private const string FOLLOW_EMOTE_OPEN_EMOTE_TIPS_EFFECT = "UIFX_UIHudTweenTips_Glow";
	private const string FOLLOW_MOVE_BECOME_LEADER_FAIL_STATE_TIPS = "T_54_R_TRAIN_BECOME_LEADER_FAIL_STATE";
	public const uint VISIBILITY_STATE_CARRY = 134217728;
	public const uint VISIBILITY_STATE_LOBBY_SOCIAL_HUD = 67108864;
	public const uint VISIBILITY_STATE_ALIVE_GHOST = 268435456;

	// Methods

	// RVA: 0x34EA760 Offset: 0x34EA760 VA: 0x34EA760
	public static ResourceID GetResourceID() { }

	// RVA: 0x34EA80C Offset: 0x34EA80C VA: 0x34EA80C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34EB1E0 Offset: 0x34EB1E0 VA: 0x34EB1E0
	private void OnLocalPlayerJSGhostKindChanged(int kind) { }

	// RVA: 0x34EAF70 Offset: 0x34EAF70 VA: 0x34EAF70
	private void RefreshAliveGhostState() { }

	// RVA: 0x34EB0A8 Offset: 0x34EB0A8 VA: 0x34EB0A8
	private void InitIsNewUI() { }

	// RVA: 0x34EB248 Offset: 0x34EB248 VA: 0x34EB248
	private void OnGameLoadingOver() { }

	// RVA: 0x34EB6F4 Offset: 0x34EB6F4 VA: 0x34EB6F4
	private void OnShow(bool show) { }

	// RVA: 0x34EB78C Offset: 0x34EB78C VA: 0x34EB78C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34EB9A4 Offset: 0x34EB9A4 VA: 0x34EB9A4
	private void OnUseMicrophone() { }

	// RVA: 0x34EC03C Offset: 0x34EC03C VA: 0x34EC03C
	private void OnCarryStateChanged() { }

	// RVA: 0x34EC18C Offset: 0x34EC18C VA: 0x34EC18C
	private void OnLobbySocialHudStateChanged(bool visible) { }

	// RVA: 0x34EC200 Offset: 0x34EC200 VA: 0x34EC200
	private void OnBtnEmotionEntryClick() { }

	// RVA: 0x34EC3C4 Offset: 0x34EC3C4 VA: 0x34EC3C4
	private void OnFollowMoveEmoteBubbleClick() { }

	// RVA: 0x34EC5F4 Offset: 0x34EC5F4 VA: 0x34EC5F4
	private bool IsHavePaintSprayerItem() { }

	// RVA: 0x34EBAE0 Offset: 0x34EBAE0 VA: 0x34EBAE0
	private void RequestOpenEmotionPanel(bool tryShowFollowEmoteOpenTips = false) { }

	// RVA: 0x34EC750 Offset: 0x34EC750 VA: 0x34EC750
	private void TryShowFollowEmoteOpenTips(Player localPlayer, Dictionary<uint, uint> emoteSlots) { }

	// RVA: 0x34ECBB0 Offset: 0x34ECBB0 VA: 0x34ECBB0
	private bool ShouldShowFollowEmoteOpenTips(Player localPlayer, Dictionary<uint, uint> emoteSlots) { }

	// RVA: 0x34ECD1C Offset: 0x34ECD1C VA: 0x34ECD1C
	private bool IsDefaultOrNoFollowMoveEmote(uint emotionID) { }

	// RVA: 0x34ED018 Offset: 0x34ED018 VA: 0x34ED018
	private void OnFollowEmoteStateChanged() { }

	// RVA: 0x34ED080 Offset: 0x34ED080 VA: 0x34ED080
	private void TryShowFollowMoveEffectOnFirstFollowed() { }

	// RVA: 0x34ED3B4 Offset: 0x34ED3B4 VA: 0x34ED3B4
	private void ShowFollowMoveEffectContainer(float duration) { }

	// RVA: 0x34ED680 Offset: 0x34ED680 VA: 0x34ED680
	private void OnFollowMoveEffectContainerTimeout() { }

	// RVA: 0x34EADF8 Offset: 0x34EADF8 VA: 0x34EADF8
	private void SetFollowMoveEffectActive(bool active) { }

	// RVA: 0x34EB4AC Offset: 0x34EB4AC VA: 0x34EB4AC
	private void ReleaseFollowMoveEffectContainer() { }

	// RVA: 0x34ED6EC Offset: 0x34ED6EC VA: 0x34ED6EC
	private void TryShowFollowEmoteButtonEffect() { }

	// RVA: 0x34ED8AC Offset: 0x34ED8AC VA: 0x34ED8AC
	private bool IsPlayingMoveRelatedEmote(Player player) { }

	// RVA: 0x34EDA18 Offset: 0x34EDA18 VA: 0x34EDA18
	private void ShowFollowEmoteButtonEffect(float duration) { }

	// RVA: 0x34EDC7C Offset: 0x34EDC7C VA: 0x34EDC7C
	private void OnFollowEmoteButtonEffectTimeout() { }

	// RVA: 0x34ED278 Offset: 0x34ED278 VA: 0x34ED278
	private void CancelFollowEmoteButtonEffectIfBecameLeader() { }

	// RVA: 0x34EB594 Offset: 0x34EB594 VA: 0x34EB594
	private void ReleaseFollowEmoteButtonEffect() { }

	// RVA: 0x34ECE3C Offset: 0x34ECE3C VA: 0x34ECE3C
	private bool HasMoveEmoteOnWheel(Dictionary<uint, uint> emoteSlots) { }

	// RVA: 0x34EDCE0 Offset: 0x34EDCE0 VA: 0x34EDCE0
	public void ShowEmoteGuide() { }

	// RVA: 0x34EDF20 Offset: 0x34EDF20 VA: 0x34EDF20 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x34EE05C Offset: 0x34EE05C VA: 0x34EE05C
	public void .ctor() { }

	// RVA: 0x34EE064 Offset: 0x34EE064 VA: 0x34EE064
	private static void .cctor() { }

	// RVA: 0x34EE0EC Offset: 0x34EE0EC VA: 0x34EE0EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34EE0F4 Offset: 0x34EE0F4 VA: 0x34EE0F4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
