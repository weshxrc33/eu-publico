// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UITransferLeaderMenuController : UIPopupWindowController, IEasyList // TypeDefIndex: 23634
{

	// Fields
	private UITransferLeaderMenuView m_View; // 0xF0
	private UIModelGroup m_ModelGroup; // 0xF8
	private const int ITEMHEIGHT = 58;
	private uint[] m_SquadGroupMemberOrderArray; // 0x100
	private uint[] m_PenTaGroupMemberOrderArray; // 0x108
	private const float TRANSFERNODEOFFSET = 5;
	private UISprite m_TransferBtnSprite; // 0x110
	private Vector3 m_TransferBtnPos; // 0x118
	private Action<ulong> BtnClickAction; // 0x128

	// Methods

	// RVA: 0x40682E4 Offset: 0x40682E4 VA: 0x40682E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x4068390 Offset: 0x4068390 VA: 0x4068390 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4068800 Offset: 0x4068800 VA: 0x4068800
	public void readyToTransfer() { }

	// RVA: 0x4068864 Offset: 0x4068864 VA: 0x4068864 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	[IDTag(2)]
	// RVA: 0x40688C4 Offset: 0x40688C4 VA: 0x40688C4
	public void RefreshViewData(GroupInviteNtfContext ctx) { }

	[IDTag(3)]
	// RVA: 0x4068B14 Offset: 0x4068B14 VA: 0x4068B14
	public void RefreshViewData(GroupJoinNtfContext ctx) { }

	[IDTag(1)]
	// RVA: 0x4068B7C Offset: 0x4068B7C VA: 0x4068B7C
	public void RefreshViewData(GroupLeaveNtfContext ctx) { }

	[IDTag(0)]
	// RVA: 0x406892C Offset: 0x406892C VA: 0x406892C
	public void RefreshViewData() { }

	// RVA: 0x4069118 Offset: 0x4069118 VA: 0x4069118
	public void SetTitle(string title) { }

	// RVA: 0x4069194 Offset: 0x4069194 VA: 0x4069194
	public void SetBtnClickAction(Action<ulong> action) { }

	// RVA: 0x4068E4C Offset: 0x4068E4C VA: 0x4068E4C
	public void AdjustOrder(GroupInfo groupInfo, List<GroupMemberInfo> groupMemberList) { }

	// RVA: 0x4069078 Offset: 0x4069078 VA: 0x4069078
	public void AdjustHeight(int memberCnt) { }

	// RVA: 0x4069204 Offset: 0x4069204 VA: 0x4069204
	public void SetPosition(Vector3 pos) { }

	// RVA: 0x4068BE4 Offset: 0x4068BE4 VA: 0x4068BE4
	public void RefreshPosition() { }

	// RVA: 0x406929C Offset: 0x406929C VA: 0x406929C
	private void OnMaskClick() { }

	// RVA: 0x4069300 Offset: 0x4069300 VA: 0x4069300 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x4069450 Offset: 0x4069450 VA: 0x4069450 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x40694C0 Offset: 0x40694C0 VA: 0x40694C0
	public void .ctor() { }

	// RVA: 0x406959C Offset: 0x406959C VA: 0x406959C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40695A4 Offset: 0x40695A4 VA: 0x40695A4
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
