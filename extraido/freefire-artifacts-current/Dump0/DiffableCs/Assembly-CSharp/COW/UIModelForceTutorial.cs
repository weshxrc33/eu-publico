// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelForceTutorial : UIBaseModel // TypeDefIndex: 25873
{

	// Fields
	public const uint PropID_UpdateNewbieChoiceType = 1;
	public const uint PropID_UpdateSelectMapMode = 2;
	private EAccount.NewbieChoice m_TestNewBieChoiceType; // 0x1C
	private uint m_TestCurPhase; // 0x20
	private UIModelForceTutorial.ERequestFlag m_RequestFlag; // 0x24
	private readonly Dictionary<uint, NewbieTutorialScoreDesc> m_DicEvaluateIDToScoreDesc; // 0x28
	private List<NewbieTagSeparateDesc> m_DicNewbieTagSeparateDescList; // 0x30
	private float m_StepTotalScore; // 0x38
	private readonly Dictionary<uint, EventLogger.EventTypeForceTutorialEvaluateInfo> m_EventLogForceEvaluateInfos; // 0x40
	private bool m_HasUpdateNewBieType; // 0x48

	// Properties
	public EAccount.NewbieChoice TestNewBieChoiceType { get; }
	public uint TestCurPhase { get; }
	public UIModelForceTutorial.ERequestFlag RequestFlag { get; }
	public float StepTotalScore { get; }
	public bool HasUpdateNewBieType { get; }

	// Methods

	// RVA: 0x482CC30 Offset: 0x482CC30 VA: 0x482CC30
	public EAccount.NewbieChoice get_TestNewBieChoiceType() { }

	// RVA: 0x482CC90 Offset: 0x482CC90 VA: 0x482CC90
	public uint get_TestCurPhase() { }

	// RVA: 0x482CCF0 Offset: 0x482CCF0 VA: 0x482CCF0
	public UIModelForceTutorial.ERequestFlag get_RequestFlag() { }

	// RVA: 0x482CD50 Offset: 0x482CD50 VA: 0x482CD50
	public float get_StepTotalScore() { }

	// RVA: 0x482CDB0 Offset: 0x482CDB0 VA: 0x482CDB0
	public bool get_HasUpdateNewBieType() { }

	// RVA: 0x482CE10 Offset: 0x482CE10 VA: 0x482CE10 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x482CE70 Offset: 0x482CE70 VA: 0x482CE70 Slot: 4
	public override void Init() { }

	// RVA: 0x482CED4 Offset: 0x482CED4 VA: 0x482CED4 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x482CF38 Offset: 0x482CF38 VA: 0x482CF38 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x482D070 Offset: 0x482D070 VA: 0x482D070
	public void SetTestNewBieChoiceType(EAccount.NewbieChoice type) { }

	// RVA: 0x482D0D4 Offset: 0x482D0D4 VA: 0x482D0D4
	public void SetTestCurPhaseType(uint id) { }

	// RVA: 0x482D13C Offset: 0x482D13C VA: 0x482D13C
	private void ProcssDicScoreDesc(CSGetNewbieTutorialDescRes data) { }

	// RVA: 0x482D380 Offset: 0x482D380 VA: 0x482D380
	private void ProcssDicSeparateDesc(CSGetNewbieTutorialDescRes data) { }

	// RVA: 0x482D440 Offset: 0x482D440 VA: 0x482D440
	private float CalFactorScore(UIModelForceTutorial.EScoreEventType eventType, float curParam, UIModelForceTutorial.EScoreStep step) { }

	// RVA: 0x482D960 Offset: 0x482D960 VA: 0x482D960
	private EAccount.NewbieChoice GetCaledNewBieChoiceByTotalScore(float totalScore, bool useFinaleScore = false) { }

	// RVA: 0x482D864 Offset: 0x482D864 VA: 0x482D864
	private void ProcessEventLogEvaluate(uint id, float value, float score) { }

	// RVA: 0x482DB24 Offset: 0x482DB24 VA: 0x482DB24
	private string GetCdnUrlByLanguage(string originUrl) { }

	// RVA: 0x482DC7C Offset: 0x482DC7C VA: 0x482DC7C
	public EAccount.NewbieChoice CalFirstStepType(float headShotRate, float killTotalTime, int weaponReloadTimes, int openSightTimes) { }

	// RVA: 0x482E020 Offset: 0x482E020 VA: 0x482E020
	public EAccount.NewbieChoice CalTemporaryNewBieType(float headShotRate, float killTotalTime, int weaponReloadTimes, int openSightTimes, bool isSquatupDuringUseMedicate) { }

	// RVA: 0x482E45C Offset: 0x482E45C VA: 0x482E45C
	public EAccount.NewbieChoice CalTemporaryFPSType(float headShotRate, float killTotalTime, int weaponReloadTimes, int openSightTimes, bool UseReleaseGrenade) { }

	// RVA: 0x482E898 Offset: 0x482E898 VA: 0x482E898
	public Dictionary<uint, EventLogger.EventTypeForceTutorialEvaluateInfo> GetDicEventLogForceEvaluateInfos() { }

	// RVA: 0x482E8F8 Offset: 0x482E8F8 VA: 0x482E8F8
	public void ClearDicEventLogForceEvaluateInfos() { }

	// RVA: 0x482E988 Offset: 0x482E988 VA: 0x482E988
	public List<string> GetLoadingCDNUrls() { }

	// RVA: 0x482EC54 Offset: 0x482EC54 VA: 0x482EC54
	public void PreDownloadTutorialLoadingCDN() { }

	// RVA: 0x482EED4 Offset: 0x482EED4 VA: 0x482EED4
	public List<string> GetFpsHudChangeUrls() { }

	// RVA: 0x482F200 Offset: 0x482F200 VA: 0x482F200
	public string GetSkillINtroduceUrl(int index) { }

	// RVA: 0x482F38C Offset: 0x482F38C VA: 0x482F38C
	public List<string> GetSkillINtroduceUrls() { }

	// RVA: 0x482F5A0 Offset: 0x482F5A0 VA: 0x482F5A0
	public void RequestNewbieTutorialDesc(HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x482F7B8 Offset: 0x482F7B8 VA: 0x482F7B8
	public void RequestUpdateAccountNewbieChoice(EAccount.NewbieChoice choice, HttpManager.Priority priority = 0) { }

	// RVA: 0x482FBA8 Offset: 0x482FBA8 VA: 0x482FBA8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x482FC88 Offset: 0x482FC88 VA: 0x482FC88
	private void <RequestNewbieTutorialDesc>b__45_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x482FE70 Offset: 0x482FE70 VA: 0x482FE70
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x482FE78 Offset: 0x482FE78 VA: 0x482FE78
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x482FE80 Offset: 0x482FE80 VA: 0x482FE80
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERequestFlag // TypeDefIndex: 25869
{

	// Fields
	public int value__; // 0x0
	public const UIModelForceTutorial.ERequestFlag None = 0;
	public const UIModelForceTutorial.ERequestFlag Success = 1;
	public const UIModelForceTutorial.ERequestFlag DataError = 2;
	public const UIModelForceTutorial.ERequestFlag RequestError = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EScoreStep // TypeDefIndex: 25870
{

	// Fields
	public int value__; // 0x0
	public const UIModelForceTutorial.EScoreStep None = 0;
	public const UIModelForceTutorial.EScoreStep First = 1;
	public const UIModelForceTutorial.EScoreStep TemporaryNewBie = 2;
	public const UIModelForceTutorial.EScoreStep TemporaryFPS = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EScoreEventType // TypeDefIndex: 25871
{

	// Fields
	public int value__; // 0x0
	public const UIModelForceTutorial.EScoreEventType None = 0;
	public const UIModelForceTutorial.EScoreEventType HeadShotRate = 1;
	public const UIModelForceTutorial.EScoreEventType KillTotalTime = 2;
	public const UIModelForceTutorial.EScoreEventType WeaponReloadNum = 3;
	public const UIModelForceTutorial.EScoreEventType OpenSightNum = 4;
	public const UIModelForceTutorial.EScoreEventType IsSquatupDuringUseMedicate = 5;
	public const UIModelForceTutorial.EScoreEventType UseReleaseGrenade = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 25872
{

	// Fields
	public UIModelForceTutorial <>4__this; // 0x10
	public bool isChoiceChanged; // 0x18
	public EAccount.NewbieChoice oldChoice; // 0x1C
	public EAccount.NewbieChoice choice; // 0x20

	// Methods

	// RVA: 0x482FBA0 Offset: 0x482FBA0 VA: 0x482FBA0
	public void .ctor() { }

	// RVA: 0x482FE88 Offset: 0x482FE88 VA: 0x482FE88
	internal void <RequestUpdateAccountNewbieChoice>b__0(HttpErrorCode errorCode, object res) { }
}
