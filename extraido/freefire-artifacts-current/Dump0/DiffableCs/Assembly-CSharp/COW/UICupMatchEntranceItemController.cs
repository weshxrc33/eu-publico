// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchEntranceItemController : UIOnlineMatchEntranceItemController, IUIModelDataChangeObserver // TypeDefIndex: 16348
{

	// Fields
	private UIChampionshipEntranceItemView m_View; // 0xF0
	private UICupMatchEntranceItemController.EntranceInfo m_EntranceInfo; // 0xF8
	private UIModelCupMatch m_ModelCupMatch; // 0x100
	private int m_CupMatchKey; // 0x108

	// Methods

	// RVA: 0x1D52F60 Offset: 0x1D52F60 VA: 0x1D52F60
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D53004 Offset: 0x1D53004 VA: 0x1D53004 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D53264 Offset: 0x1D53264 VA: 0x1D53264 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D532D4 Offset: 0x1D532D4 VA: 0x1D532D4
	public void SetViewData(int key) { }

	// RVA: 0x1D535E0 Offset: 0x1D535E0 VA: 0x1D535E0
	private void SetLockView() { }

	// RVA: 0x1D534C0 Offset: 0x1D534C0 VA: 0x1D534C0
	private void CreateEntranceInfo(int key) { }

	// RVA: 0x1D54768 Offset: 0x1D54768 VA: 0x1D54768 Slot: 56
	protected override void OnEntranceAnimFinish() { }

	// RVA: 0x1D549D0 Offset: 0x1D549D0 VA: 0x1D549D0 Slot: 57
	public override long GetEntranceOpenTime() { }

	// RVA: 0x1D54A40 Offset: 0x1D54A40 VA: 0x1D54A40 Slot: 58
	public override long GetSeasonStartTime() { }

	// RVA: 0x1D54AB0 Offset: 0x1D54AB0 VA: 0x1D54AB0 Slot: 59
	public override int GetPriority() { }

	// RVA: 0x1D54B08 Offset: 0x1D54B08 VA: 0x1D54B08 Slot: 60
	public override int GetMatchType() { }

	// RVA: 0x1D54B64 Offset: 0x1D54B64 VA: 0x1D54B64 Slot: 61
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D54D5C Offset: 0x1D54D5C VA: 0x1D54D5C Slot: 62
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D54DE0 Offset: 0x1D54DE0 VA: 0x1D54DE0
	public void .ctor() { }

	// RVA: 0x1D54DE8 Offset: 0x1D54DE8 VA: 0x1D54DE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D54DF0 Offset: 0x1D54DF0 VA: 0x1D54DF0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1D54DF8 Offset: 0x1D54DF8 VA: 0x1D54DF8
	public void <>iFixBaseProxy_OnEntranceAnimFinish() { }

	// RVA: 0x1D54E00 Offset: 0x1D54E00 VA: 0x1D54E00
	public long <>iFixBaseProxy_GetEntranceOpenTime() { }

	// RVA: 0x1D54E08 Offset: 0x1D54E08 VA: 0x1D54E08
	public long <>iFixBaseProxy_GetSeasonStartTime() { }

	// RVA: 0x1D54E10 Offset: 0x1D54E10 VA: 0x1D54E10
	public int <>iFixBaseProxy_GetPriority() { }

	// RVA: 0x1D54E18 Offset: 0x1D54E18 VA: 0x1D54E18
	public int <>iFixBaseProxy_GetMatchType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EntranceInfo // TypeDefIndex: 16347
{

	// Fields
	private UIChampionshipEntranceItemView m_View; // 0x10
	private CupOpenInfoDesc m_CupMatchOpenInfo; // 0x18
	private CupSettingDesc m_CupMatchSetting; // 0x20
	private CupCDNSettingDesc m_CupCDNSetting; // 0x28
	private UIModelCupMatch m_ModelCupMatch; // 0x30
	private int m_CupMatchKey; // 0x38
	private UIModelCupMatch.CupMatchOpenState m_CupMatchState; // 0x3C
	private MapOpeningInfo m_MapInfo; // 0x40
	private bool m_Clicked; // 0x48
	private Dictionary<int, UIToggleButton> m_StateBtnDict; // 0x50
	private Dictionary<uint, GameObject> m_OpenDayDict; // 0x58
	private Dictionary<uint, GameObject> m_UnOpenDayDict; // 0x60
	private UICupMatchEntranceItemController m_Ctrl; // 0x68
	private UICountDownController m_CountDownCtrl; // 0x70
	protected Dictionary<int, UICupMatchEntranceItemController.EntranceInfo.EntranceStateInfo> m_EntranceStateInfoDict; // 0x78

	// Methods

	// RVA: 0x1D53A7C Offset: 0x1D53A7C VA: 0x1D53A7C
	public void .ctor(UICupMatchEntranceItemController ctrl, int key) { }

	// RVA: 0x1D53574 Offset: 0x1D53574 VA: 0x1D53574
	public void RefreshView() { }

	// RVA: 0x1D55500 Offset: 0x1D55500 VA: 0x1D55500
	private void SetDetailedInfo() { }

	// RVA: 0x1D55C48 Offset: 0x1D55C48 VA: 0x1D55C48
	private void SetSettingInfo() { }

	// RVA: 0x1D55E4C Offset: 0x1D55E4C VA: 0x1D55E4C
	protected void SetOpenInfo() { }

	// RVA: 0x1D55FAC Offset: 0x1D55FAC VA: 0x1D55FAC
	protected void SetMapOpenInfo() { }

	// RVA: 0x1D54EB4 Offset: 0x1D54EB4 VA: 0x1D54EB4
	private void RefreshViewByState() { }

	// RVA: 0x1D56254 Offset: 0x1D56254 VA: 0x1D56254
	private void OnEntranceBtnClick() { }

	// RVA: 0x1D547D0 Offset: 0x1D547D0 VA: 0x1D547D0
	public void OnEntranceAnimFinish() { }

	[CompilerGenerated]
	// RVA: 0x1D567A8 Offset: 0x1D567A8 VA: 0x1D567A8
	private void <RefreshViewByState>b__22_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class EntranceStateInfo // TypeDefIndex: 16346
{

	// Fields
	public bool SubscriptState; // 0x10
	public string SubscriptText; // 0x18
	public bool TicketState; // 0x20
	public bool ShowTimeEffect; // 0x21
	public bool ShowSeasonTime; // 0x22
	public bool ShowWeekTime; // 0x23
	public bool ShowDayTime; // 0x24
	public bool ShowStartTime; // 0x25
	public bool ShowSettleTime; // 0x26
	public bool ShowMatchFinished; // 0x27
	public string OpenTimeDescText; // 0x28
	public bool ShowComingSoon; // 0x30
	public bool ShowDetailBtn; // 0x31
	public bool ShowOpenTime; // 0x32

	// Methods

	// RVA: 0x1D54E20 Offset: 0x1D54E20 VA: 0x1D54E20
	public void .ctor() { }
}
