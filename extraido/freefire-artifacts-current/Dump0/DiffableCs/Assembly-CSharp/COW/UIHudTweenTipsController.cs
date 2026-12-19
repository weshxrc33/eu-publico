// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudTweenTipsController : UIBaseController, IScheduledNotification // TypeDefIndex: 22188
{

	// Fields
	public const uint VISIBILITY_STATE_EighthTips = 268435456;
	public const uint VISIBILITY_STATE_EighthStation = 268435456;
	public const uint VISIBILITY_STATE_DIWALI25GP = 268435456;
	public const uint VISIBILITY_STATE_MapThrower = 134217728;
	private UIHudTweenTipsView m_View; // 0xB0
	private UIHudTweenTipsData m_ActiveMessage; // 0xB8
	private UIHudTweenTipsState m_PlaybackState; // 0xC0
	private float m_AnimationResumeTime; // 0xC8
	private string IconName_UAV; // 0xD0
	private string IconName_TeleportDoor; // 0xD8
	private string IconName_Zeppelin; // 0xE0
	private string IconName_GuildWar_Box; // 0xE8
	private string IconName_Training_Max_Killer; // 0xF0
	private string IconName_Bomb; // 0xF8
	private string IconName_Common; // 0x100
	private string IconName_Ludo_BonusDice; // 0x108
	private string IconName_Ludo_NoMove; // 0x110
	private string IconName_Zombie; // 0x118
	private string IconName_DeathMatchKillerKing; // 0x120
	private string IconName_HalloweenBoss; // 0x128
	private string Iconname_LockAirDrop; // 0x130
	private string Iconname_Football; // 0x138
	private string Iconname_IceWallMaker; // 0x140
	private string Iconname_HuntingGroundWave; // 0x148
	private string Iconname_SeafoodLittleGirl; // 0x150
	private string Iconname_SeafoodCookieShop; // 0x158
	private string Iconname_SocialLobbyRecruit; // 0x160
	private string Iconname_SeafoodGlassBridge; // 0x168
	private string Iconname_HomerSkillUAV; // 0x170
	private const string IconName_BooyahBountyRankingStatue = "UI_BDBR_icon_Trophy";
	private const float AnimDuration = 2;
	private float m_TimePlayed; // 0x178
	private bool m_PauseFinished; // 0x17C
	private UIAtlas m_DefaultIngameHudAtlas; // 0x180
	private UIAtlas m_DefaultBGAtlas; // 0x188
	private string m_DefaultBGSpriteName; // 0x190
	private int m_DefaultBGTopAnchorAbsolute; // 0x198
	private int m_DefaultBGBottomAnchorAbsolute; // 0x19C
	private int m_DefaultBGLeftAnchorAbsolute; // 0x1A0
	private int m_DefaultBGRightAnchorAbsolute; // 0x1A4
	private float m_DefaultMsgTxtPosX; // 0x1A8
	private uint m_AnchorEffectID; // 0x1AC
	private Color m_DefaultIconColor; // 0x1B0
	private Color m_DefaultTextColor; // 0x1C0
	private UILabel.Effect m_DefaultMessageTextEffectStyle; // 0x1D0

	// Methods

	// RVA: 0x399EFB0 Offset: 0x399EFB0 VA: 0x399EFB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x399F05C Offset: 0x399F05C VA: 0x399F05C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x399F3B4 Offset: 0x399F3B4 VA: 0x399F3B4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x399F5A4 Offset: 0x399F5A4 VA: 0x399F5A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x399F620 Offset: 0x399F620 VA: 0x399F620
	private void Update() { }

	// RVA: 0x399F740 Offset: 0x399F740 VA: 0x399F740
	private void LateUpdate() { }

	// RVA: 0x399F87C Offset: 0x399F87C VA: 0x399F87C
	private void SetMessageIconAsync(ResourceID iconRes) { }

	// RVA: 0x399F9C0 Offset: 0x399F9C0 VA: 0x399F9C0
	private void SetMessageTextColor(Color color) { }

	// RVA: 0x399FB2C Offset: 0x399FB2C VA: 0x399FB2C
	private void SetMessageIconColor(Color color) { }

	// RVA: 0x399FC24 Offset: 0x399FC24 VA: 0x399FC24
	private void SetMessageTextEffectStyle(bool useShadow = true) { }

	// RVA: 0x399FCFC Offset: 0x399FCFC VA: 0x399FCFC
	private void TrySetMsgLabelToCenterIfHasNoIcon() { }

	// RVA: 0x399FE9C Offset: 0x399FE9C VA: 0x399FE9C
	private void ApplyMessage(string message, float duration, InGameEventTipsType tipsType, int offset) { }

	// RVA: 0x39A043C Offset: 0x39A043C VA: 0x39A043C
	private void SetBG(InGameEventTipsType tipsType) { }

	// RVA: 0x39A0A58 Offset: 0x39A0A58 VA: 0x39A0A58
	private void SetBgSpriteName(string bgName, string bgAnchor = "") { }

	// RVA: 0x39A0E18 Offset: 0x39A0E18 VA: 0x39A0E18
	private void ApplyMessageWithIcon(string message, float duration, ResourceID iconRes, int yOffset, Color color) { }

	// RVA: 0x39A0FA8 Offset: 0x39A0FA8 VA: 0x39A0FA8
	private void ApplyMessageWithIconAndBg(string message, float duration, string iconRes, string bgRes, string bgAnchor, Color txtColor, bool useShadow, Color iconColor, bool disableAnimation) { }

	// RVA: 0x39A12B0 Offset: 0x39A12B0 VA: 0x39A12B0
	public void PlayBGEffect(ResourceID effectRes, float duration) { }

	// RVA: 0x39A14F0 Offset: 0x39A14F0 VA: 0x39A14F0
	private void OnAnchorEffectLoaded(uint uniqueID, ResourceID vfxResID, GameObject instance) { }

	// RVA: 0x39A16E0 Offset: 0x39A16E0 VA: 0x39A16E0
	private void DetachAnchorEffect() { }

	// RVA: 0x39A0690 Offset: 0x39A0690 VA: 0x39A0690
	private void SetData(string message, float duration, Color color, bool disableAnimation = false) { }

	// RVA: 0x39A17B4 Offset: 0x39A17B4 VA: 0x39A17B4
	public void ManualHide() { }

	// RVA: 0x39A0194 Offset: 0x39A0194 VA: 0x39A0194
	private string GetIconName(InGameEventTipsType tipsType, ref bool isDefaultIngameHudAtlasIcon) { }

	// RVA: 0x39A1830 Offset: 0x39A1830 VA: 0x39A1830
	public void ShowMessage(UIHudTweenTipsData data) { }

	// RVA: 0x39A1D08 Offset: 0x39A1D08 VA: 0x39A1D08 Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x39A1A1C Offset: 0x39A1A1C VA: 0x39A1A1C
	private void DisplayMessage(UIHudTweenTipsData data) { }

	// RVA: 0x39A1E78 Offset: 0x39A1E78 VA: 0x39A1E78
	private void OnTweenTipsVisibilityChanged() { }

	// RVA: 0x39A1DE4 Offset: 0x39A1DE4 VA: 0x39A1DE4
	private void ApplyVisibilityState() { }

	// RVA: 0x39A1EEC Offset: 0x39A1EEC VA: 0x39A1EEC Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x399F420 Offset: 0x399F420 VA: 0x399F420
	private void ClearDisplayState() { }

	// RVA: 0x39A1FBC Offset: 0x39A1FBC VA: 0x39A1FBC Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x399F800 Offset: 0x399F800 VA: 0x399F800
	private Vector3 GetMessagePos() { }

	// RVA: 0x39A2028 Offset: 0x39A2028 VA: 0x39A2028
	public void .ctor() { }

	// RVA: 0x39A2388 Offset: 0x39A2388 VA: 0x39A2388
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39A2390 Offset: 0x39A2390 VA: 0x39A2390
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x39A2398 Offset: 0x39A2398 VA: 0x39A2398
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x39A23A0 Offset: 0x39A23A0 VA: 0x39A23A0
	public void <>iFixBaseProxy_OnDestroy() { }
}
