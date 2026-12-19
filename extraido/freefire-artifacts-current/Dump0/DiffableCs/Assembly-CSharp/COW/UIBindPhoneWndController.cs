// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBindPhoneWndController : UIPopupWindowController // TypeDefIndex: 19864
{

	// Fields
	private UIBindPhoneWndView m_View; // 0xF0
	private UIPopMenuSmallControler m_AreaPopMenuCtrl; // 0xF8
	private List<PopMenuData> m_AreaNumberPopMenuDatas; // 0x100
	private EBindPhoneOpt m_Opt; // 0x108
	private Action m_OnConfirm; // 0x110
	private PhoneNumControlDesc m_SelectedPhoneNumDesc; // 0x118
	private string m_PendingPhoneNumber; // 0x120
	private ulong m_NextVerifyCodeSendTime; // 0x128
	private const uint VERIFY_CODE_LENGTH = 6;
	private const ulong VERIFY_CODE_SEND_CD = 60;
	private UIModelAntiAddiction m_ModelAntiAddiction; // 0x130
	private bool m_HasSend; // 0x138

	// Methods

	// RVA: 0x2DDA9F4 Offset: 0x2DDA9F4 VA: 0x2DDA9F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DDAAA0 Offset: 0x2DDAAA0 VA: 0x2DDAAA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DDADF0 Offset: 0x2DDADF0 VA: 0x2DDADF0 Slot: 56
	public override string Rule() { }

	// RVA: 0x2DDAF64 Offset: 0x2DDAF64 VA: 0x2DDAF64
	private string GetAreaNumber(PhoneNumControlDesc desc) { }

	// RVA: 0x2DDB018 Offset: 0x2DDB018 VA: 0x2DDB018
	private string GetCountryCode(PhoneNumControlDesc desc) { }

	// RVA: 0x2DDB0CC Offset: 0x2DDB0CC VA: 0x2DDB0CC
	private uint GetNumberMinLength(PhoneNumControlDesc desc) { }

	// RVA: 0x2DDB148 Offset: 0x2DDB148 VA: 0x2DDB148
	private uint GetNumberMaxLength(PhoneNumControlDesc desc) { }

	// RVA: 0x2DDB1C4 Offset: 0x2DDB1C4 VA: 0x2DDB1C4
	public void SetData(EBindPhoneOpt opt, Action onConfirm, string descKey) { }

	// RVA: 0x2DDBAA8 Offset: 0x2DDBAA8 VA: 0x2DDBAA8
	private void GenerateAreaNumberMenu() { }

	// RVA: 0x2DDC02C Offset: 0x2DDC02C VA: 0x2DDC02C
	private void OnAreaNumberSelect(object obj) { }

	// RVA: 0x2DDC380 Offset: 0x2DDC380 VA: 0x2DDC380
	private void OnBtnSendVerifyCodeClick() { }

	// RVA: 0x2DDCA48 Offset: 0x2DDCA48 VA: 0x2DDCA48
	private void OnSendOTPResponse(MSDKResult res) { }

	// RVA: 0x2DDCC44 Offset: 0x2DDCC44 VA: 0x2DDCC44
	private void OnBtnCheckConfirmClick() { }

	// RVA: 0x2DDCD74 Offset: 0x2DDCD74 VA: 0x2DDCD74
	private void CheckVerifyCodeCorrect() { }

	// RVA: 0x2DDD354 Offset: 0x2DDD354 VA: 0x2DDD354
	private void LogBindPhone(string result) { }

	// RVA: 0x2DDD0A8 Offset: 0x2DDD0A8 VA: 0x2DDD0A8
	private void OnPhoneNumberCheckResponse(MSDKResult res) { }

	// RVA: 0x2DDD4CC Offset: 0x2DDD4CC VA: 0x2DDD4CC
	private bool CheckVerifyCodeValid() { }

	// RVA: 0x2DDD54C Offset: 0x2DDD54C VA: 0x2DDD54C
	private bool CheckPhoneNumberValid() { }

	// RVA: 0x2DDB76C Offset: 0x2DDB76C VA: 0x2DDB76C
	private void RefreshSendCodeTimesRemind() { }

	// RVA: 0x2DDD66C Offset: 0x2DDD66C VA: 0x2DDD66C
	private void Update() { }

	// RVA: 0x2DDDA44 Offset: 0x2DDDA44 VA: 0x2DDDA44
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2DDDB04 Offset: 0x2DDDB04 VA: 0x2DDDB04
	private void <CheckVerifyCodeCorrect>b__25_0(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x2DDDB08 Offset: 0x2DDDB08 VA: 0x2DDDB08
	private void <CheckVerifyCodeCorrect>b__25_1(MSDKResult res) { }

	// RVA: 0x2DDDB0C Offset: 0x2DDDB0C VA: 0x2DDDB0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2DDDB14 Offset: 0x2DDDB14 VA: 0x2DDDB14
	public string <>iFixBaseProxy_Rule() { }
}
