// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIProfileCreditController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 23105
{

	// Fields
	private UIProfileCreditView m_View; // 0xB0
	private UIModelCredit m_Model; // 0xB8
	private UIModelActivity m_ActivityModel; // 0xC0
	private const int MAX_REWARD_ITEMS_COUNT = 3;
	private UIProfileCreditRewardItemController[] m_AwardItemCtrlArray; // 0xC8
	private List<ActivityGroupDesc> CreditScoreGroupDescs; // 0xD0
	private List<ClientActivityDesc> CreditScoreActivityDesc; // 0xD8
	private const string RobotEyes_High_Big = "FF_UI_CreditScore_Robot_Eye_1_Big";
	private const string RobotEyes_Normal_Big = "FF_UI_CreditScore_Robot_Eye_2_Big";
	private const string RobotEyes_Low_Big = "FF_UI_CreditScore_Robot_Eye_3_Big";
	private const string RobotEyes_High_Small = "FF_UI_CreditScore_Robot_Eye_1_Small";
	private const string RobotEyes_Normal_Small = "FF_UI_CreditScore_Robot_Eye_2_Small";
	private const string RobotEyes_Low_Small = "FF_UI_CreditScore_Robot_Eye_3_Small";
	private const string StatusIcon1 = "FF_UI_CreditScore_Icon01";
	private const string StatusIcon2 = "FF_UI_CreditScore_Icon02";
	private const string StatusIconA = "FF_UI_CreditScore_Icon_Excellent";
	private UIProfileCreditBehaviorItemController m_CreditBehaviorItemTemplateCtrl; // 0xE0
	private int BehaviorScrollViewWidth; // 0xE8
	private UITable2.Margin BehaviorMargin; // 0xF0
	private const string m_CreditLevelChangeKey = "CreditLevelChangeKey";
	private CreditScoreInfoBasic m_CreditScoreInfo; // 0xF8

	// Methods

	// RVA: 0x3E02890 Offset: 0x3E02890 VA: 0x3E02890
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E0293C Offset: 0x3E0293C VA: 0x3E0293C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E02D1C Offset: 0x3E02D1C VA: 0x3E02D1C
	private void InitAwardItem() { }

	// RVA: 0x3E03090 Offset: 0x3E03090 VA: 0x3E03090
	private void InitBtnOpenFF_Fairplay() { }

	// RVA: 0x3E032EC Offset: 0x3E032EC VA: 0x3E032EC
	private void InitCreditBehaviorTemplate() { }

	// RVA: 0x3E03400 Offset: 0x3E03400 VA: 0x3E03400
	private Vector3 GetTopBarHelpPos() { }

	// RVA: 0x3E03540 Offset: 0x3E03540 VA: 0x3E03540
	public void SetUIData(CreditScoreInfoBasic info) { }

	// RVA: 0x3E0548C Offset: 0x3E0548C VA: 0x3E0548C
	private void OnFairplayContainerChange() { }

	// RVA: 0x3E05618 Offset: 0x3E05618 VA: 0x3E05618
	private void SetHistoryUIData(CSGetCreditScoreChangeInfoRes scoreChangeInfo) { }

	// RVA: 0x3E042D4 Offset: 0x3E042D4 VA: 0x3E042D4
	private void SetBehaviorUIData() { }

	// RVA: 0x3E058D4 Offset: 0x3E058D4 VA: 0x3E058D4
	private void OnClickOpenFF_Fairplay() { }

	// RVA: 0x3E05994 Offset: 0x3E05994 VA: 0x3E05994
	private void OnCreditBehaviorStatusBtnClick() { }

	// RVA: 0x3E0603C Offset: 0x3E0603C VA: 0x3E0603C Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E06578 Offset: 0x3E06578 VA: 0x3E06578 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E06604 Offset: 0x3E06604 VA: 0x3E06604 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3E066E4 Offset: 0x3E066E4 VA: 0x3E066E4 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3E06754 Offset: 0x3E06754 VA: 0x3E06754
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3E06818 Offset: 0x3E06818 VA: 0x3E06818
	private UITable2.IUITable2Item <InitCreditBehaviorTemplate>b__26_0() { }

	// RVA: 0x3E068CC Offset: 0x3E068CC VA: 0x3E068CC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ECreditBehaviorType // TypeDefIndex: 23103
{

	// Fields
	public int value__; // 0x0
	public const UIProfileCreditController.ECreditBehaviorType Normal = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23104
{

	// Fields
	public static readonly UIProfileCreditController.<>c <>9; // 0x0
	public static Comparison<ClientActivityDesc> <>9__28_0; // 0x8
	public static Comparison<CreditScoreChangeInfo> <>9__30_0; // 0x10

	// Methods

	// RVA: 0x3E068D4 Offset: 0x3E068D4 VA: 0x3E068D4
	private static void .cctor() { }

	// RVA: 0x3E06938 Offset: 0x3E06938 VA: 0x3E06938
	public void .ctor() { }

	// RVA: 0x3E06940 Offset: 0x3E06940 VA: 0x3E06940
	internal int <SetUIData>b__28_0(ClientActivityDesc a, ClientActivityDesc b) { }

	// RVA: 0x3E0696C Offset: 0x3E0696C VA: 0x3E0696C
	internal int <SetHistoryUIData>b__30_0(CreditScoreChangeInfo a, CreditScoreChangeInfo b) { }
}
