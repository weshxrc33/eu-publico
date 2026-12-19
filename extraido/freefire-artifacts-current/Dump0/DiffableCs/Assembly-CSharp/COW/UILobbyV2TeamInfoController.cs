// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyV2TeamInfoController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 17586
{

	// Fields
	private UILobbyV2TeamInfoView m_View; // 0xF0
	private List<UILobbyV2TeamInfoIconController> m_IconList; // 0xF8
	private List<UILobbyV2TeamInfoItemController> m_MemberList; // 0x100
	private UIModelGroup m_ModelGroup; // 0x108
	private List<uint> m_IconTypeList; // 0x110
	private BitArrayBoolean m_GroupCodeEnable; // 0x118
	private const uint GroupCodeNormalLogic = 1;
	private const uint GroupCodeRoomHangupLogic = 2;

	// Methods

	// RVA: 0x236462C Offset: 0x236462C VA: 0x236462C
	public static ResourceID GetResourceID() { }

	// RVA: 0x23646D8 Offset: 0x23646D8 VA: 0x23646D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2364DC0 Offset: 0x2364DC0 VA: 0x2364DC0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x23650A8 Offset: 0x23650A8 VA: 0x23650A8
	public void RefreshView() { }

	// RVA: 0x2366450 Offset: 0x2366450 VA: 0x2366450
	private void OnClickMaskClick() { }

	// RVA: 0x23664C4 Offset: 0x23664C4 VA: 0x23664C4
	private void OnCodeCopyBtnClick() { }

	// RVA: 0x2366798 Offset: 0x2366798 VA: 0x2366798
	private void OnGroupCodeBtnClick() { }

	// RVA: 0x2366934 Offset: 0x2366934 VA: 0x2366934
	private void OnGroupCodeHelperBtnClick() { }

	// RVA: 0x2366A6C Offset: 0x2366A6C VA: 0x2366A6C
	private void OnGroupTeammateClick() { }

	// RVA: 0x2366BD8 Offset: 0x2366BD8 VA: 0x2366BD8
	private void OnTeamRankLimitTipsClick() { }

	// RVA: 0x2366D58 Offset: 0x2366D58 VA: 0x2366D58
	private void OnRecruitBtnClick() { }

	[IDTag(1)]
	// RVA: 0x2367278 Offset: 0x2367278 VA: 0x2367278
	private void SetGroupCodeData(string groupCode) { }

	[IDTag(0)]
	// RVA: 0x2364E94 Offset: 0x2364E94 VA: 0x2364E94
	private void SetGroupCodeData() { }

	// RVA: 0x23672E0 Offset: 0x23672E0 VA: 0x23672E0
	private void OnTransferLeaderBtnClick() { }

	// RVA: 0x236764C Offset: 0x236764C VA: 0x236764C
	private void OnTransferLeaderPopMenuClick(ulong id) { }

	// RVA: 0x2367834 Offset: 0x2367834 VA: 0x2367834
	private void OnGroupKickOutBtnClick() { }

	// RVA: 0x2367998 Offset: 0x2367998 VA: 0x2367998
	private void OnGroupKickOutPopMenuClick(ulong id) { }

	// RVA: 0x2367444 Offset: 0x2367444 VA: 0x2367444
	private void OpenPopMenu(Vector3 position, string title, Action<ulong> callback) { }

	// RVA: 0x2367DB0 Offset: 0x2367DB0 VA: 0x2367DB0
	private void OnQuitBtnClick() { }

	// RVA: 0x236819C Offset: 0x236819C VA: 0x236819C
	private void OnQRCodeBtnClick() { }

	// RVA: 0x2368390 Offset: 0x2368390 VA: 0x2368390
	public void OnRoomHangupChange(bool isHangUp) { }

	// RVA: 0x2368434 Offset: 0x2368434 VA: 0x2368434 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2365F0C Offset: 0x2365F0C VA: 0x2365F0C
	private void AssembleIconGrid(List<uint> iconList) { }

	// RVA: 0x2368494 Offset: 0x2368494 VA: 0x2368494 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x23685E0 Offset: 0x23685E0 VA: 0x23685E0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x236866C Offset: 0x236866C VA: 0x236866C Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x23686CC Offset: 0x23686CC VA: 0x23686CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x23687F4 Offset: 0x23687F4 VA: 0x23687F4
	private void <OnQuitBtnClick>b__26_0() { }

	// RVA: 0x2368818 Offset: 0x2368818 VA: 0x2368818
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2368820 Offset: 0x2368820 VA: 0x2368820
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2368828 Offset: 0x2368828 VA: 0x2368828
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x2368830 Offset: 0x2368830 VA: 0x2368830
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17584
{

	// Fields
	public static readonly UILobbyV2TeamInfoController.<>c <>9; // 0x0
	public static Predicate<uint> <>9__30_0; // 0x8

	// Methods

	// RVA: 0x2368838 Offset: 0x2368838 VA: 0x2368838
	private static void .cctor() { }

	// RVA: 0x236889C Offset: 0x236889C VA: 0x236889C
	public void .ctor() { }

	// RVA: 0x23688A4 Offset: 0x23688A4 VA: 0x23688A4
	internal bool <AssembleIconGrid>b__30_0(uint x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 17585
{

	// Fields
	public UILobbyV2TeamInfoController <>4__this; // 0x10
	public ulong memberAccountId; // 0x18
	public GroupMemberInfo dest; // 0x20

	// Methods

	// RVA: 0x23688B0 Offset: 0x23688B0 VA: 0x23688B0
	public void .ctor() { }

	// RVA: 0x23688B8 Offset: 0x23688B8 VA: 0x23688B8
	internal bool <OnGroupKickOutPopMenuClick>b__0(GroupMemberInfo temp) { }

	// RVA: 0x23688DC Offset: 0x23688DC VA: 0x23688DC
	internal void <OnGroupKickOutPopMenuClick>b__1() { }
}
