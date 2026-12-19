// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBindAccountController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 17641
{

	// Fields
	private UIBindAccountView m_View; // 0xF0
	private UIModelLogin m_ModelLogin; // 0xF8
	private Dictionary<int, bool> m_DicPlatformShowBig; // 0x100
	private Dictionary<int, bool> m_PlatformSupportSignin; // 0x108
	private Action m_CloseAction; // 0x110
	private Action m_SecondaryBindSuccessAction; // 0x118
	private bool m_CloseEnabled; // 0x120
	private bool m_SecondaryBindMode; // 0x121

	// Properties
	public Action ClosAction { set; }

	// Methods

	// RVA: 0x23A0EB8 Offset: 0x23A0EB8 VA: 0x23A0EB8
	public void set_ClosAction(Action value) { }

	// RVA: 0x23A0F20 Offset: 0x23A0F20 VA: 0x23A0F20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23A16E4 Offset: 0x23A16E4 VA: 0x23A16E4
	private void InitPlatformBtns() { }

	// RVA: 0x23A22CC Offset: 0x23A22CC VA: 0x23A22CC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x23A23A8 Offset: 0x23A23A8 VA: 0x23A23A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x23A2454 Offset: 0x23A2454 VA: 0x23A2454 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x23A24E0 Offset: 0x23A24E0 VA: 0x23A24E0 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x23A1B74 Offset: 0x23A1B74 VA: 0x23A1B74
	private void SetCDNTexture() { }

	// RVA: 0x23A26C8 Offset: 0x23A26C8 VA: 0x23A26C8
	public void SetShowLabel(bool isGameModeCall, string labelInfo, int guestRank = 0, int normalRank = 0, string titleKey) { }

	// RVA: 0x23A2A10 Offset: 0x23A2A10 VA: 0x23A2A10
	public void SetCloseEnabled(bool enabled) { }

	// RVA: 0x23A2A9C Offset: 0x23A2A9C VA: 0x23A2A9C
	public void SetSecondaryBindMode(Action successAction) { }

	// RVA: 0x23A2B1C Offset: 0x23A2B1C VA: 0x23A2B1C Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x23A1CD8 Offset: 0x23A1CD8 VA: 0x23A1CD8
	public void ShowAwardItem() { }

	// RVA: 0x23A2B9C Offset: 0x23A2B9C VA: 0x23A2B9C
	private void Bind(PlatformType platform) { }

	// RVA: 0x23A2CB4 Offset: 0x23A2CB4 VA: 0x23A2CB4
	private void BindGarena(PlatformType platform) { }

	// RVA: 0x23A2EF0 Offset: 0x23A2EF0 VA: 0x23A2EF0
	private void PlatformLoginDone(PlatformType platformType, string userId, string accessToken) { }

	// RVA: 0x23A30BC Offset: 0x23A30BC VA: 0x23A30BC
	private void OnFacebookBindClick() { }

	// RVA: 0x23A3120 Offset: 0x23A3120 VA: 0x23A3120
	private void OnVKontakteBindClick() { }

	// RVA: 0x23A3184 Offset: 0x23A3184 VA: 0x23A3184
	private void OnHuaweiBindClick() { }

	// RVA: 0x23A323C Offset: 0x23A323C VA: 0x23A323C
	private void OnGoogleBindClick() { }

	// RVA: 0x23A32A0 Offset: 0x23A32A0 VA: 0x23A32A0
	private void OnAppleBindClick() { }

	// RVA: 0x23A3304 Offset: 0x23A3304 VA: 0x23A3304
	private void OnTwitterBindClick() { }

	// RVA: 0x23A3368 Offset: 0x23A3368 VA: 0x23A3368
	private void OnEmailBindClick() { }

	// RVA: 0x23A33CC Offset: 0x23A33CC VA: 0x23A33CC
	private void OnCloseBtnClick() { }

	// RVA: 0x23A1638 Offset: 0x23A1638 VA: 0x23A1638
	private void InitBindPlatformDict() { }

	// RVA: 0x23A3430 Offset: 0x23A3430 VA: 0x23A3430
	private void CheckPlatformBtnState(PlatformType platformType) { }

	// RVA: 0x23A20C0 Offset: 0x23A20C0 VA: 0x23A20C0
	private bool CheckPlatformBindBtnCanShow(bool showBigIcon, PlatformType platformType) { }

	// RVA: 0x23A3610 Offset: 0x23A3610 VA: 0x23A3610
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x23A3620 Offset: 0x23A3620 VA: 0x23A3620
	private void <BindGarena>b__23_0(BindSessionResp rsp) { }

	// RVA: 0x23A3640 Offset: 0x23A3640 VA: 0x23A3640
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23A3648 Offset: 0x23A3648 VA: 0x23A3648
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x23A3650 Offset: 0x23A3650 VA: 0x23A3650
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17640
{

	// Fields
	public static readonly UIBindAccountController.<>c <>9; // 0x0
	public static SDKBind.GetBindSessionFaildCb <>9__23_1; // 0x8

	// Methods

	// RVA: 0x23A3658 Offset: 0x23A3658 VA: 0x23A3658
	private static void .cctor() { }

	// RVA: 0x23A36BC Offset: 0x23A36BC VA: 0x23A36BC
	public void .ctor() { }

	// RVA: 0x23A36C4 Offset: 0x23A36C4 VA: 0x23A36C4
	internal void <BindGarena>b__23_1(BindSessionResp rsp) { }
}
