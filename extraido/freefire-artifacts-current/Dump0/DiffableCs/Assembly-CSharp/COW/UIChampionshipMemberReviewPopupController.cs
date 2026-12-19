// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipMemberReviewPopupController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16153
{

	// Fields
	private UIChampionshipMemberReviewPopupView m_View; // 0xF0
	private UIModelChampionship m_ModelChampionship; // 0xF8
	protected UIChampionshipMemberReviewPopupController.ApplyEasyListFacotry m_ApplyEasyListFactory; // 0x100
	protected UIChampionshipMemberReviewPopupController.InviteEasyListFacotry m_InviteEasyListFactory; // 0x108
	private uint m_ChampionshipType; // 0x110
	private const string TabApply = "TabApply";
	private const string TabInvite = "TabInvite";

	// Methods

	// RVA: 0x1C62DAC Offset: 0x1C62DAC VA: 0x1C62DAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C62E50 Offset: 0x1C62E50 VA: 0x1C62E50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C63378 Offset: 0x1C63378 VA: 0x1C63378 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C633E8 Offset: 0x1C633E8 VA: 0x1C633E8
	public void SetInviteView(uint championshipType) { }

	// RVA: 0x1C63690 Offset: 0x1C63690 VA: 0x1C63690
	public void SetChampionshipType(uint championshipType) { }

	// RVA: 0x1C636F0 Offset: 0x1C636F0 VA: 0x1C636F0
	public void SetApplyAndInviteView() { }

	// RVA: 0x1C63840 Offset: 0x1C63840 VA: 0x1C63840
	private void ShowApplyPage() { }

	// RVA: 0x1C63550 Offset: 0x1C63550 VA: 0x1C63550
	private void ShowInvitePage() { }

	// RVA: 0x1C63980 Offset: 0x1C63980 VA: 0x1C63980
	private void RejectAllApply() { }

	// RVA: 0x1C63B24 Offset: 0x1C63B24 VA: 0x1C63B24
	private void RejectAllInvite() { }

	// RVA: 0x1C63CC8 Offset: 0x1C63CC8 VA: 0x1C63CC8
	private void UpdateInvitation() { }

	// RVA: 0x1C63E24 Offset: 0x1C63E24 VA: 0x1C63E24
	private void UpdateApplicant() { }

	// RVA: 0x1C63F80 Offset: 0x1C63F80 VA: 0x1C63F80 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C64060 Offset: 0x1C64060 VA: 0x1C64060 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C640E4 Offset: 0x1C640E4 VA: 0x1C640E4
	public void .ctor() { }

	// RVA: 0x1C640EC Offset: 0x1C640EC VA: 0x1C640EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C640F4 Offset: 0x1C640F4 VA: 0x1C640F4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ApplyEasyListFacotry : IEasyList // TypeDefIndex: 16150
{

	// Fields
	private UIChampionshipMemberReviewPopupController teamProfile; // 0x10

	// Methods

	// RVA: 0x1C63310 Offset: 0x1C63310 VA: 0x1C63310
	public void .ctor(UIChampionshipMemberReviewPopupController teamProfile) { }

	// RVA: 0x1C640FC Offset: 0x1C640FC VA: 0x1C640FC Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1C64164 Offset: 0x1C64164 VA: 0x1C64164 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InviteEasyListFacotry : IEasyList // TypeDefIndex: 16151
{

	// Fields
	private UIChampionshipMemberReviewPopupController teamProfile; // 0x10

	// Methods

	// RVA: 0x1C63344 Offset: 0x1C63344 VA: 0x1C63344
	public void .ctor(UIChampionshipMemberReviewPopupController teamProfile) { }

	// RVA: 0x1C642F4 Offset: 0x1C642F4 VA: 0x1C642F4 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1C6435C Offset: 0x1C6435C VA: 0x1C6435C Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16152
{

	// Fields
	public static readonly UIChampionshipMemberReviewPopupController.<>c <>9; // 0x0
	public static Converter<AccountInfoBasic, ulong> <>9__17_0; // 0x8
	public static Converter<AccountInfoBasic, ulong> <>9__18_0; // 0x10

	// Methods

	// RVA: 0x1C64464 Offset: 0x1C64464 VA: 0x1C64464
	private static void .cctor() { }

	// RVA: 0x1C644C8 Offset: 0x1C644C8 VA: 0x1C644C8
	public void .ctor() { }

	// RVA: 0x1C644D0 Offset: 0x1C644D0 VA: 0x1C644D0
	internal ulong <RejectAllApply>b__17_0(AccountInfoBasic e) { }

	// RVA: 0x1C644E8 Offset: 0x1C644E8 VA: 0x1C644E8
	internal ulong <RejectAllInvite>b__18_0(AccountInfoBasic e) { }
}
