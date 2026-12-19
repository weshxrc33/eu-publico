// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINotificationSettingController : UISettingContentBase // TypeDefIndex: 19106
{

	// Fields
	private UINotificationsSettingView m_View; // 0xC0
	private bool m_PreInviteNotify; // 0xC8
	private bool m_IsClickBarrageSwitchToggle; // 0xC9
	private Dictionary<int, UICommonSettingContentController> m_CtrlList; // 0xD0
	private Dictionary<int, CommonSettingContentData> m_DataList; // 0xD8

	// Methods

	// RVA: 0x2A306C4 Offset: 0x2A306C4 VA: 0x2A306C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A30770 Offset: 0x2A30770 VA: 0x2A30770 Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x2A309E8 Offset: 0x2A309E8 VA: 0x2A309E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A316C4 Offset: 0x2A316C4 VA: 0x2A316C4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2A3189C Offset: 0x2A3189C VA: 0x2A3189C
	private void Start() { }

	// RVA: 0x2A31590 Offset: 0x2A31590 VA: 0x2A31590
	private void ResetScrollViewWidth() { }

	// RVA: 0x2A31910 Offset: 0x2A31910 VA: 0x2A31910 Slot: 28
	protected override void OnUIOpen() { }

	[IteratorStateMachine]
	// RVA: 0x2A3198C Offset: 0x2A3198C VA: 0x2A3198C
	private IEnumerator RefreshScroll() { }

	// RVA: 0x2A310E0 Offset: 0x2A310E0 VA: 0x2A310E0
	private CommonSettingContentData CreateCupMatchData() { }

	// RVA: 0x2A323C0 Offset: 0x2A323C0 VA: 0x2A323C0
	private CommonSettingItemDataToggleBtns CreateStrangerData() { }

	// RVA: 0x2A3271C Offset: 0x2A3271C VA: 0x2A3271C
	private CommonSettingItemDataToggleBtns CreateBookingData() { }

	// RVA: 0x2A32A78 Offset: 0x2A32A78 VA: 0x2A32A78
	private CommonSettingItemDataToggleBtns CreateAcceptInviteData() { }

	// RVA: 0x2A32DD4 Offset: 0x2A32DD4 VA: 0x2A32DD4
	private CommonSettingItemDataToggleBtns CreateFriendRecommendData() { }

	// RVA: 0x2A33130 Offset: 0x2A33130 VA: 0x2A33130
	private CommonSettingItemDataToggleBtns CreateChatBubbletData() { }

	// RVA: 0x2A334C4 Offset: 0x2A334C4 VA: 0x2A334C4
	private CommonSettingItemDataToggleBtns CreateNotifyFriendApplyData() { }

	// RVA: 0x2A30E88 Offset: 0x2A30E88 VA: 0x2A30E88
	private CommonSettingContentData CreateBlock1Data() { }

	// RVA: 0x2A34634 Offset: 0x2A34634 VA: 0x2A34634
	private CommonSettingItemDataToggleBtns CreateTeamUpRecommendData() { }

	// RVA: 0x2A34178 Offset: 0x2A34178 VA: 0x2A34178
	private CommonSettingItemDataToggleBtns CreateLobbyVibrationData() { }

	// RVA: 0x2A33CCC Offset: 0x2A33CCC VA: 0x2A33CCC
	private CommonSettingItemDataToggleBtns CreateGameResultInviteRecommendData() { }

	// RVA: 0x2A33820 Offset: 0x2A33820 VA: 0x2A33820
	private CommonSettingItemDataToggleBtns CreateGameResultFriendRecommendData() { }

	// RVA: 0x2A31F14 Offset: 0x2A31F14 VA: 0x2A31F14
	private CommonSettingItemDataToggleBtns CreateRequestJoinCupTeamData() { }

	// RVA: 0x2A31A68 Offset: 0x2A31A68 VA: 0x2A31A68
	private CommonSettingItemDataToggleBtns CreateCupInviteData() { }

	// RVA: 0x2A34AF0 Offset: 0x2A34AF0 VA: 0x2A34AF0
	private void OnStrangerOn() { }

	// RVA: 0x2A34BA0 Offset: 0x2A34BA0 VA: 0x2A34BA0
	private void OnStrangerOff() { }

	// RVA: 0x2A34C50 Offset: 0x2A34C50 VA: 0x2A34C50
	private void OnBookingOn() { }

	// RVA: 0x2A34D00 Offset: 0x2A34D00 VA: 0x2A34D00
	private void OnBookingOff() { }

	// RVA: 0x2A34DB0 Offset: 0x2A34DB0 VA: 0x2A34DB0
	private void OnAcceptInviteOn() { }

	// RVA: 0x2A34E60 Offset: 0x2A34E60 VA: 0x2A34E60
	private void OnAcceptInviteOff() { }

	// RVA: 0x2A34F10 Offset: 0x2A34F10 VA: 0x2A34F10
	private void OnFriendRecommendOn() { }

	// RVA: 0x2A34FC0 Offset: 0x2A34FC0 VA: 0x2A34FC0
	private void OnFriendRecommendOff() { }

	// RVA: 0x2A35070 Offset: 0x2A35070 VA: 0x2A35070
	private void OnChatBubbleOn() { }

	// RVA: 0x2A35120 Offset: 0x2A35120 VA: 0x2A35120
	private void OnChatBubbleOff() { }

	// RVA: 0x2A351D0 Offset: 0x2A351D0 VA: 0x2A351D0
	private void OnNotifyFriendApplyOn() { }

	// RVA: 0x2A35280 Offset: 0x2A35280 VA: 0x2A35280
	private void OnNotifyFriendApplyOff() { }

	// RVA: 0x2A35330 Offset: 0x2A35330 VA: 0x2A35330
	private int GetStrangerSelectBtn() { }

	// RVA: 0x2A353E8 Offset: 0x2A353E8 VA: 0x2A353E8
	private int GetBookingSelectBtn() { }

	// RVA: 0x2A354A0 Offset: 0x2A354A0 VA: 0x2A354A0
	private int GetAcceptInviteSelectBtn() { }

	// RVA: 0x2A35558 Offset: 0x2A35558 VA: 0x2A35558
	private int GetFriendRecommendSelectBtn() { }

	// RVA: 0x2A35610 Offset: 0x2A35610 VA: 0x2A35610
	private int GetNotifyFriendApplySelectBtn() { }

	// RVA: 0x2A356C8 Offset: 0x2A356C8 VA: 0x2A356C8
	private int GetChatBubbleSelectBtn() { }

	// RVA: 0x2A35780 Offset: 0x2A35780 VA: 0x2A35780
	private CommonSettingItemDataToggleBtns CreateBarrageForFriendShipData() { }

	// RVA: 0x2A35B50 Offset: 0x2A35B50 VA: 0x2A35B50
	private CommonSettingItemDataToggleBtns CreateDiamondMembershipData() { }

	// RVA: 0x2A35EAC Offset: 0x2A35EAC VA: 0x2A35EAC
	private CommonSettingItemDataToggleBtns CreateInviteNotifyData() { }

	// RVA: 0x2A362D8 Offset: 0x2A362D8 VA: 0x2A362D8
	private CommonSettingItemDataToggleBtns CreateSendRemindNotifyData() { }

	// RVA: 0x2A31218 Offset: 0x2A31218 VA: 0x2A31218
	private CommonSettingContentData CreateBlock3Data() { }

	// RVA: 0x2A3667C Offset: 0x2A3667C VA: 0x2A3667C
	private bool InviteNotifyIsEnable() { }

	// RVA: 0x2A367B0 Offset: 0x2A367B0 VA: 0x2A367B0
	private void OnDiamondMembershipOn() { }

	// RVA: 0x2A36868 Offset: 0x2A36868 VA: 0x2A36868
	private void OnDiamondMembershipOff() { }

	// RVA: 0x2A36920 Offset: 0x2A36920 VA: 0x2A36920
	private void OnSendRemindNotifyOn() { }

	// RVA: 0x2A369D0 Offset: 0x2A369D0 VA: 0x2A369D0
	private void OnSendRemindNotifyOff() { }

	// RVA: 0x2A36A80 Offset: 0x2A36A80 VA: 0x2A36A80
	private void OnSendRemindNotifyTipClick() { }

	// RVA: 0x2A36CAC Offset: 0x2A36CAC VA: 0x2A36CAC
	private void OnInviteNotifyOn() { }

	// RVA: 0x2A371A4 Offset: 0x2A371A4 VA: 0x2A371A4
	private void OnInviteNotifyOff() { }

	// RVA: 0x2A37008 Offset: 0x2A37008 VA: 0x2A37008
	private void RefreshInviteNotify() { }

	// RVA: 0x2A37500 Offset: 0x2A37500 VA: 0x2A37500
	private int GetDiamondMembershipSelectBtn() { }

	// RVA: 0x2A375BC Offset: 0x2A375BC VA: 0x2A375BC
	private int GetInviteNotifyBtn() { }

	// RVA: 0x2A37674 Offset: 0x2A37674 VA: 0x2A37674
	private int GetSendRemindNotifyBtn() { }

	// RVA: 0x2A30810 Offset: 0x2A30810 VA: 0x2A30810
	private void RefreshBtnsState(object[] param) { }

	// RVA: 0x2A313C8 Offset: 0x2A313C8 VA: 0x2A313C8
	private CommonSettingContentData CreateBlockBarrageData() { }

	// RVA: 0x2A3776C Offset: 0x2A3776C VA: 0x2A3776C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A3784C Offset: 0x2A3784C VA: 0x2A3784C
	private void <CreateBarrageForFriendShipData>b__47_1() { }

	[CompilerGenerated]
	// RVA: 0x2A378E4 Offset: 0x2A378E4 VA: 0x2A378E4
	private void <CreateBarrageForFriendShipData>b__47_2() { }

	// RVA: 0x2A3797C Offset: 0x2A3797C VA: 0x2A3797C
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x2A37984 Offset: 0x2A37984 VA: 0x2A37984
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A3798C Offset: 0x2A3798C VA: 0x2A3798C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2A37994 Offset: 0x2A37994 VA: 0x2A37994
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BlockType // TypeDefIndex: 19102
{

	// Fields
	public int value__; // 0x0
	public const UINotificationSettingController.BlockType LobbyMsg = 0;
	public const UINotificationSettingController.BlockType Notification = 1;
	public const UINotificationSettingController.BlockType Barrage = 2;
	public const UINotificationSettingController.BlockType CupMatch = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum NotificationSettingKey // TypeDefIndex: 19103
{

	// Fields
	public int value__; // 0x0
	public const UINotificationSettingController.NotificationSettingKey Stranger = 0;
	public const UINotificationSettingController.NotificationSettingKey Booking = 1;
	public const UINotificationSettingController.NotificationSettingKey AcceptInvite = 2;
	public const UINotificationSettingController.NotificationSettingKey FriendRecommend = 3;
	public const UINotificationSettingController.NotificationSettingKey NotificationFriendApply = 4;
	public const UINotificationSettingController.NotificationSettingKey ChatBubble = 5;
	public const UINotificationSettingController.NotificationSettingKey FreeGacha = 6;
	public const UINotificationSettingController.NotificationSettingKey DiamondMembership = 7;
	public const UINotificationSettingController.NotificationSettingKey CupInvite = 8;
	public const UINotificationSettingController.NotificationSettingKey CupJoinTeam = 9;
	public const UINotificationSettingController.NotificationSettingKey GameResultFriendRecommend = 10;
	public const UINotificationSettingController.NotificationSettingKey GameResultInviteRecommend = 11;
	public const UINotificationSettingController.NotificationSettingKey InviteNotify = 12;
	public const UINotificationSettingController.NotificationSettingKey BarrageForRelationShip = 13;
	public const UINotificationSettingController.NotificationSettingKey BarrageForGuildWar = 14;
	public const UINotificationSettingController.NotificationSettingKey SendRemindNotify = 15;
	public const UINotificationSettingController.NotificationSettingKey LobbyVibration = 16;
	public const UINotificationSettingController.NotificationSettingKey TeamUpRecommend = 17;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19104
{

	// Fields
	public static readonly UINotificationSettingController.<>c <>9; // 0x0
	public static Action <>9__23_1; // 0x8
	public static Action <>9__23_2; // 0x10
	public static Func<int> <>9__23_0; // 0x18
	public static Action <>9__24_1; // 0x20
	public static Action <>9__24_2; // 0x28
	public static Func<int> <>9__24_0; // 0x30
	public static Action <>9__25_1; // 0x38
	public static Action <>9__25_2; // 0x40
	public static Func<int> <>9__25_0; // 0x48
	public static Action <>9__26_1; // 0x50
	public static Action <>9__26_2; // 0x58
	public static Func<int> <>9__26_0; // 0x60
	public static Action <>9__27_1; // 0x68
	public static Action <>9__27_2; // 0x70
	public static Func<int> <>9__27_0; // 0x78
	public static Action <>9__28_1; // 0x80
	public static Action <>9__28_2; // 0x88
	public static Func<int> <>9__28_0; // 0x90
	public static Func<int> <>9__47_0; // 0x98

	// Methods

	// RVA: 0x2A3799C Offset: 0x2A3799C VA: 0x2A3799C
	private static void .cctor() { }

	// RVA: 0x2A37A00 Offset: 0x2A37A00 VA: 0x2A37A00
	public void .ctor() { }

	// RVA: 0x2A37A08 Offset: 0x2A37A08 VA: 0x2A37A08
	internal void <CreateTeamUpRecommendData>b__23_1() { }

	// RVA: 0x2A37A80 Offset: 0x2A37A80 VA: 0x2A37A80
	internal void <CreateTeamUpRecommendData>b__23_2() { }

	// RVA: 0x2A37AF8 Offset: 0x2A37AF8 VA: 0x2A37AF8
	internal int <CreateTeamUpRecommendData>b__23_0() { }

	// RVA: 0x2A37B78 Offset: 0x2A37B78 VA: 0x2A37B78
	internal void <CreateLobbyVibrationData>b__24_1() { }

	// RVA: 0x2A37BF0 Offset: 0x2A37BF0 VA: 0x2A37BF0
	internal void <CreateLobbyVibrationData>b__24_2() { }

	// RVA: 0x2A37C68 Offset: 0x2A37C68 VA: 0x2A37C68
	internal int <CreateLobbyVibrationData>b__24_0() { }

	// RVA: 0x2A37CE8 Offset: 0x2A37CE8 VA: 0x2A37CE8
	internal void <CreateGameResultInviteRecommendData>b__25_1() { }

	// RVA: 0x2A37D60 Offset: 0x2A37D60 VA: 0x2A37D60
	internal void <CreateGameResultInviteRecommendData>b__25_2() { }

	// RVA: 0x2A37DD8 Offset: 0x2A37DD8 VA: 0x2A37DD8
	internal int <CreateGameResultInviteRecommendData>b__25_0() { }

	// RVA: 0x2A37E58 Offset: 0x2A37E58 VA: 0x2A37E58
	internal void <CreateGameResultFriendRecommendData>b__26_1() { }

	// RVA: 0x2A37ED0 Offset: 0x2A37ED0 VA: 0x2A37ED0
	internal void <CreateGameResultFriendRecommendData>b__26_2() { }

	// RVA: 0x2A37F48 Offset: 0x2A37F48 VA: 0x2A37F48
	internal int <CreateGameResultFriendRecommendData>b__26_0() { }

	// RVA: 0x2A37FC8 Offset: 0x2A37FC8 VA: 0x2A37FC8
	internal void <CreateRequestJoinCupTeamData>b__27_1() { }

	// RVA: 0x2A38040 Offset: 0x2A38040 VA: 0x2A38040
	internal void <CreateRequestJoinCupTeamData>b__27_2() { }

	// RVA: 0x2A380B8 Offset: 0x2A380B8 VA: 0x2A380B8
	internal int <CreateRequestJoinCupTeamData>b__27_0() { }

	// RVA: 0x2A38138 Offset: 0x2A38138 VA: 0x2A38138
	internal void <CreateCupInviteData>b__28_1() { }

	// RVA: 0x2A381B0 Offset: 0x2A381B0 VA: 0x2A381B0
	internal void <CreateCupInviteData>b__28_2() { }

	// RVA: 0x2A38228 Offset: 0x2A38228 VA: 0x2A38228
	internal int <CreateCupInviteData>b__28_0() { }

	// RVA: 0x2A382A8 Offset: 0x2A382A8 VA: 0x2A382A8
	internal int <CreateBarrageForFriendShipData>b__47_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshScroll>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19105
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINotificationSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A31A3C Offset: 0x2A31A3C VA: 0x2A31A3C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A38328 Offset: 0x2A38328 VA: 0x2A38328 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A3832C Offset: 0x2A3832C VA: 0x2A3832C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A383E4 Offset: 0x2A383E4 VA: 0x2A383E4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A383EC Offset: 0x2A383EC VA: 0x2A383EC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A3842C Offset: 0x2A3842C VA: 0x2A3842C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
