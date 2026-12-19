// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIClanBriefBoxController : UIBaseController // TypeDefIndex: 13558
{

	// Fields
	private UIClanBriefBoxView m_View; // 0xB0
	private UIClanBriefBoxFriendItemController m_LeaderItem; // 0xB8
	private UIModelClan m_ModelClan; // 0xC0
	private ClanInfo m_Data; // 0xC8
	private UILeaderBoardTitleIconController m_TitleIconCtrl; // 0xD0
	private UIClanBriefBoxParentController.EClanBriefBoxType m_Type; // 0xD8
	private UIClanBriefBoxParentController.EClanBriefBoxParentType m_ParentType; // 0xDC
	private ulong m_AccountId; // 0xE0
	private List<UIClanBriefBoxFriendItemController> m_FriendItemCtrl; // 0xE8
	private readonly Vector3 m_TitleIconScale; // 0xF0
	private List<UIClanTagItemController> m_TagsCtrl; // 0x100
	private int m_GloryCount; // 0x108
	private bool m_IsInGame; // 0x10C

	// Properties
	public UIClanBriefBoxParentController.EClanBriefBoxType Type { get; }

	// Methods

	// RVA: 0x606466C Offset: 0x606466C VA: 0x606466C
	public UIClanBriefBoxParentController.EClanBriefBoxType get_Type() { }

	// RVA: 0x60646C4 Offset: 0x60646C4 VA: 0x60646C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x6064768 Offset: 0x6064768 VA: 0x6064768 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6064D54 Offset: 0x6064D54 VA: 0x6064D54 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x6064DB0 Offset: 0x6064DB0 VA: 0x6064DB0
	public void SetViewData(ClanInfo info, UIClanBriefBoxParentController.EClanBriefBoxType type, ulong accountId = 0, UIClanBriefBoxParentController.EClanBriefBoxParentType parentType = 0) { }

	// RVA: 0x6064A00 Offset: 0x6064A00 VA: 0x6064A00
	private void InitEvent() { }

	// RVA: 0x6064E84 Offset: 0x6064E84 VA: 0x6064E84
	private void RefreshView() { }

	// RVA: 0x6064F2C Offset: 0x6064F2C VA: 0x6064F2C
	private void RefreshProfileInfo() { }

	// RVA: 0x6067078 Offset: 0x6067078 VA: 0x6067078
	private void UpdateClanIcon() { }

	// RVA: 0x6066E04 Offset: 0x6066E04 VA: 0x6066E04
	private void RefreshClanTitle() { }

	// RVA: 0x60672E4 Offset: 0x60672E4 VA: 0x60672E4
	public Vector3 GetContainerPos() { }

	// RVA: 0x6067358 Offset: 0x6067358 VA: 0x6067358
	public float GetBGBorderHeight() { }

	// RVA: 0x60673DC Offset: 0x60673DC VA: 0x60673DC
	public Vector3 GetBriefBoxPopupPos() { }

	// RVA: 0x60652B8 Offset: 0x60652B8 VA: 0x60652B8
	private void RefreshLeaderInfo() { }

	// RVA: 0x6065480 Offset: 0x6065480 VA: 0x6065480
	private void RefreshGlory() { }

	// RVA: 0x60674EC Offset: 0x60674EC VA: 0x60674EC
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x6065628 Offset: 0x6065628 VA: 0x6065628
	private void RefreshFriendsInfo() { }

	// RVA: 0x6066010 Offset: 0x6066010 VA: 0x6066010
	private void RefreshSloganInfo() { }

	// RVA: 0x6066090 Offset: 0x6066090 VA: 0x6066090
	private void RefreshTagsInfo() { }

	// RVA: 0x6066B48 Offset: 0x6066B48 VA: 0x6066B48
	private void RefreshApplyLimit() { }

	// RVA: 0x6067910 Offset: 0x6067910 VA: 0x6067910
	private void UpdateRank(int rank) { }

	// RVA: 0x6067A90 Offset: 0x6067A90 VA: 0x6067A90
	private void UpdateCSRank(int rank) { }

	// RVA: 0x60666F4 Offset: 0x60666F4 VA: 0x60666F4
	private void RefreshJoinButtonState() { }

	// RVA: 0x6067C0C Offset: 0x6067C0C VA: 0x6067C0C
	public void OnJoinButtonClick() { }

	// RVA: 0x60683BC Offset: 0x60683BC VA: 0x60683BC
	private void RequestJoinClan() { }

	// RVA: 0x60684E4 Offset: 0x60684E4 VA: 0x60684E4
	public void OnGotoClanButtonClick() { }

	// RVA: 0x6068660 Offset: 0x6068660 VA: 0x6068660
	private void OnNoJoinBtnButtonClick() { }

	// RVA: 0x60687C4 Offset: 0x60687C4 VA: 0x60687C4
	private void OnClickClanWarHistoryBtn() { }

	// RVA: 0x6068A50 Offset: 0x6068A50 VA: 0x6068A50
	private void OnClickReportBtn() { }

	// RVA: 0x6068BB4 Offset: 0x6068BB4 VA: 0x6068BB4
	public void .ctor() { }

	// RVA: 0x6068CD4 Offset: 0x6068CD4 VA: 0x6068CD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x6068CDC Offset: 0x6068CDC VA: 0x6068CDC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 13557
{

	// Fields
	public UISecondConfirmContoller confirmWnd; // 0x10
	public UIClanBriefBoxController <>4__this; // 0x18

	// Methods

	// RVA: 0x60683B4 Offset: 0x60683B4 VA: 0x60683B4
	public void .ctor() { }

	// RVA: 0x6068CE4 Offset: 0x6068CE4 VA: 0x6068CE4
	internal void <OnJoinButtonClick>b__0() { }
}
