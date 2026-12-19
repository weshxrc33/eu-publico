// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWL26SYSPeakDayWndController : UIBigEventPeakDayWndBaseController // TypeDefIndex: 15495
{

	// Fields
	private UIWL26SYSPeakDayWndView m_PeakDayView; // 0x118
	private UIModelWL26SYS m_ModelWL26SYS; // 0x120
	private UIModelBigEvent m_ModelBigEvent; // 0x128
	private BaseItemInfo m_SuperPrizeItemInfo; // 0x130
	private int m_CheckInIndex; // 0x138
	private int m_CheckDays; // 0x13C
	private int m_SuperPrizeIndex; // 0x140
	private int m_CurrentBigRewardIndex; // 0x144
	private int m_NextBigRewardIndex; // 0x148
	private float m_ProgressWidth; // 0x14C
	private float m_BigRewardWidgetWidth; // 0x150
	private float m_CurrentLeftPosition; // 0x154
	private float m_CurrentRightPosition; // 0x158
	private bool m_IsClaiming; // 0x15C
	private ulong m_StartShowTime; // 0x160
	private bool m_IsStayTiming; // 0x168

	// Methods

	// RVA: 0x19EFFBC Offset: 0x19EFFBC VA: 0x19EFFBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x19F0068 Offset: 0x19F0068 VA: 0x19F0068 Slot: 80
	public override ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x19F00C0 Offset: 0x19F00C0 VA: 0x19F00C0 Slot: 81
	public override EActivity.SubType GetActivitySubType() { }

	// RVA: 0x19F0118 Offset: 0x19F0118 VA: 0x19F0118 Slot: 83
	public override string GetPeakDayLoginKey() { }

	// RVA: 0x19F0198 Offset: 0x19F0198 VA: 0x19F0198 Slot: 85
	public override string GetPeakDayTitleKey() { }

	// RVA: 0x19F0218 Offset: 0x19F0218 VA: 0x19F0218 Slot: 86
	public override UICommonRewardWndController.WndStyleEnum GetRewandWndStyle() { }

	// RVA: 0x19F0270 Offset: 0x19F0270 VA: 0x19F0270 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19F09E0 Offset: 0x19F09E0 VA: 0x19F09E0 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x19F0A38 Offset: 0x19F0A38 VA: 0x19F0A38 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x19F0AEC Offset: 0x19F0AEC VA: 0x19F0AEC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x19F0CA8 Offset: 0x19F0CA8 VA: 0x19F0CA8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19F0B50 Offset: 0x19F0B50 VA: 0x19F0B50
	private void LogPeakDayStayTime() { }

	// RVA: 0x19F070C Offset: 0x19F070C VA: 0x19F070C
	private void InitView() { }

	// RVA: 0x19F0D0C Offset: 0x19F0D0C VA: 0x19F0D0C
	private void InitBigPrizeData() { }

	// RVA: 0x19F13BC Offset: 0x19F13BC VA: 0x19F13BC
	private void SetCdnTexture(UINetworkTexture texture, int cdnType) { }

	// RVA: 0x19F0ECC Offset: 0x19F0ECC VA: 0x19F0ECC
	private void InitCountDown() { }

	// RVA: 0x19F1534 Offset: 0x19F1534 VA: 0x19F1534
	private bool IsPeakDayEnded() { }

	// RVA: 0x19F15A8 Offset: 0x19F15A8 VA: 0x19F15A8
	private void OnPeakDayCountDownFinished() { }

	[IDTag(1)]
	// RVA: 0x19F174C Offset: 0x19F174C VA: 0x19F174C
	private void RefreshView() { }

	[IDTag(0)]
	// RVA: 0x19F1078 Offset: 0x19F1078 VA: 0x19F1078
	private void RefreshView(bool scrollToProgress) { }

	// RVA: 0x19F1A2C Offset: 0x19F1A2C VA: 0x19F1A2C
	private void OnClickClaim() { }

	// RVA: 0x19F1AD8 Offset: 0x19F1AD8 VA: 0x19F1AD8
	private void OnClickSuperPrizeLook() { }

	// RVA: 0x19F1CE8 Offset: 0x19F1CE8 VA: 0x19F1CE8
	private void OnClickCurrentBigReward() { }

	// RVA: 0x19F1DB8 Offset: 0x19F1DB8 VA: 0x19F1DB8
	private void OnClickNextBigReward() { }

	// RVA: 0x19F1B5C Offset: 0x19F1B5C VA: 0x19F1B5C
	private void ShowItemDetail(BaseItemInfo itemInfo, Vector3 position) { }

	// RVA: 0x19F12AC Offset: 0x19F12AC VA: 0x19F12AC
	private AwardDesc GetAwardDesc(int index) { }

	// RVA: 0x19F1E60 Offset: 0x19F1E60 VA: 0x19F1E60
	private void Update() { }

	// RVA: 0x19F17A8 Offset: 0x19F17A8 VA: 0x19F17A8
	private void RefreshBigReward(bool force) { }

	// RVA: 0x19F1EBC Offset: 0x19F1EBC VA: 0x19F1EBC
	private void RefreshProgress(bool force) { }

	// RVA: 0x19F2084 Offset: 0x19F2084 VA: 0x19F2084
	private void ShowCurrentBigReward(int index) { }

	// RVA: 0x19F2238 Offset: 0x19F2238 VA: 0x19F2238 Slot: 90
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19F22C0 Offset: 0x19F22C0 VA: 0x19F22C0 Slot: 89
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19F242C Offset: 0x19F242C VA: 0x19F242C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19F2448 Offset: 0x19F2448 VA: 0x19F2448
	private UITable2.IUITable2Item <InitView>b__28_0() { }

	// RVA: 0x19F24FC Offset: 0x19F24FC VA: 0x19F24FC
	public ELimitedEvent.EventID <>iFixBaseProxy_GetBigEventId() { }

	// RVA: 0x19F2504 Offset: 0x19F2504 VA: 0x19F2504
	public EActivity.SubType <>iFixBaseProxy_GetActivitySubType() { }

	// RVA: 0x19F250C Offset: 0x19F250C VA: 0x19F250C
	public string <>iFixBaseProxy_GetPeakDayLoginKey() { }

	// RVA: 0x19F2514 Offset: 0x19F2514 VA: 0x19F2514
	public string <>iFixBaseProxy_GetPeakDayTitleKey() { }

	// RVA: 0x19F251C Offset: 0x19F251C VA: 0x19F251C
	public UICommonRewardWndController.WndStyleEnum <>iFixBaseProxy_GetRewandWndStyle() { }

	// RVA: 0x19F2524 Offset: 0x19F2524 VA: 0x19F2524
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19F252C Offset: 0x19F252C VA: 0x19F252C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x19F2534 Offset: 0x19F2534 VA: 0x19F2534
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x19F253C Offset: 0x19F253C VA: 0x19F253C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x19F2544 Offset: 0x19F2544 VA: 0x19F2544
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19F254C Offset: 0x19F254C VA: 0x19F254C
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x19F2554 Offset: 0x19F2554 VA: 0x19F2554
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }
}
