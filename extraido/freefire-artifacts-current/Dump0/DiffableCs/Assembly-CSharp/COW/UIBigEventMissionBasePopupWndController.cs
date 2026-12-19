// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIBigEventMissionBasePopupWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 14768
{

	// Fields
	protected UIButton MaskButton; // 0xF0
	protected UIButton BtnClose; // 0xF8
	protected UIButton AllClaimedBtn; // 0x100
	protected UITable2 Table; // 0x108
	protected UINetworkTextureExt MissionTitleCdn; // 0x110
	protected GameObject MissionTitleLabel; // 0x118
	protected UILabel DailyLimitLabel; // 0x120
	protected UIModelActivity m_ModelActivity; // 0x128
	protected UIModelBigEvent m_ModelBigEvent; // 0x130
	protected BigEventMissionManager m_MissionManager; // 0x138
	protected List<IBigEventMissionData> m_MissionDataList; // 0x140
	protected readonly string DAILY_LIMIT_LOC; // 0x148
	protected readonly int SPECIAL_TYPE; // 0x150
	protected readonly int NORMAL_TYPE; // 0x154

	// Methods

	// RVA: 0x1714118 Offset: 0x1714118 VA: 0x1714118
	public static ResourceID GetResourceID() { }

	//  Slot: 80
	protected abstract EActivity.SubType GetActivitySubType();

	//  Slot: 81
	protected abstract ELimitedEvent.EventID GetBigEventID();

	//  Slot: 82
	protected abstract UICommonRewardWndController.WndStyleEnum GetRewardWndStyle();

	//  Slot: 83
	protected abstract uint GetTokenId();

	//  Slot: 84
	protected abstract int GetMissionTitleCdnType();

	//  Slot: 85
	protected abstract UIBigEventMissionBaseItemController OpenMissionItemController(Transform parent);

	//  Slot: 86
	protected abstract UIBigEventMissionSpecialBaseItemController OpenSpecialMissionItemController(Transform parent);

	// RVA: 0x17141BC Offset: 0x17141BC VA: 0x17141BC Slot: 87
	protected virtual UIModelBigEvent.EBigEventEntranceID GetEntranceID() { }

	// RVA: 0x1714214 Offset: 0x1714214 VA: 0x1714214 Slot: 88
	protected virtual string GetDailyLimitLocKey() { }

	// RVA: 0x171426C Offset: 0x171426C VA: 0x171426C Slot: 89
	protected virtual Vector2 GetItemSize() { }

	// RVA: 0x17144FC Offset: 0x17144FC VA: 0x17144FC Slot: 90
	protected virtual Vector2 GetSpecialItemSize() { }

	// RVA: 0x1714390 Offset: 0x1714390 VA: 0x1714390
	protected Vector2 GetAdjustedItemSize(Vector2 defaultSize) { }

	// RVA: 0x1714620 Offset: 0x1714620 VA: 0x1714620 Slot: 91
	protected virtual UITable2.Margin GetItemMargin() { }

	// RVA: 0x1714764 Offset: 0x1714764 VA: 0x1714764 Slot: 92
	protected virtual UITable2.Margin GetSpecialItemMargin() { }

	// RVA: 0x17148A8 Offset: 0x17148A8 VA: 0x17148A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1714C94 Offset: 0x1714C94 VA: 0x1714C94 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1714D28 Offset: 0x1714D28 VA: 0x1714D28 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1714D80 Offset: 0x1714D80 VA: 0x1714D80 Slot: 93
	protected virtual void InitMissionManager() { }

	// RVA: 0x1714ECC Offset: 0x1714ECC VA: 0x1714ECC Slot: 94
	protected virtual void InitMissionTitle() { }

	// RVA: 0x171518C Offset: 0x171518C VA: 0x171518C Slot: 95
	protected virtual void OnClickClose() { }

	// RVA: 0x17151E8 Offset: 0x17151E8 VA: 0x17151E8 Slot: 96
	protected virtual void LogClick(string posfix) { }

	// RVA: 0x17153C0 Offset: 0x17153C0 VA: 0x17153C0 Slot: 97
	protected virtual void CaculateAllClaimedBtnStateAndDailyLimit() { }

	// RVA: 0x171590C Offset: 0x171590C VA: 0x171590C Slot: 98
	protected virtual void OnClickAllClaimedBtn() { }

	// RVA: 0x1715EF4 Offset: 0x1715EF4 VA: 0x1715EF4 Slot: 99
	protected virtual void InitTable2Template() { }

	// RVA: 0x171609C Offset: 0x171609C VA: 0x171609C Slot: 100
	protected virtual void InitMissionView() { }

	// RVA: 0x171648C Offset: 0x171648C VA: 0x171648C Slot: 101
	protected virtual void ReloadMissionView() { }

	// RVA: 0x1716894 Offset: 0x1716894 VA: 0x1716894 Slot: 102
	protected virtual void RefreshMissionView() { }

	// RVA: 0x17169F4 Offset: 0x17169F4 VA: 0x17169F4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1716A70 Offset: 0x1716A70 VA: 0x1716A70 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1716BA4 Offset: 0x1716BA4 VA: 0x1716BA4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1716C58 Offset: 0x1716C58 VA: 0x1716C58
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1716CC4 Offset: 0x1716CC4 VA: 0x1716CC4
	private UITable2.IUITable2Item <InitTable2Template>b__38_0() { }

	[CompilerGenerated]
	// RVA: 0x1716D14 Offset: 0x1716D14 VA: 0x1716D14
	private UITable2.IUITable2Item <InitTable2Template>b__38_1() { }

	// RVA: 0x1716D64 Offset: 0x1716D64 VA: 0x1716D64
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1716D6C Offset: 0x1716D6C VA: 0x1716D6C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1716D74 Offset: 0x1716D74 VA: 0x1716D74
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1716D7C Offset: 0x1716D7C VA: 0x1716D7C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
