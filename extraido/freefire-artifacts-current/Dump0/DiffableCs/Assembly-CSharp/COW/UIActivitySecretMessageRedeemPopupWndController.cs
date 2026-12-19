// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivitySecretMessageRedeemPopupWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15416
{

	// Fields
	private const string DEFAULT_INPUT_TEXT_KEY = "T_35_FH_SECRETMISSION_INPUTNOLIMIT";
	private const string DISABLE_INPUT_TEXT_KEY = "T_35_FH_SECRETMISSION_INPUTLIMIT";
	private const string SECRET_MESSAGE_REDEEM_RULE_KEY = "T_35_FH_SECRETMISSION_INPUTRULE";
	private const string ILLEGAL_INPUT_VALUE_TIPS_KEY = "T_35_FH_SECRETMISSION_UNKOWNINPUT";
	private const string PREFIX_CODE_NOT_FOUND_TIPS_KEY = "BR_SECRET_MISSION_FRONT_KEY_ERR";
	private const string EXCHANGE_SUCCESS_KEY = "T_35_FH_SECRETMISSION_INPUTSUCCESS";
	private const string GUIDE_STEP1_KEY = "SecretMessage_RedeemGuide_Step1_Account{0}";
	private uint m_ActivityID; // 0xF0
	private uint m_SecretMessageID; // 0xF4
	private uint m_DelayExecuteGuidePeek; // 0xF8
	private UIActivitySecretMessageRedeemPopupWndView m_View; // 0x100
	private readonly Queue<UICommonGuideData> m_GuideDataQueue; // 0x108

	// Methods

	// RVA: 0x1993A6C Offset: 0x1993A6C VA: 0x1993A6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1993B10 Offset: 0x1993B10 VA: 0x1993B10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19940E4 Offset: 0x19940E4 VA: 0x19940E4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x199421C Offset: 0x199421C VA: 0x199421C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1994D1C Offset: 0x1994D1C VA: 0x1994D1C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19949BC Offset: 0x19949BC VA: 0x19949BC
	private void OnSecretMessageExchanged(bool success) { }

	// RVA: 0x1994DD0 Offset: 0x1994DD0 VA: 0x1994DD0
	private string GetSecondRule() { }

	// RVA: 0x1993EF8 Offset: 0x1993EF8 VA: 0x1993EF8
	private void SetupDefaultState() { }

	// RVA: 0x19943C4 Offset: 0x19943C4 VA: 0x19943C4
	private void RefreshHelpTipsLabel() { }

	// RVA: 0x1994640 Offset: 0x1994640 VA: 0x1994640
	private void RefreshPopupWndTitle() { }

	// RVA: 0x1994700 Offset: 0x1994700 VA: 0x1994700
	private void RefreshConfirmBtn() { }

	// RVA: 0x1994AC0 Offset: 0x1994AC0 VA: 0x1994AC0
	private void RefreshSecretMessageInput(bool clearInputValue) { }

	// RVA: 0x1994FC8 Offset: 0x1994FC8 VA: 0x1994FC8
	private void ClearSecretMessageInput() { }

	// RVA: 0x1995064 Offset: 0x1995064 VA: 0x1995064
	private void OnConfirmBtnClick() { }

	// RVA: 0x1995334 Offset: 0x1995334 VA: 0x1995334
	private void OnPasteBtnClick() { }

	// RVA: 0x1995414 Offset: 0x1995414 VA: 0x1995414
	private void OnSecretMessageInputChanged() { }

	// RVA: 0x1993D54 Offset: 0x1993D54 VA: 0x1993D54
	private void AddEventDelegate() { }

	// RVA: 0x1994148 Offset: 0x1994148 VA: 0x1994148
	private void StopGuideQueue() { }

	// RVA: 0x199546C Offset: 0x199546C VA: 0x199546C
	private void PrepareGuideQueueData() { }

	// RVA: 0x1994864 Offset: 0x1994864 VA: 0x1994864
	private void StartDelayExecuteGuidePeek() { }

	// RVA: 0x1995790 Offset: 0x1995790 VA: 0x1995790
	private void DelayExecuteGuidePeek() { }

	// RVA: 0x1995A54 Offset: 0x1995A54 VA: 0x1995A54
	private void PopAndExecuteNext() { }

	// RVA: 0x1995C04 Offset: 0x1995C04 VA: 0x1995C04
	public void SetViewData(uint activityID) { }

	// RVA: 0x1995D30 Offset: 0x1995D30 VA: 0x1995D30
	public void .ctor() { }

	// RVA: 0x1995DBC Offset: 0x1995DBC VA: 0x1995DBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1995DC4 Offset: 0x1995DC4 VA: 0x1995DC4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
