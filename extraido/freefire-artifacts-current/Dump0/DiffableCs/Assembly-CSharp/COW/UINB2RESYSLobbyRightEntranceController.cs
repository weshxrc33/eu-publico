// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINB2RESYSLobbyRightEntranceController : UIBigEventLobbyEntranceBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15081
{

	// Fields
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0x118
	private UIModelNB2RESYSCollection m_ModelNB2RESYSCollection; // 0x120
	private UIModelActivity m_ModelActivity; // 0x128

	// Methods

	// RVA: 0x185A1F4 Offset: 0x185A1F4 VA: 0x185A1F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x185A2A0 Offset: 0x185A2A0 VA: 0x185A2A0 Slot: 58
	public override ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x185A2F8 Offset: 0x185A2F8 VA: 0x185A2F8 Slot: 59
	public override EActivity.SubType GetActivitySubType() { }

	// RVA: 0x185A350 Offset: 0x185A350 VA: 0x185A350 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x185A75C Offset: 0x185A75C VA: 0x185A75C Slot: 84
	protected override bool EnableTokenComplementRedPoint() { }

	// RVA: 0x185A7B4 Offset: 0x185A7B4 VA: 0x185A7B4 Slot: 73
	protected override void LogClick() { }

	// RVA: 0x185A998 Offset: 0x185A998 VA: 0x185A998 Slot: 82
	protected override bool ShowV2GiftIcon() { }

	// RVA: 0x185A548 Offset: 0x185A548 VA: 0x185A548
	private void PreDownload() { }

	// RVA: 0x185A6FC Offset: 0x185A6FC VA: 0x185A6FC
	private void CalculateKeepsakeTitleClaimable() { }

	// RVA: 0x185AAB8 Offset: 0x185AAB8 VA: 0x185AAB8 Slot: 65
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x185ABE4 Offset: 0x185ABE4 VA: 0x185ABE4 Slot: 64
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x185ADD4 Offset: 0x185ADD4 VA: 0x185ADD4 Slot: 79
	public override bool IsShowRedPointTip() { }

	// RVA: 0x185AF04 Offset: 0x185AF04 VA: 0x185AF04
	private bool IsCaredEntranceID(uint entrance_id) { }

	// RVA: 0x185AF80 Offset: 0x185AF80 VA: 0x185AF80
	public void .ctor() { }

	// RVA: 0x185AF88 Offset: 0x185AF88 VA: 0x185AF88
	public ELimitedEvent.EventID <>iFixBaseProxy_GetBigEventId() { }

	// RVA: 0x185AF90 Offset: 0x185AF90 VA: 0x185AF90
	public EActivity.SubType <>iFixBaseProxy_GetActivitySubType() { }

	// RVA: 0x185AF98 Offset: 0x185AF98 VA: 0x185AF98
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x185AFA0 Offset: 0x185AFA0 VA: 0x185AFA0
	public bool <>iFixBaseProxy_EnableTokenComplementRedPoint() { }

	// RVA: 0x185AFA8 Offset: 0x185AFA8 VA: 0x185AFA8
	public void <>iFixBaseProxy_LogClick() { }

	// RVA: 0x185AFB0 Offset: 0x185AFB0 VA: 0x185AFB0
	public bool <>iFixBaseProxy_ShowV2GiftIcon() { }

	// RVA: 0x185AFB8 Offset: 0x185AFB8 VA: 0x185AFB8
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x185AFC0 Offset: 0x185AFC0 VA: 0x185AFC0
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x185AFC8 Offset: 0x185AFC8 VA: 0x185AFC8
	public bool <>iFixBaseProxy_IsShowRedPointTip() { }
}
