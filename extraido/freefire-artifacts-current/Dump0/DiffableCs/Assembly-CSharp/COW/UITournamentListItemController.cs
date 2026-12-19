// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITournamentListItemController : UIEasyListItemController // TypeDefIndex: 23612
{

	// Fields
	private UITournamentListItemView m_View; // 0xC8
	private RoomBasicInfo m_Data; // 0xD0
	private UIModelCustomRoom m_Model; // 0xD8
	private List<CommonPopMenuData> m_List; // 0xE0
	private CommonPopMenuData m_JoinData; // 0xE8
	private CommonPopMenuData m_SpectateData; // 0xF0
	private uint m_DelayCallID; // 0xF8
	private RoomCreateRuleDataManager m_DataManager; // 0x100
	private ECustomRoomJoinScene m_CustomRoomJoinScene; // 0x108
	private EUGCScene m_CustomRoomMapScene; // 0x10C
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x110

	// Methods

	// RVA: 0x4053BF4 Offset: 0x4053BF4 VA: 0x4053BF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x4053CA8 Offset: 0x4053CA8 VA: 0x4053CA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4054018 Offset: 0x4054018 VA: 0x4054018 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4054104 Offset: 0x4054104 VA: 0x4054104
	private void OnPreviewJoinObserverClick(ulong roomId) { }

	// RVA: 0x4054248 Offset: 0x4054248 VA: 0x4054248
	private void JoinProcess(bool solo = true, ECustomRoomJoinType joinType = 1) { }

	// RVA: 0x4054BC4 Offset: 0x4054BC4 VA: 0x4054BC4
	private void SpectateProcess(bool solo = true) { }

	// RVA: 0x405418C Offset: 0x405418C VA: 0x405418C
	private void OnJoinOBClick() { }

	// RVA: 0x4055514 Offset: 0x4055514 VA: 0x4055514
	private void OnRoomItemClick() { }

	// RVA: 0x4055BB0 Offset: 0x4055BB0 VA: 0x4055BB0
	private void GeneratePopMenuData() { }

	// RVA: 0x4054DE8 Offset: 0x4054DE8 VA: 0x4054DE8
	private void JoinOB() { }

	// RVA: 0x4055FDC Offset: 0x4055FDC VA: 0x4055FDC
	public void JoinRoom(ECustomRoomJoinType joinType = 1) { }

	// RVA: 0x4055704 Offset: 0x4055704 VA: 0x4055704
	private void GenerateBatchPopMenuData() { }

	// RVA: 0x4056508 Offset: 0x4056508 VA: 0x4056508 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x4057840 Offset: 0x4057840 VA: 0x4057840
	private void OnPreviewClick() { }

	// RVA: 0x40572B4 Offset: 0x40572B4 VA: 0x40572B4
	private void RefreshCDNMap(uint mode, uint templateID = 0) { }

	// RVA: 0x405746C Offset: 0x405746C VA: 0x405746C
	private void UpdateGroupModeStatus(RoomBasicInfo data) { }

	// RVA: 0x4057634 Offset: 0x4057634 VA: 0x4057634
	private void UpdateRoomStatus(ERoom.State status) { }

	// RVA: 0x40537CC Offset: 0x40537CC VA: 0x40537CC
	public void SetWidgetWidth(int width) { }

	// RVA: 0x4053848 Offset: 0x4053848 VA: 0x4053848
	public void SetCustomRoomJoinScene(ECustomRoomJoinScene joinScene) { }

	// RVA: 0x40532CC Offset: 0x40532CC VA: 0x40532CC
	public void PlayTweenAnim() { }

	// RVA: 0x4056F3C Offset: 0x4056F3C VA: 0x4056F3C
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x4057A30 Offset: 0x4057A30 VA: 0x4057A30
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4057ABC Offset: 0x4057ABC VA: 0x4057ABC
	private void <GeneratePopMenuData>b__19_0(object obj) { }

	[CompilerGenerated]
	// RVA: 0x4057AC4 Offset: 0x4057AC4 VA: 0x4057AC4
	private void <GeneratePopMenuData>b__19_1(object obj) { }

	[CompilerGenerated]
	// RVA: 0x4057AC8 Offset: 0x4057AC8 VA: 0x4057AC8
	private void <JoinOB>b__20_0() { }

	[CompilerGenerated]
	// RVA: 0x4057AD0 Offset: 0x4057AD0 VA: 0x4057AD0
	private void <JoinOB>b__20_1() { }

	[CompilerGenerated]
	// RVA: 0x4057AD8 Offset: 0x4057AD8 VA: 0x4057AD8
	private void <GenerateBatchPopMenuData>b__22_0(object obj) { }

	[CompilerGenerated]
	// RVA: 0x4057B04 Offset: 0x4057B04 VA: 0x4057B04
	private void <GenerateBatchPopMenuData>b__22_2(object obj) { }

	[CompilerGenerated]
	// RVA: 0x4057C6C Offset: 0x4057C6C VA: 0x4057C6C
	private void <GenerateBatchPopMenuData>b__22_1(object obj) { }

	[CompilerGenerated]
	// RVA: 0x4057F80 Offset: 0x4057F80 VA: 0x4057F80
	private void <GenerateBatchPopMenuData>b__22_3() { }

	[CompilerGenerated]
	// RVA: 0x4057FAC Offset: 0x4057FAC VA: 0x4057FAC
	private void <RefreshCDNMap>b__25_0() { }

	[CompilerGenerated]
	// RVA: 0x40580A0 Offset: 0x40580A0 VA: 0x40580A0
	private void <PlayTweenAnim>b__30_0() { }

	// RVA: 0x40580F0 Offset: 0x40580F0 VA: 0x40580F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40580F8 Offset: 0x40580F8 VA: 0x40580F8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 23610
{

	// Fields
	public UITournamentListItemController <>4__this; // 0x10
	public bool solo; // 0x18
	public ECustomRoomJoinType joinType; // 0x1C

	// Methods

	// RVA: 0x4054BBC Offset: 0x4054BBC VA: 0x4054BBC
	public void .ctor() { }

	// RVA: 0x4058100 Offset: 0x4058100 VA: 0x4058100
	internal void <JoinProcess>b__0(string code, string group, string groupAbbr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 23611
{

	// Fields
	public UIPopupMessageBoxController quitDialog; // 0x10

	// Methods

	// RVA: 0x4057F78 Offset: 0x4057F78 VA: 0x4057F78
	public void .ctor() { }

	// RVA: 0x4058348 Offset: 0x4058348 VA: 0x4058348
	internal void <GenerateBatchPopMenuData>b__4() { }
}
