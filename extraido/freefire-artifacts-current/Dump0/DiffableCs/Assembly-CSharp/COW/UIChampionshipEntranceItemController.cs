// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipEntranceItemController : UIOnlineMatchEntranceItemController, ITipsDelegate // TypeDefIndex: 16144
{

	// Fields
	private uint m_ChampionshipType; // 0xF0
	private UIChampionshipEntranceItemView m_View; // 0xF8
	private UIChampionshipEntranceItemController.EntranceInfo m_EntranceInfo; // 0x100
	private UIModelChampionship m_ModelChampionship; // 0x108

	// Methods

	// RVA: 0x1C59E60 Offset: 0x1C59E60 VA: 0x1C59E60
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C59F04 Offset: 0x1C59F04 VA: 0x1C59F04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C5A160 Offset: 0x1C5A160 VA: 0x1C5A160 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C5A200 Offset: 0x1C5A200 VA: 0x1C5A200
	public void SetViewData(EntranceType type, uint championshipType = 1) { }

	// RVA: 0x1C5A5A8 Offset: 0x1C5A5A8 VA: 0x1C5A5A8
	private void SetLockView() { }

	// RVA: 0x1C5A408 Offset: 0x1C5A408 VA: 0x1C5A408
	private void CreateEntranceInfo(EntranceType type) { }

	// RVA: 0x1C5AC98 Offset: 0x1C5AC98 VA: 0x1C5AC98 Slot: 56
	protected override void OnEntranceAnimFinish() { }

	// RVA: 0x1C5B044 Offset: 0x1C5B044 VA: 0x1C5B044 Slot: 61
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x1C5B244 Offset: 0x1C5B244 VA: 0x1C5B244 Slot: 57
	public override long GetEntranceOpenTime() { }

	// RVA: 0x1C5B2CC Offset: 0x1C5B2CC VA: 0x1C5B2CC Slot: 58
	public override long GetSeasonStartTime() { }

	// RVA: 0x1C5B354 Offset: 0x1C5B354 VA: 0x1C5B354 Slot: 59
	public override int GetPriority() { }

	// RVA: 0x1C5B3AC Offset: 0x1C5B3AC VA: 0x1C5B3AC
	public void .ctor() { }

	// RVA: 0x1C5B3B4 Offset: 0x1C5B3B4 VA: 0x1C5B3B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C5B3BC Offset: 0x1C5B3BC VA: 0x1C5B3BC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1C5B3C4 Offset: 0x1C5B3C4 VA: 0x1C5B3C4
	public void <>iFixBaseProxy_OnEntranceAnimFinish() { }

	// RVA: 0x1C5B3CC Offset: 0x1C5B3CC VA: 0x1C5B3CC
	public long <>iFixBaseProxy_GetEntranceOpenTime() { }

	// RVA: 0x1C5B3D4 Offset: 0x1C5B3D4 VA: 0x1C5B3D4
	public long <>iFixBaseProxy_GetSeasonStartTime() { }

	// RVA: 0x1C5B3DC Offset: 0x1C5B3DC VA: 0x1C5B3DC
	public int <>iFixBaseProxy_GetPriority() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EntranceInfo // TypeDefIndex: 16141
{

	// Fields
	protected UIChampionshipEntranceItemView m_View; // 0x10
	protected ChampionshipOpenInfoDesc m_ChampionshipOpenInfo; // 0x18
	protected ChampionshipSettingDesc m_ChampionshipSettingInfo; // 0x20
	protected UIModelChampionship m_ModelChampionship; // 0x28
	protected uint m_ChampionshipType; // 0x30
	protected UIModelChampionship.ChampionshipOpenState m_ChampionshipState; // 0x34
	protected MapOpeningInfo m_MapInfo; // 0x38
	private bool m_Clicked; // 0x40
	private Dictionary<int, UIToggleButton> m_StateBtnDict; // 0x48
	private Dictionary<uint, GameObject> m_OpenDayDict; // 0x50
	private Dictionary<uint, GameObject> m_UnOpenDayDict; // 0x58
	private UIChampionshipEntranceItemController m_Ctrl; // 0x60
	protected static Dictionary<int, UIChampionshipEntranceItemController.EntranceInfo.EntranceStateInfo> m_EntranceStateInfoDict; // 0x0

	// Methods

	// RVA: 0x1C5B3E4 Offset: 0x1C5B3E4 VA: 0x1C5B3E4
	public void .ctor(UIChampionshipEntranceItemController ctrl, uint type) { }

	// RVA: 0x1C5A510 Offset: 0x1C5A510 VA: 0x1C5A510
	public void RefreshView() { }

	// RVA: 0x1C5BDD0 Offset: 0x1C5BDD0 VA: 0x1C5BDD0 Slot: 4
	protected virtual void OnRefreshView() { }

	// RVA: 0x1C5BE24 Offset: 0x1C5BE24 VA: 0x1C5BE24
	private void SetDetailedInfo() { }

	// RVA: 0x1C5C694 Offset: 0x1C5C694 VA: 0x1C5C694
	private void SetSettingInfo() { }

	// RVA: 0x1C5C9CC Offset: 0x1C5C9CC VA: 0x1C5C9CC Slot: 5
	protected virtual void OnSetSettingInfo() { }

	// RVA: 0x1C5CB90 Offset: 0x1C5CB90 VA: 0x1C5CB90
	protected void SetOpenInfo() { }

	// RVA: 0x1C5CCF0 Offset: 0x1C5CCF0 VA: 0x1C5CCF0
	protected void SetMapOpenInfo() { }

	// RVA: 0x1C5B944 Offset: 0x1C5B944 VA: 0x1C5B944
	private void RefreshViewByState() { }

	// RVA: 0x1C5CF98 Offset: 0x1C5CF98 VA: 0x1C5CF98
	private void OnEntranceBtnClick() { }

	// RVA: 0x1C5AD00 Offset: 0x1C5AD00 VA: 0x1C5AD00
	public void OnEntranceAnimFinish() { }

	// RVA: 0x1C5A30C Offset: 0x1C5A30C VA: 0x1C5A30C
	public void Clear() { }

	// RVA: 0x1C5D374 Offset: 0x1C5D374 VA: 0x1C5D374
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class EntranceStateInfo // TypeDefIndex: 16140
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

	// RVA: 0x1C5DAF8 Offset: 0x1C5DAF8 VA: 0x1C5DAF8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FFCEntrance : UIChampionshipEntranceItemController.EntranceInfo // TypeDefIndex: 16142
{

	// Methods

	// RVA: 0x1C5AA2C Offset: 0x1C5AA2C VA: 0x1C5AA2C
	public void .ctor(UIChampionshipEntranceItemController ctrl, uint type) { }

	// RVA: 0x1C5DB8C Offset: 0x1C5DB8C VA: 0x1C5DB8C Slot: 4
	protected override void OnRefreshView() { }

	// RVA: 0x1C5DC24 Offset: 0x1C5DC24 VA: 0x1C5DC24 Slot: 5
	protected override void OnSetSettingInfo() { }

	// RVA: 0x1C5DD04 Offset: 0x1C5DD04 VA: 0x1C5DD04
	public void <>iFixBaseProxy_OnRefreshView() { }

	// RVA: 0x1C5DD58 Offset: 0x1C5DD58 VA: 0x1C5DD58
	public void <>iFixBaseProxy_OnSetSettingInfo() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class OpenThirdPartyEntrance : UIChampionshipEntranceItemController.EntranceInfo // TypeDefIndex: 16143
{

	// Methods

	// RVA: 0x1C5ABC8 Offset: 0x1C5ABC8 VA: 0x1C5ABC8
	public void .ctor(UIChampionshipEntranceItemController ctrl, uint type) { }

	// RVA: 0x1C5DD5C Offset: 0x1C5DD5C VA: 0x1C5DD5C Slot: 4
	protected override void OnRefreshView() { }

	// RVA: 0x1C5DDF4 Offset: 0x1C5DDF4 VA: 0x1C5DDF4 Slot: 5
	protected override void OnSetSettingInfo() { }

	// RVA: 0x1C5DE4C Offset: 0x1C5DE4C VA: 0x1C5DE4C
	public void <>iFixBaseProxy_OnRefreshView() { }

	// RVA: 0x1C5DEA0 Offset: 0x1C5DEA0 VA: 0x1C5DEA0
	public void <>iFixBaseProxy_OnSetSettingInfo() { }
}
