// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIActivityV2FriendReunionInviterTeamItemController : UIEasyListItemController // TypeDefIndex: 16738
{

	// Fields
	private UIActivityV2FriendReunionInviterTeamItemView m_View; // 0xC8
	private UIBaseProfileInfoController m_BaseProfile; // 0xD0
	private UIModelFriendReunion m_ModelFriendReunion; // 0xD8
	private UIModelFriends m_ModelFriends; // 0xE0
	private UIModelGroup m_ModelGroup; // 0xE8
	private CallBackFriendData m_Data; // 0xF0
	private bool m_IsCoolingDown; // 0xF8
	private float m_InviteTime; // 0xFC
	private bool m_InviteSuccess; // 0x100

	// Methods

	// RVA: 0x1F14BD0 Offset: 0x1F14BD0 VA: 0x1F14BD0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F14C7C Offset: 0x1F14C7C VA: 0x1F14C7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F152CC Offset: 0x1F152CC VA: 0x1F152CC
	private void InitUIView() { }

	// RVA: 0x1F15494 Offset: 0x1F15494 VA: 0x1F15494 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1F154F8 Offset: 0x1F154F8 VA: 0x1F154F8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1F1555C Offset: 0x1F1555C VA: 0x1F1555C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F155C0 Offset: 0x1F155C0 VA: 0x1F155C0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1F1472C Offset: 0x1F1472C VA: 0x1F1472C
	public void ChangeBGToBigType() { }

	// RVA: 0x1F158B8 Offset: 0x1F158B8 VA: 0x1F158B8
	private void RefreshRightView() { }

	// RVA: 0x1F16010 Offset: 0x1F16010 VA: 0x1F16010
	private bool IsInviteConShow() { }

	// RVA: 0x1F16194 Offset: 0x1F16194 VA: 0x1F16194
	private void OnGroupChangeNtf() { }

	// RVA: 0x1F16208 Offset: 0x1F16208 VA: 0x1F16208
	private void OnJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x1F16284 Offset: 0x1F16284 VA: 0x1F16284
	private void OnBtnInviteClick() { }

	// RVA: 0x1F17FEC Offset: 0x1F17FEC VA: 0x1F17FEC
	private void OnBtnMessageClick() { }

	// RVA: 0x1F166E8 Offset: 0x1F166E8 VA: 0x1F166E8
	private void ClickJoinInGroup() { }

	// RVA: 0x1F17580 Offset: 0x1F17580 VA: 0x1F17580
	private void ClickInviteFriend() { }

	// RVA: 0x1F17BC0 Offset: 0x1F17BC0 VA: 0x1F17BC0
	private bool CheckCanInviteOrJoin() { }

	// RVA: 0x1F18294 Offset: 0x1F18294 VA: 0x1F18294
	private void InitCreateGroupToInviteData() { }

	// RVA: 0x1F18508 Offset: 0x1F18508 VA: 0x1F18508
	private void InviteFriend() { }

	// RVA: 0x1F18C00 Offset: 0x1F18C00 VA: 0x1F18C00
	private void Update() { }

	// RVA: 0x1F18D00 Offset: 0x1F18D00 VA: 0x1F18D00
	public void .ctor() { }

	// RVA: 0x1F18D08 Offset: 0x1F18D08 VA: 0x1F18D08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F18D10 Offset: 0x1F18D10 VA: 0x1F18D10
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1F18D18 Offset: 0x1F18D18 VA: 0x1F18D18
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1F18D20 Offset: 0x1F18D20 VA: 0x1F18D20
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFriendStatusType // TypeDefIndex: 16735
{

	// Fields
	public int value__; // 0x0
	public const UIActivityV2FriendReunionInviterTeamItemController.EFriendStatusType None = 0;
	public const UIActivityV2FriendReunionInviterTeamItemController.EFriendStatusType CanInvite = 1;
	public const UIActivityV2FriendReunionInviterTeamItemController.EFriendStatusType CanJoinGroup = 2;
	public const UIActivityV2FriendReunionInviterTeamItemController.EFriendStatusType CanInviteAndJoin = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16736
{

	// Fields
	public static readonly UIActivityV2FriendReunionInviterTeamItemController.<>c <>9; // 0x0
	public static Action <>9__24_1; // 0x8
	public static Action <>9__24_3; // 0x10

	// Methods

	// RVA: 0x1F18D28 Offset: 0x1F18D28 VA: 0x1F18D28
	private static void .cctor() { }

	// RVA: 0x1F18D8C Offset: 0x1F18D8C VA: 0x1F18D8C
	public void .ctor() { }

	// RVA: 0x1F18D94 Offset: 0x1F18D94 VA: 0x1F18D94
	internal void <ClickJoinInGroup>b__24_1() { }

	// RVA: 0x1F18D98 Offset: 0x1F18D98 VA: 0x1F18D98
	internal void <ClickJoinInGroup>b__24_3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 16737
{

	// Fields
	public UIModelCustomRoom modelRoom; // 0x10
	public UIActivityV2FriendReunionInviterTeamItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x1F1828C Offset: 0x1F1828C VA: 0x1F1828C
	public void .ctor() { }

	// RVA: 0x1F18D9C Offset: 0x1F18D9C VA: 0x1F18D9C
	internal void <ClickJoinInGroup>b__0() { }

	// RVA: 0x1F18ED8 Offset: 0x1F18ED8 VA: 0x1F18ED8
	internal void <ClickJoinInGroup>b__2() { }
}
