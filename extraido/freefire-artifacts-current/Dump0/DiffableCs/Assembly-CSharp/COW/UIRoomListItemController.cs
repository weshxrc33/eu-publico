// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomListItemController : UIEasyListItemController // TypeDefIndex: 23321
{

	// Fields
	private UIRoomListItemView m_View; // 0xC8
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
	private UIRoomListSettingPreviewMinController m_RoomListSettingPreviewMinCtrl; // 0x118
	private UIRoomRuleTagPreviewItemController m_PresetTagItem; // 0x120
	private bool m_IsSocialRoomMode; // 0x128

	// Methods

	// RVA: 0x3F169A0 Offset: 0x3F169A0 VA: 0x3F169A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F16A4C Offset: 0x3F16A4C VA: 0x3F16A4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F16EBC Offset: 0x3F16EBC VA: 0x3F16EBC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F16FA8 Offset: 0x3F16FA8 VA: 0x3F16FA8
	private void OnPreviewJoinPlayClick(ulong roomId) { }

	// RVA: 0x3F1711C Offset: 0x3F1711C VA: 0x3F1711C
	private void OnPreviewJoinObserverClick(ulong roomId) { }

	// RVA: 0x3F17260 Offset: 0x3F17260 VA: 0x3F17260
	private void JoinProcess(bool solo = true, ECustomRoomJoinType joinType = 1) { }

	// RVA: 0x3F17BDC Offset: 0x3F17BDC VA: 0x3F17BDC
	private void SpectateProcess(bool solo = true) { }

	// RVA: 0x3F17098 Offset: 0x3F17098 VA: 0x3F17098
	private void OnJoinGameClick() { }

	// RVA: 0x3F171A4 Offset: 0x3F171A4 VA: 0x3F171A4
	private void OnJoinOBClick() { }

	// RVA: 0x3F186D4 Offset: 0x3F186D4 VA: 0x3F186D4
	private void OnRoomItemClick() { }

	// RVA: 0x3F18D3C Offset: 0x3F18D3C VA: 0x3F18D3C
	private void GeneratePopMenuData() { }

	// RVA: 0x3F17FA8 Offset: 0x3F17FA8 VA: 0x3F17FA8
	private void JoinOB() { }

	// RVA: 0x3F11864 Offset: 0x3F11864 VA: 0x3F11864
	public void JoinRoom(ECustomRoomJoinType joinType = 1) { }

	// RVA: 0x3F18890 Offset: 0x3F18890 VA: 0x3F18890
	private void GenerateBatchPopMenuData() { }

	// RVA: 0x3F19168 Offset: 0x3F19168 VA: 0x3F19168 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3F1AD5C Offset: 0x3F1AD5C VA: 0x3F1AD5C
	private void OnPreviewClick() { }

	// RVA: 0x3F1A5CC Offset: 0x3F1A5CC VA: 0x3F1A5CC
	private void RefreshCDNMap(uint mode, uint templateID = 0) { }

	// RVA: 0x3F1A784 Offset: 0x3F1A784 VA: 0x3F1A784
	private void UpdateGroupModeStatus(RoomBasicInfo data) { }

	// RVA: 0x3F1AA10 Offset: 0x3F1AA10 VA: 0x3F1AA10
	private void UpdateRoomStatus(ERoom.State status) { }

	// RVA: 0x3F1A1E0 Offset: 0x3F1A1E0 VA: 0x3F1A1E0
	private bool IsSocialRoomMode(uint gameMode) { }

	// RVA: 0x3F1ACAC Offset: 0x3F1ACAC VA: 0x3F1ACAC
	private void HighlightRoomItem(RoomBasicInfo info) { }

	// RVA: 0x3F161CC Offset: 0x3F161CC VA: 0x3F161CC
	public void SetWidgetWidth(int width) { }

	// RVA: 0x3F16248 Offset: 0x3F16248 VA: 0x3F16248
	public void SetCustomRoomJoinScene(ECustomRoomJoinScene joinScene) { }

	// RVA: 0x3F15A00 Offset: 0x3F15A00 VA: 0x3F15A00
	public void PlayTweenAnim() { }

	// RVA: 0x3F1A254 Offset: 0x3F1A254 VA: 0x3F1A254
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x3F1AF94 Offset: 0x3F1AF94 VA: 0x3F1AF94
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F1B020 Offset: 0x3F1B020 VA: 0x3F1B020
	private void <GeneratePopMenuData>b__24_0(object obj) { }

	[CompilerGenerated]
	// RVA: 0x3F1B028 Offset: 0x3F1B028 VA: 0x3F1B028
	private void <GeneratePopMenuData>b__24_1(object obj) { }

	[CompilerGenerated]
	// RVA: 0x3F1B02C Offset: 0x3F1B02C VA: 0x3F1B02C
	private void <JoinOB>b__25_0() { }

	[CompilerGenerated]
	// RVA: 0x3F1B034 Offset: 0x3F1B034 VA: 0x3F1B034
	private void <JoinOB>b__25_1() { }

	[CompilerGenerated]
	// RVA: 0x3F1B03C Offset: 0x3F1B03C VA: 0x3F1B03C
	private void <GenerateBatchPopMenuData>b__27_0(object obj) { }

	[CompilerGenerated]
	// RVA: 0x3F1B068 Offset: 0x3F1B068 VA: 0x3F1B068
	private void <GenerateBatchPopMenuData>b__27_2(object obj) { }

	[CompilerGenerated]
	// RVA: 0x3F1B26C Offset: 0x3F1B26C VA: 0x3F1B26C
	private void <GenerateBatchPopMenuData>b__27_1(object obj) { }

	[CompilerGenerated]
	// RVA: 0x3F1B580 Offset: 0x3F1B580 VA: 0x3F1B580
	private void <GenerateBatchPopMenuData>b__27_3() { }

	[CompilerGenerated]
	// RVA: 0x3F1B5AC Offset: 0x3F1B5AC VA: 0x3F1B5AC
	private void <RefreshCDNMap>b__30_0() { }

	[CompilerGenerated]
	// RVA: 0x3F1B6A0 Offset: 0x3F1B6A0 VA: 0x3F1B6A0
	private void <PlayTweenAnim>b__37_0() { }

	// RVA: 0x3F1B6F0 Offset: 0x3F1B6F0 VA: 0x3F1B6F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F1B6F8 Offset: 0x3F1B6F8 VA: 0x3F1B6F8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 23318
{

	// Fields
	public UIRoomListItemController <>4__this; // 0x10
	public bool solo; // 0x18
	public ECustomRoomJoinType joinType; // 0x1C

	// Methods

	// RVA: 0x3F17BD4 Offset: 0x3F17BD4 VA: 0x3F17BD4
	public void .ctor() { }

	// RVA: 0x3F1B700 Offset: 0x3F1B700 VA: 0x3F1B700
	internal void <JoinProcess>b__0(string code, string group, string groupAbbr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 23319
{

	// Fields
	public UIRoomListItemController <>4__this; // 0x10
	public bool solo; // 0x18

	// Methods

	// RVA: 0x3F17FA0 Offset: 0x3F17FA0 VA: 0x3F17FA0
	public void .ctor() { }

	// RVA: 0x3F1B948 Offset: 0x3F1B948 VA: 0x3F1B948
	internal void <SpectateProcess>b__0(string code, string group, string groupAbbr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 23320
{

	// Fields
	public UIPopupMessageBoxController quitDialog; // 0x10

	// Methods

	// RVA: 0x3F1B578 Offset: 0x3F1B578 VA: 0x3F1B578
	public void .ctor() { }

	// RVA: 0x3F1B98C Offset: 0x3F1B98C VA: 0x3F1B98C
	internal void <GenerateBatchPopMenuData>b__4() { }
}
