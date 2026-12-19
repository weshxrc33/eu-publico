// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITenth_Special_Sys_DailyTaskController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15251
{

	// Fields
	private UITenth_Special_Sys_DailyTaskWndView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private UIModelTenth_Special_Sys m_Model; // 0xC0
	private ClientActivityDesc m_ActivityDesc; // 0xC8
	private List<UIStandardItemMiniController> m_ListRewardItemCtrl; // 0xD0
	private List<GameObject> m_RewardItemVfxList; // 0xD8
	private EActivity.State m_ActivityState; // 0xE0
	private const int MaxTaskNum = 3;

	// Methods

	// RVA: 0x18F93FC Offset: 0x18F93FC VA: 0x18F93FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x18F94A8 Offset: 0x18F94A8 VA: 0x18F94A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x18F9894 Offset: 0x18F9894 VA: 0x18F9894 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x18F9B80 Offset: 0x18F9B80 VA: 0x18F9B80
	public void SetPanelDepth(int depth) { }

	// RVA: 0x18F9C00 Offset: 0x18F9C00 VA: 0x18F9C00
	public void Refresh() { }

	// RVA: 0x18FA538 Offset: 0x18FA538 VA: 0x18FA538
	private void RepositionBtnGroup() { }

	// RVA: 0x18FA6FC Offset: 0x18FA6FC VA: 0x18FA6FC
	private void RefreshProcess(ActivityClientInfo info) { }

	// RVA: 0x18FA8BC Offset: 0x18FA8BC VA: 0x18FA8BC
	private uint GetCurrentProcessMaxCondition(ActivityClientInfo info) { }

	// RVA: 0x18FA984 Offset: 0x18FA984 VA: 0x18FA984
	private int GetCurrentMultiClaimStageIndex(ActivityClientInfo info) { }

	// RVA: 0x18FA5B0 Offset: 0x18FA5B0 VA: 0x18FA5B0
	private EActivity.State GetActivityState(ActivityClientInfo info) { }

	// RVA: 0x18FA084 Offset: 0x18FA084 VA: 0x18FA084
	private void RefreshAward(ActivityClientInfo info) { }

	// RVA: 0x18FACA4 Offset: 0x18FACA4 VA: 0x18FACA4
	private void RefreshRewardItemVfx(int awardCount) { }

	// RVA: 0x18FB200 Offset: 0x18FB200 VA: 0x18FB200
	private void RefreshRewardItemVfxPositions() { }

	// RVA: 0x18F99CC Offset: 0x18F99CC VA: 0x18F99CC
	private void ClearRewardItemVfx() { }

	// RVA: 0x18FAA70 Offset: 0x18FAA70 VA: 0x18FAA70
	private List<AwardDesc> GetCurrentAwardList(ActivityClientInfo info, out bool isClaimed) { }

	// RVA: 0x18FB490 Offset: 0x18FB490 VA: 0x18FB490
	private void OnClickBtnReceive() { }

	// RVA: 0x18FB764 Offset: 0x18FB764 VA: 0x18FB764
	private void RequestDailyTaskReward(ActivityClientInfo info, ActivityMultiCdtValueInfo multiCdtValueInfo) { }

	// RVA: 0x18FB910 Offset: 0x18FB910 VA: 0x18FB910
	private uint GetDailyTaskEvoGunRewardId(ActivityClientInfo info) { }

	// RVA: 0x18FBA70 Offset: 0x18FBA70 VA: 0x18FBA70
	private void OnClickGotoBtn() { }

	// RVA: 0x18FBD28 Offset: 0x18FBD28 VA: 0x18FBD28 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x18FBE58 Offset: 0x18FBE58 VA: 0x18FBE58 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x18FBF08 Offset: 0x18FBF08 VA: 0x18FBF08
	public void .ctor() { }

	// RVA: 0x18FC014 Offset: 0x18FC014 VA: 0x18FC014
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x18FC01C Offset: 0x18FC01C VA: 0x18FC01C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 15250
{

	// Fields
	public UITenth_Special_Sys_DailyTaskController <>4__this; // 0x10
	public uint evoGunId; // 0x18

	// Methods

	// RVA: 0x18FB908 Offset: 0x18FB908 VA: 0x18FB908
	public void .ctor() { }

	// RVA: 0x18FC024 Offset: 0x18FC024 VA: 0x18FC024
	internal void <RequestDailyTaskReward>b__0() { }
}
