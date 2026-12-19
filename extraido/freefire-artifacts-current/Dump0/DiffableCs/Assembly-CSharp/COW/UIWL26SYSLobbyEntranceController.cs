// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWL26SYSLobbyEntranceController : UIBigEventLobbyEntranceBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15585
{

	// Fields
	private UIModelWL26SYS m_ModelWL26SYS; // 0x118

	// Methods

	// RVA: 0x1A0F1A0 Offset: 0x1A0F1A0 VA: 0x1A0F1A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A0F24C Offset: 0x1A0F24C VA: 0x1A0F24C Slot: 58
	public override ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x1A0F2A4 Offset: 0x1A0F2A4 VA: 0x1A0F2A4 Slot: 59
	public override EActivity.SubType GetActivitySubType() { }

	// RVA: 0x1A0F2FC Offset: 0x1A0F2FC VA: 0x1A0F2FC Slot: 60
	protected override UIModelBigEvent.EBigEventEntranceID GetEntranceId() { }

	// RVA: 0x1A0F350 Offset: 0x1A0F350 VA: 0x1A0F350 Slot: 61
	public override uint GetTipTypeValue() { }

	// RVA: 0x1A0F3A8 Offset: 0x1A0F3A8 VA: 0x1A0F3A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A0F584 Offset: 0x1A0F584 VA: 0x1A0F584 Slot: 84
	protected override bool EnableTokenComplementRedPoint() { }

	// RVA: 0x1A0F5DC Offset: 0x1A0F5DC VA: 0x1A0F5DC Slot: 73
	protected override void LogClick() { }

	// RVA: 0x1A0F73C Offset: 0x1A0F73C VA: 0x1A0F73C Slot: 82
	protected override bool ShowV2GiftIcon() { }

	// RVA: 0x1A0F830 Offset: 0x1A0F830 VA: 0x1A0F830 Slot: 83
	protected override bool ShowV2RedPoint() { }

	// RVA: 0x1A0F8D8 Offset: 0x1A0F8D8 VA: 0x1A0F8D8 Slot: 79
	public override bool IsShowRedPointTip() { }

	// RVA: 0x1A0F9DC Offset: 0x1A0F9DC VA: 0x1A0F9DC
	private bool IsCaredEntranceID(uint entrance_id) { }

	// RVA: 0x1A0FA6C Offset: 0x1A0FA6C VA: 0x1A0FA6C Slot: 65
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1A0FAF8 Offset: 0x1A0FAF8 VA: 0x1A0FAF8 Slot: 64
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1A0FC38 Offset: 0x1A0FC38 VA: 0x1A0FC38
	public void .ctor() { }

	// RVA: 0x1A0FC40 Offset: 0x1A0FC40 VA: 0x1A0FC40
	public ELimitedEvent.EventID <>iFixBaseProxy_GetBigEventId() { }

	// RVA: 0x1A0FC48 Offset: 0x1A0FC48 VA: 0x1A0FC48
	public EActivity.SubType <>iFixBaseProxy_GetActivitySubType() { }

	// RVA: 0x1A0FC50 Offset: 0x1A0FC50 VA: 0x1A0FC50
	public UIModelBigEvent.EBigEventEntranceID <>iFixBaseProxy_GetEntranceId() { }

	// RVA: 0x1A0FC58 Offset: 0x1A0FC58 VA: 0x1A0FC58
	public uint <>iFixBaseProxy_GetTipTypeValue() { }

	// RVA: 0x1A0FC60 Offset: 0x1A0FC60 VA: 0x1A0FC60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A0FC68 Offset: 0x1A0FC68 VA: 0x1A0FC68
	public bool <>iFixBaseProxy_EnableTokenComplementRedPoint() { }

	// RVA: 0x1A0FC70 Offset: 0x1A0FC70 VA: 0x1A0FC70
	public void <>iFixBaseProxy_LogClick() { }

	// RVA: 0x1A0FC78 Offset: 0x1A0FC78 VA: 0x1A0FC78
	public bool <>iFixBaseProxy_ShowV2GiftIcon() { }

	// RVA: 0x1A0FC80 Offset: 0x1A0FC80 VA: 0x1A0FC80
	public bool <>iFixBaseProxy_ShowV2RedPoint() { }

	// RVA: 0x1A0FC88 Offset: 0x1A0FC88 VA: 0x1A0FC88
	public bool <>iFixBaseProxy_IsShowRedPointTip() { }

	// RVA: 0x1A0FC90 Offset: 0x1A0FC90 VA: 0x1A0FC90
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x1A0FC98 Offset: 0x1A0FC98 VA: 0x1A0FC98
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }
}
