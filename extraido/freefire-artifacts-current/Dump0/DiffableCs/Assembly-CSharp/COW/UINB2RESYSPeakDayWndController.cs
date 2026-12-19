// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSPeakDayWndController : UIBigEventPeakDayWndBaseController // TypeDefIndex: 15105
{

	// Fields
	private readonly Vector2 ITEM_SIZE; // 0x114
	private const float ITEM_SPACE = 23;
	private UIModelBigEvent m_ModelBigEvent; // 0x120
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0x128
	private UINB2RESYSPeakDayWndView m_PeakDayWndView; // 0x130
	private UICountDownController m_CountDownCtrl; // 0x138
	private UIStandardItemMAXBController m_BigRewardItemCtrl; // 0x140
	private BaseItemInfo m_TopBigPrizeItemInfo; // 0x148
	private int m_ReachedDayIndex; // 0x150
	private int m_TotalDayCount; // 0x154
	private float m_ProgressWidth; // 0x158
	private int m_CurBigRewardIndex; // 0x15C
	private int m_NextBigRewardIndex; // 0x160
	private float m_CurRightPosX; // 0x164
	private float m_CurLeftPosX; // 0x168

	// Methods

	// RVA: 0x1867198 Offset: 0x1867198 VA: 0x1867198
	public static ResourceID GetResourceID() { }

	// RVA: 0x1867244 Offset: 0x1867244 VA: 0x1867244 Slot: 80
	public override ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x186729C Offset: 0x186729C VA: 0x186729C Slot: 81
	public override EActivity.SubType GetActivitySubType() { }

	// RVA: 0x18672F4 Offset: 0x18672F4 VA: 0x18672F4 Slot: 86
	public override UICommonRewardWndController.WndStyleEnum GetRewandWndStyle() { }

	// RVA: 0x186734C Offset: 0x186734C VA: 0x186734C Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x18673A4 Offset: 0x18673A4 VA: 0x18673A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1867CD8 Offset: 0x1867CD8 VA: 0x1867CD8
	private void Update() { }

	// RVA: 0x1867820 Offset: 0x1867820 VA: 0x1867820
	private void InitView() { }

	// RVA: 0x1868078 Offset: 0x1868078 VA: 0x1868078
	private void InitCountDown() { }

	// RVA: 0x18681FC Offset: 0x18681FC VA: 0x18681FC
	private void InitTable2Template() { }

	// RVA: 0x18684FC Offset: 0x18684FC VA: 0x18684FC
	private void RefershView() { }

	// RVA: 0x1867D78 Offset: 0x1867D78 VA: 0x1867D78
	private void RefreshBigReward(bool force = false) { }

	// RVA: 0x1868750 Offset: 0x1868750 VA: 0x1868750
	private void RefreshProgressBar(bool force) { }

	// RVA: 0x1868920 Offset: 0x1868920 VA: 0x1868920
	private void RefreshBigRewardPreview(bool force) { }

	// RVA: 0x1868B98 Offset: 0x1868B98 VA: 0x1868B98
	private void SetBigRewardContainerActive(bool active) { }

	// RVA: 0x1867DE8 Offset: 0x1867DE8 VA: 0x1867DE8
	private void ShowTitleCdn() { }

	// RVA: 0x1867ED8 Offset: 0x1867ED8 VA: 0x1867ED8
	private void ShowBgCdn() { }

	// RVA: 0x186840C Offset: 0x186840C VA: 0x186840C
	private void ShowTopBigPrizeCdn() { }

	// RVA: 0x1868C70 Offset: 0x1868C70 VA: 0x1868C70
	private void ShowFloatingBigRewardCdn(int index) { }

	// RVA: 0x1868E38 Offset: 0x1868E38 VA: 0x1868E38
	private void ShowFloatingBigRewardItem(AwardDesc awardDesc) { }

	// RVA: 0x18690C0 Offset: 0x18690C0 VA: 0x18690C0
	private void OnClickCloseBtn() { }

	// RVA: 0x186911C Offset: 0x186911C VA: 0x186911C
	private void OnClickClaimBtn() { }

	// RVA: 0x186917C Offset: 0x186917C VA: 0x186917C
	private void OnClickRuleBtn() { }

	// RVA: 0x18698EC Offset: 0x18698EC VA: 0x18698EC
	private void OnClickBigPrizeLookBtn() { }

	// RVA: 0x1869A9C Offset: 0x1869A9C VA: 0x1869A9C
	private void OnClickBigRewardBtn() { }

	// RVA: 0x1869B64 Offset: 0x1869B64 VA: 0x1869B64 Slot: 89
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1869C28 Offset: 0x1869C28 VA: 0x1869C28 Slot: 90
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1867FC8 Offset: 0x1867FC8 VA: 0x1867FC8
	private bool IsDescValid() { }

	// RVA: 0x18682F0 Offset: 0x18682F0 VA: 0x18682F0
	private AwardDesc GetAwardDesc(int index) { }

	// RVA: 0x1869958 Offset: 0x1869958 VA: 0x1869958
	private void PreviewItem(BaseItemInfo itemInfo) { }

	// RVA: 0x1869CAC Offset: 0x1869CAC VA: 0x1869CAC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1869CD8 Offset: 0x1869CD8 VA: 0x1869CD8
	private UITable2.IUITable2Item <InitTable2Template>b__24_0() { }

	// RVA: 0x1869D8C Offset: 0x1869D8C VA: 0x1869D8C
	public ELimitedEvent.EventID <>iFixBaseProxy_GetBigEventId() { }

	// RVA: 0x1869D94 Offset: 0x1869D94 VA: 0x1869D94
	public EActivity.SubType <>iFixBaseProxy_GetActivitySubType() { }

	// RVA: 0x1869D9C Offset: 0x1869D9C VA: 0x1869D9C
	public UICommonRewardWndController.WndStyleEnum <>iFixBaseProxy_GetRewandWndStyle() { }

	// RVA: 0x1869DA4 Offset: 0x1869DA4 VA: 0x1869DA4
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1869DAC Offset: 0x1869DAC VA: 0x1869DAC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1869DB4 Offset: 0x1869DB4 VA: 0x1869DB4
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1869DBC Offset: 0x1869DBC VA: 0x1869DBC
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }
}
