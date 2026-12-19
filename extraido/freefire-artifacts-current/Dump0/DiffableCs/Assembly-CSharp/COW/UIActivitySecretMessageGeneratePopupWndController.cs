// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivitySecretMessageGeneratePopupWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15415
{

	// Fields
	public const string SECRET_MESSAGE_EXCHANGE_LIMIT_RULE_KEY = "T_35_FH_SECRETMISSION_EXCHANGEMAXNUM";
	private const string SECRET_MESSAGE_GENERATE_RULE_KEY = "T_35_FH_SECRETMISSION_OUTPUTRULE";
	private const string LATEST_SECRET_MESSAGE_PLAYER_PREF_KEY = "SecretMessage{0}_Activity{1}_Account{2}_LatestSecretMessage";
	private const string GUIDE_STEP1_KEY = "SecretMessage_GenerateGuide_Step1_Account{0}";
	private const string GUIDE_STEP2_KEY = "SecretMessage_GenerateGuide_Step2_Account{0}";
	private const string LOG_IDENTIFIER = "SecretMessageGeneratePopup";
	private uint m_ActivityID; // 0xF0
	private uint m_SecretMessageID; // 0xF4
	private uint m_DelayExecuteGuidePeek; // 0xF8
	private string m_SecretMessageContent; // 0x100
	private UIActivitySecretMessageGeneratePopupWndView m_View; // 0x108
	private UIInvitePlatformCommonGridController m_ShareGridController; // 0x110
	private readonly Queue<UICommonGuideData> m_GuideDataQueue; // 0x118

	// Properties
	private bool IsViewDataSet { get; }

	// Methods

	// RVA: 0x1990AA8 Offset: 0x1990AA8 VA: 0x1990AA8
	private bool get_IsViewDataSet() { }

	// RVA: 0x1990B08 Offset: 0x1990B08 VA: 0x1990B08
	public static ResourceID GetResourceID() { }

	// RVA: 0x1990BAC Offset: 0x1990BAC VA: 0x1990BAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1990FBC Offset: 0x1990FBC VA: 0x1990FBC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x19918F8 Offset: 0x19918F8 VA: 0x19918F8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1991A30 Offset: 0x1991A30 VA: 0x1991A30 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x199284C Offset: 0x199284C VA: 0x199284C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1991088 Offset: 0x1991088 VA: 0x1991088
	private void InitShareGridController() { }

	// RVA: 0x19928D0 Offset: 0x19928D0 VA: 0x19928D0
	private void GetActivityDescBySubType() { }

	// RVA: 0x1992464 Offset: 0x1992464 VA: 0x1992464
	private void SetShareGridControllerViewData(string secretMessage) { }

	// RVA: 0x1992924 Offset: 0x1992924 VA: 0x1992924
	private string GetSecondRule() { }

	// RVA: 0x1992B9C Offset: 0x1992B9C VA: 0x1992B9C
	private string GetThirdRule() { }

	// RVA: 0x1990D8C Offset: 0x1990D8C VA: 0x1990D8C
	private void SetupDefaultState() { }

	// RVA: 0x1991CE0 Offset: 0x1991CE0 VA: 0x1991CE0
	private void RefreshHelpTipsLabel() { }

	// RVA: 0x1991FF4 Offset: 0x1991FF4 VA: 0x1991FF4
	private void RefreshPopupWndTitle() { }

	// RVA: 0x19920B4 Offset: 0x19920B4 VA: 0x19920B4
	private void RefreshSecretMessageLabel(string secretMessageContent) { }

	// RVA: 0x19921E8 Offset: 0x19921E8 VA: 0x19921E8
	private void RefreshSecretMessageVFX(string secretMessage) { }

	// RVA: 0x1991294 Offset: 0x1991294 VA: 0x1991294
	private void SetInteractionStatus(bool active) { }

	// RVA: 0x1992EA4 Offset: 0x1992EA4 VA: 0x1992EA4
	private void OnCopyBtnClick() { }

	// RVA: 0x1990EC0 Offset: 0x1990EC0 VA: 0x1990EC0
	private void AddEventDelegate() { }

	// RVA: 0x199195C Offset: 0x199195C VA: 0x199195C
	private void StopGuideQueue() { }

	// RVA: 0x199142C Offset: 0x199142C VA: 0x199142C
	private void PrepareGuideQueueData() { }

	// RVA: 0x19926F4 Offset: 0x19926F4 VA: 0x19926F4
	private void StartDelayExecuteGuidePeek() { }

	// RVA: 0x199343C Offset: 0x199343C VA: 0x199343C
	private void DelayExecuteGuidePeek() { }

	// RVA: 0x1993700 Offset: 0x1993700 VA: 0x1993700
	private void PopAndExecuteNext() { }

	// RVA: 0x19938B0 Offset: 0x19938B0 VA: 0x19938B0
	public void SetViewData(uint activityID) { }

	// RVA: 0x19939C8 Offset: 0x19939C8 VA: 0x19939C8
	public void .ctor() { }

	// RVA: 0x1993A54 Offset: 0x1993A54 VA: 0x1993A54
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1993A5C Offset: 0x1993A5C VA: 0x1993A5C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1993A64 Offset: 0x1993A64 VA: 0x1993A64
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
