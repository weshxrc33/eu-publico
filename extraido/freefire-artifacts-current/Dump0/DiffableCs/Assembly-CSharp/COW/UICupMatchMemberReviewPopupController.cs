// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchMemberReviewPopupController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16356
{

	// Fields
	private UICupMatchMemberReviewPopupView m_View; // 0xF0
	private UIModelCupMatch m_ModelCupMatch; // 0xF8
	protected UICupMatchMemberReviewPopupController.ApplyEasyListFacotry m_ApplyEasyListFactory; // 0x100
	protected UICupMatchMemberReviewPopupController.InviteEasyListFacotry m_InviteEasyListFactory; // 0x108
	private int m_CupMatchKey; // 0x110
	private UICupMatchMemberReviewPopupController.PageType m_PageType; // 0x114

	// Methods

	// RVA: 0x1D58B3C Offset: 0x1D58B3C VA: 0x1D58B3C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D58BE0 Offset: 0x1D58BE0 VA: 0x1D58BE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D59120 Offset: 0x1D59120 VA: 0x1D59120 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D59190 Offset: 0x1D59190 VA: 0x1D59190
	public void SetInviteView(int cupMatchKey) { }

	// RVA: 0x1D593E0 Offset: 0x1D593E0 VA: 0x1D593E0
	public void SetCupMatchType(int cupMatchKey) { }

	// RVA: 0x1D5955C Offset: 0x1D5955C VA: 0x1D5955C
	public void SetApplyAndInviteView() { }

	// RVA: 0x1D596AC Offset: 0x1D596AC VA: 0x1D596AC
	private void ShowApplyPage() { }

	// RVA: 0x1D592F8 Offset: 0x1D592F8 VA: 0x1D592F8
	private void ShowInvitePage() { }

	// RVA: 0x1D59A20 Offset: 0x1D59A20 VA: 0x1D59A20
	private void RejectAllApply() { }

	// RVA: 0x1D59C98 Offset: 0x1D59C98 VA: 0x1D59C98
	private void RejectAllInvite() { }

	// RVA: 0x1D59F10 Offset: 0x1D59F10 VA: 0x1D59F10
	private void UpdateInvitation() { }

	// RVA: 0x1D5A060 Offset: 0x1D5A060 VA: 0x1D5A060
	private void UpdateApplicant() { }

	// RVA: 0x1D594D4 Offset: 0x1D594D4 VA: 0x1D594D4
	private void UpdateInvitationRedTips() { }

	// RVA: 0x1D5944C Offset: 0x1D5944C VA: 0x1D5944C
	private void UpdateApplicationRedTips() { }

	// RVA: 0x1D5A1B0 Offset: 0x1D5A1B0 VA: 0x1D5A1B0
	private void OnRefreshBtnClick() { }

	// RVA: 0x1D59770 Offset: 0x1D59770 VA: 0x1D59770
	private void SetRefreshBtnState() { }

	// RVA: 0x1D5A348 Offset: 0x1D5A348 VA: 0x1D5A348 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D5A52C Offset: 0x1D5A52C VA: 0x1D5A52C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D5A5B4 Offset: 0x1D5A5B4 VA: 0x1D5A5B4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D5A5BC Offset: 0x1D5A5BC VA: 0x1D5A5BC
	private void <SetRefreshBtnState>b__24_0() { }

	// RVA: 0x1D5A638 Offset: 0x1D5A638 VA: 0x1D5A638
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D5A640 Offset: 0x1D5A640 VA: 0x1D5A640
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PageType // TypeDefIndex: 16352
{

	// Fields
	public int value__; // 0x0
	public const UICupMatchMemberReviewPopupController.PageType Apply = 0;
	public const UICupMatchMemberReviewPopupController.PageType Invite = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ApplyEasyListFacotry : IEasyList // TypeDefIndex: 16353
{

	// Fields
	private UICupMatchMemberReviewPopupController teamProfile; // 0x10

	// Methods

	// RVA: 0x1D590B8 Offset: 0x1D590B8 VA: 0x1D590B8
	public void .ctor(UICupMatchMemberReviewPopupController teamProfile) { }

	// RVA: 0x1D5A648 Offset: 0x1D5A648 VA: 0x1D5A648 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1D5A6B0 Offset: 0x1D5A6B0 VA: 0x1D5A6B0 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InviteEasyListFacotry : IEasyList // TypeDefIndex: 16354
{

	// Fields
	private UICupMatchMemberReviewPopupController teamProfile; // 0x10

	// Methods

	// RVA: 0x1D590EC Offset: 0x1D590EC VA: 0x1D590EC
	public void .ctor(UICupMatchMemberReviewPopupController teamProfile) { }

	// RVA: 0x1D5A7B8 Offset: 0x1D5A7B8 VA: 0x1D5A7B8 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1D5A820 Offset: 0x1D5A820 VA: 0x1D5A820 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16355
{

	// Fields
	public static readonly UICupMatchMemberReviewPopupController.<>c <>9; // 0x0
	public static Converter<UIModelCupMatch.AccountInfoBasicWithCupInfo, ulong> <>9__17_0; // 0x8
	public static Converter<UIModelCupMatch.AccountInfoBasicWithCupInfo, ulong> <>9__18_0; // 0x10

	// Methods

	// RVA: 0x1D5A92C Offset: 0x1D5A92C VA: 0x1D5A92C
	private static void .cctor() { }

	// RVA: 0x1D5A990 Offset: 0x1D5A990 VA: 0x1D5A990
	public void .ctor() { }

	// RVA: 0x1D5A998 Offset: 0x1D5A998 VA: 0x1D5A998
	internal ulong <RejectAllApply>b__17_0(UIModelCupMatch.AccountInfoBasicWithCupInfo e) { }

	// RVA: 0x1D5A9BC Offset: 0x1D5A9BC VA: 0x1D5A9BC
	internal ulong <RejectAllInvite>b__18_0(UIModelCupMatch.AccountInfoBasicWithCupInfo e) { }
}
