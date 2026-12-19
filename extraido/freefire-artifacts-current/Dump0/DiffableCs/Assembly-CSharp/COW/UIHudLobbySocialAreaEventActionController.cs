// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLobbySocialAreaEventActionController : UIBaseController // TypeDefIndex: 17451
{

	// Fields
	public const string LocKeySeesawSeatOccupied = "T_54_ZP_NINTH_SYS_CROWDED";
	public const string LocKeyDancePoolSoftClose = "T_54_JC_SOCIALHUB_PLAYZONECLOSE";
	private static readonly Dictionary<uint, UIHudLobbySocialAreaEventActionController.EventActionRes> s_ActionResMap; // 0x0
	private UIHudLobbySocialAreaEventActionView m_View; // 0xB0
	public UIHudLobbySocialAreaEventActionController.EEventActionType m_CurrentType; // 0xB8
	private HMGPJFPFGNN m_TargetPlayerID; // 0xC0
	private bool m_GetOnSeesawInteractGray; // 0xD8
	private VisualInstanceHolder m_BtnVFXHolder; // 0xE0
	private ResourceID m_BtnVFXResourceID; // 0xE8
	private UIHudLobbySocialAreaTargetPlayerActionController m_TargetCtrl; // 0xF0

	// Properties
	public UIHudLobbySocialAreaEventActionController.EEventActionType CurrentType { get; }
	public HMGPJFPFGNN TargetPlayerID { get; }

	// Methods

	// RVA: 0x2260448 Offset: 0x2260448 VA: 0x2260448
	public UIHudLobbySocialAreaEventActionController.EEventActionType get_CurrentType() { }

	// RVA: 0x22604A8 Offset: 0x22604A8 VA: 0x22604A8
	public HMGPJFPFGNN get_TargetPlayerID() { }

	// RVA: 0x226051C Offset: 0x226051C VA: 0x226051C
	public Vector2 GetBtnSize() { }

	// RVA: 0x2260648 Offset: 0x2260648 VA: 0x2260648
	public static ResourceID GetResourceID() { }

	// RVA: 0x22606FC Offset: 0x22606FC VA: 0x22606FC
	public static bool IsLobbySocialObjectType(UIHudLobbySocialAreaEventActionController.EEventActionType actionType) { }

	// RVA: 0x2260764 Offset: 0x2260764 VA: 0x2260764 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2260A6C Offset: 0x2260A6C VA: 0x2260A6C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2260C04 Offset: 0x2260C04 VA: 0x2260C04
	private void ApplyActionButtonIconColor(Color color) { }

	// RVA: 0x2260DDC Offset: 0x2260DDC VA: 0x2260DDC
	private bool IsShowTargetPlayerType(UIHudLobbySocialAreaEventActionController.EEventActionType t) { }

	// RVA: 0x2260E40 Offset: 0x2260E40 VA: 0x2260E40
	public void ShowAction(UIHudLobbySocialAreaEventActionController.EEventActionType type, HMGPJFPFGNN targetPlayerID, EventLogger.ESocialHubPersonalInfoTriggerSource source = 0) { }

	// RVA: 0x2261D1C Offset: 0x2261D1C VA: 0x2261D1C
	private void SetBtnColor(UIHudLobbySocialAreaEventActionController.EEventActionType type) { }

	// RVA: 0x22624E0 Offset: 0x22624E0 VA: 0x22624E0
	public bool IsGetOnSeesawSeatOccupiedGray() { }

	// RVA: 0x2261ADC Offset: 0x2261ADC VA: 0x2261ADC
	private void SetVFX(UIHudLobbySocialAreaEventActionController.EEventActionType type) { }

	// RVA: 0x226272C Offset: 0x226272C VA: 0x226272C
	private void PlayBtnVFX(ResourceID resourceID) { }

	// RVA: 0x2260B30 Offset: 0x2260B30 VA: 0x2260B30
	private void TryReleaseDanceVFXHolder() { }

	// RVA: 0x22613EC Offset: 0x22613EC VA: 0x22613EC
	public void HideAction() { }

	// RVA: 0x2261580 Offset: 0x2261580 VA: 0x2261580
	private void ApplyRes(UIHudLobbySocialAreaEventActionController.EventActionRes res) { }

	// RVA: 0x2261768 Offset: 0x2261768 VA: 0x2261768
	private void TryApplyEmoteJoinIconOverride(UIHudLobbySocialAreaEventActionController.EEventActionType type, HMGPJFPFGNN targetPlayerID) { }

	// RVA: 0x2262980 Offset: 0x2262980 VA: 0x2262980
	private void OnBtnActionClick() { }

	// RVA: 0x22645F4 Offset: 0x22645F4 VA: 0x22645F4
	private void OnBtnCloseClick() { }

	// RVA: 0x2263410 Offset: 0x2263410 VA: 0x2263410
	private void OnTakePhotoClick(Player lp) { }

	// RVA: 0x2263728 Offset: 0x2263728 VA: 0x2263728
	private void OnDancePoolDJInteractClick() { }

	// RVA: 0x2263828 Offset: 0x2263828 VA: 0x2263828
	private void OnLobbyLWInteractClick() { }

	// RVA: 0x22644F4 Offset: 0x22644F4 VA: 0x22644F4
	private void OnResetDeformClick() { }

	// RVA: 0x2263928 Offset: 0x2263928 VA: 0x2263928
	private void OnCatapultLaunchClick(Player lp) { }

	// RVA: 0x2263AF0 Offset: 0x2263AF0 VA: 0x2263AF0
	private void OnLobbySocialObjectActionClick(Player lp) { }

	// RVA: 0x2264740 Offset: 0x2264740 VA: 0x2264740
	private void Log9AnniversarySceneInteraction(DJPPHMNBDGN triggerType, uint triggerID) { }

	// RVA: 0x2264A0C Offset: 0x2264A0C VA: 0x2264A0C
	private void ShowEmoteJoinFailTips(UIHudLobbySocialAreaEventActionController.EEventActionType type) { }

	// RVA: 0x2264008 Offset: 0x2264008 VA: 0x2264008
	private void OnEmoteJoinActionClick(Player lp) { }

	// RVA: 0x226301C Offset: 0x226301C VA: 0x226301C
	private void OnDancePoolStartClick(Player lp) { }

	// RVA: 0x2262C10 Offset: 0x2262C10 VA: 0x2262C10
	private void OnDancePoolJoinClick(Player lp) { }

	// RVA: 0x2264BB0 Offset: 0x2264BB0 VA: 0x2264BB0
	private bool TryBlockDancePoolBySoftClose() { }

	// RVA: 0x2262DE8 Offset: 0x2262DE8 VA: 0x2262DE8
	private void OnCarryPlayerClick(Player lp) { }

	// RVA: 0x22631AC Offset: 0x22631AC VA: 0x22631AC
	private void OnLobbyLWRecruitClick(Player lp) { }

	// RVA: 0x22632C8 Offset: 0x22632C8 VA: 0x22632C8
	private void OnSpectatorCamClick(Player lp) { }

	// RVA: 0x22643A4 Offset: 0x22643A4 VA: 0x22643A4
	private void OnRewardPoolLookClick() { }

	// RVA: 0x226444C Offset: 0x226444C VA: 0x226444C
	private void OnRewardPoolClaimClick() { }

	// RVA: 0x2263668 Offset: 0x2263668 VA: 0x2263668
	private void OnExitClick(Player lp) { }

	// RVA: 0x2261DF8 Offset: 0x2261DF8 VA: 0x2261DF8
	private void SetIconSprite(UIHudLobbySocialAreaEventActionController.EEventActionType type) { }

	// RVA: 0x2261F64 Offset: 0x2261F64 VA: 0x2261F64
	private void SetCloseBtnState(UIHudLobbySocialAreaEventActionController.EEventActionType type) { }

	// RVA: 0x2264D58 Offset: 0x2264D58 VA: 0x2264D58
	public void .ctor() { }

	// RVA: 0x2264E5C Offset: 0x2264E5C VA: 0x2264E5C
	private static void .cctor() { }

	// RVA: 0x226598C Offset: 0x226598C VA: 0x226598C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2265994 Offset: 0x2265994 VA: 0x2265994
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EEventActionType // TypeDefIndex: 17449
{

	// Fields
	public int value__; // 0x0
	public const UIHudLobbySocialAreaEventActionController.EEventActionType None = 0;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType DancePoolJoin = 1;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType DancePoolStart = 2;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType CarryPlayer = 3;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType LobbyLWRecruit = 5;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType SpectatorCam = 6;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType ExitCarryPlayer = 8;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType ExitDancePool = 9;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType DancePoolDJInteract = 10;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType GetOnChair = 11;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType GetOffChair = 12;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType GetOnSeesaw = 13;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType GetOffSeesaw = 14;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType EnterCatapult = 15;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType LeaveCatapult = 16;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType CatapultLaunch = 17;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType TakePhoto = 18;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType ShowTargetPlayer = 20;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType DuoEmoteJoin = 21;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType CooperateEmoteJoin = 22;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType FollowEmote = 23;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType SuperEmoteInteractive = 24;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType RewardPoolLook = 25;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType RewardPoolClaim = 26;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType ResetDeform = 27;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType LobbyLWInteract = 29;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType FollowMoveEmote = 30;
	public const UIHudLobbySocialAreaEventActionController.EEventActionType Exit = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EventActionRes // TypeDefIndex: 17450
{

	// Fields
	public string Icon; // 0x10
	public string LocKey; // 0x18

	// Methods

	// RVA: 0x2265984 Offset: 0x2265984 VA: 0x2265984
	public void .ctor() { }
}
