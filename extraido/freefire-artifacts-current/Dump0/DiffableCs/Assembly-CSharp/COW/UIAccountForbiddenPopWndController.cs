// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAccountForbiddenPopWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19710
{

	// Fields
	protected UIAccountForbiddenPopWndView m_View; // 0xF0
	private string m_InfoUrl; // 0xF8
	private UICountDownController m_CountDownCtrl; // 0x100
	private UIModelLogin m_ModelLogin; // 0x108
	private UIModelOTP m_ModelOTP; // 0x110
	private ulong m_AccountId; // 0x118
	private uint m_Level; // 0x120
	protected string m_Region; // 0x128
	private EAccount.BanReason m_ReasonID; // 0x130
	private uint m_ExpireDuration; // 0x134
	private bool m_IsGuestAccountDeleteEnabled; // 0x138
	private string m_TopNoticeText; // 0x140
	private bool m_HasLoggedAppealViaRecheck; // 0x148

	// Methods

	// RVA: 0x2CFE73C Offset: 0x2CFE73C VA: 0x2CFE73C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CFE7E8 Offset: 0x2CFE7E8 VA: 0x2CFE7E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CFF178 Offset: 0x2CFF178 VA: 0x2CFF178
	private void RefreshCountDownLabel(uint timeStamp) { }

	// RVA: 0x2CFF408 Offset: 0x2CFF408 VA: 0x2CFF408
	public void SetMessageKey(BlacklistInfoRes blackList) { }

	// RVA: 0x2CFF8AC Offset: 0x2CFF8AC VA: 0x2CFF8AC
	private void OnConfirmBtnClick() { }

	// RVA: 0x2CFF910 Offset: 0x2CFF910 VA: 0x2CFF910
	private void OnHelpBtnClick() { }

	// RVA: 0x2CFFA6C Offset: 0x2CFFA6C VA: 0x2CFFA6C
	private void OnDeleteAccountBtnClick() { }

	// RVA: 0x2CFFDC0 Offset: 0x2CFFDC0 VA: 0x2CFFDC0
	private void OnReCheckBtnClick() { }

	// RVA: 0x2D001F0 Offset: 0x2D001F0 VA: 0x2D001F0
	private void RefreshProfileInfo(ulong accountId, string nickname, uint head_pic = 0, uint banner_id = 0, uint level = 0) { }

	// RVA: 0x2CFECB8 Offset: 0x2CFECB8 VA: 0x2CFECB8
	private void RefreshViews() { }

	[IDTag(1)]
	// RVA: 0x2D0051C Offset: 0x2D0051C VA: 0x2D0051C
	private void UpdateBanner(uint bannerId) { }

	[IDTag(0)]
	// RVA: 0x2D00A28 Offset: 0x2D00A28 VA: 0x2D00A28
	private void UpdateBanner(BannerData bannerData) { }

	// RVA: 0x2D00680 Offset: 0x2D00680 VA: 0x2D00680
	private void UpdateHeadPic(uint headpic) { }

	// RVA: 0x2CFFEB0 Offset: 0x2CFFEB0 VA: 0x2CFFEB0
	private void SaveRecheckAppealTime(ulong accountId) { }

	// RVA: 0x2D00FD0 Offset: 0x2D00FD0 VA: 0x2D00FD0
	private ulong GetRecheckExpireTime(ulong accountId) { }

	// RVA: 0x2D00C80 Offset: 0x2D00C80 VA: 0x2D00C80
	private ulong GetRandomRecheckTimeout() { }

	// RVA: 0x2D007FC Offset: 0x2D007FC VA: 0x2D007FC
	private UIAccountForbiddenPopWndController.AppealStatus CheckAppealStatus(ulong accountId) { }

	// RVA: 0x2D008E0 Offset: 0x2D008E0 VA: 0x2D008E0
	private bool IsGuestAccountDeleteEnabledInCurrentRegion() { }

	// RVA: 0x2D01120 Offset: 0x2D01120 VA: 0x2D01120
	private bool IsRegionInEnabledList(string region, string enabledRegions) { }

	// RVA: 0x2CFFACC Offset: 0x2CFFACC VA: 0x2CFFACC
	private void ShowDeleteGuestAccountConfirmation() { }

	// RVA: 0x2D01260 Offset: 0x2D01260 VA: 0x2D01260
	private void OnConfirmDeleteGuestAccount() { }

	// RVA: 0x2CFF0B8 Offset: 0x2CFF0B8 VA: 0x2CFF0B8
	private void RequestOtpBindInfo() { }

	// RVA: 0x2D014C0 Offset: 0x2D014C0 VA: 0x2D014C0
	private void HandleOTPBindInfoReceived() { }

	// RVA: 0x2D017E0 Offset: 0x2D017E0 VA: 0x2D017E0 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D01BA0 Offset: 0x2D01BA0 VA: 0x2D01BA0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D01C5C Offset: 0x2D01C5C VA: 0x2D01C5C
	public void .ctor() { }

	// RVA: 0x2D01CD0 Offset: 0x2D01CD0 VA: 0x2D01CD0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum AppealStatus // TypeDefIndex: 19709
{

	// Fields
	public int value__; // 0x0
	public const UIAccountForbiddenPopWndController.AppealStatus None = 0;
	public const UIAccountForbiddenPopWndController.AppealStatus CanAppeal = 1;
	public const UIAccountForbiddenPopWndController.AppealStatus Appealing = 2;
	public const UIAccountForbiddenPopWndController.AppealStatus Appealed = 3;
}
