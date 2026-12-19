// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITenth_Special_Sys_MissionItemController : UIBaseController // TypeDefIndex: 15265
{

	// Fields
	private UITenth_Special_Sys_MissionItemView m_View; // 0xB0
	private List<UIStandardItemMiniController> m_ListRewardItemCtrl; // 0xB8
	private ClientActivityDesc m_ActivityDesc; // 0xC0
	private EActivity.State m_ActivityState; // 0xC8
	private UIModelTenth_Special_Sys m_Model; // 0xD0
	private UIModelActivity m_ModelActivity; // 0xD8
	private uint m_ClaimRewardActivityId; // 0xE0
	private Vector3 m_ClaimRewardClickWorldPosition; // 0xE4
	private float m_NextClaimClickTime; // 0xF0
	private GameObject m_FlashEffect; // 0xF8
	private uint m_FlashVfxDelayKey; // 0x100
	private const float FlashVfxDuration = 1.5;
	private const float ClaimClickCooldown = 1.5;
	private const int MaxTaskNum = 3;

	// Methods

	// RVA: 0x1909B64 Offset: 0x1909B64 VA: 0x1909B64
	public static ResourceID GetResourceID() { }

	// RVA: 0x1909C10 Offset: 0x1909C10 VA: 0x1909C10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x190A034 Offset: 0x190A034 VA: 0x190A034 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x190A268 Offset: 0x190A268 VA: 0x190A268
	public void PlayFlashVfx() { }

	// RVA: 0x190A154 Offset: 0x190A154 VA: 0x190A154
	private void StopFlashVfx() { }

	// RVA: 0x190A608 Offset: 0x190A608 VA: 0x190A608
	public void SetViewData(ClientActivityDesc desc) { }

	// RVA: 0x190ABFC Offset: 0x190ABFC VA: 0x190ABFC
	public uint GetActivityId() { }

	// RVA: 0x190A6CC Offset: 0x190A6CC VA: 0x190A6CC
	public void RefreshView() { }

	// RVA: 0x190B8D8 Offset: 0x190B8D8 VA: 0x190B8D8
	private void RefreshProcess(ActivityClientInfo info) { }

	// RVA: 0x190B310 Offset: 0x190B310 VA: 0x190B310
	private void RepositionBtnGroup() { }

	// RVA: 0x190B520 Offset: 0x190B520 VA: 0x190B520
	private void RefreshClaimableTimes(ActivityClientInfo info, bool canClaimReward) { }

	// RVA: 0x190B388 Offset: 0x190B388 VA: 0x190B388
	private EActivity.State GetActivityState(ActivityClientInfo info) { }

	// RVA: 0x190AC6C Offset: 0x190AC6C VA: 0x190AC6C
	private void RefreshAward(ActivityClientInfo info) { }

	// RVA: 0x190BB68 Offset: 0x190BB68 VA: 0x190BB68
	private List<AwardDesc> GetCurrentAwardList(ActivityClientInfo info, out bool isClaimed) { }

	// RVA: 0x190BDC4 Offset: 0x190BDC4 VA: 0x190BDC4
	private void OnClickBtnReceive() { }

	// RVA: 0x190C1C0 Offset: 0x190C1C0 VA: 0x190C1C0
	private void OnActivenessRewardPopupClosed(UiActivenessProcessingContext context) { }

	// RVA: 0x190C240 Offset: 0x190C240 VA: 0x190C240
	private void OnRewardPopupClosed(uint activityId) { }

	// RVA: 0x190C3DC Offset: 0x190C3DC VA: 0x190C3DC
	private void OnClickGotoBtn() { }

	// RVA: 0x190C6E4 Offset: 0x190C6E4 VA: 0x190C6E4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x190C76C Offset: 0x190C76C VA: 0x190C76C
	private void <PlayFlashVfx>b__17_0() { }

	// RVA: 0x190C808 Offset: 0x190C808 VA: 0x190C808
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x190C810 Offset: 0x190C810 VA: 0x190C810
	public void <>iFixBaseProxy_OnUIDestory() { }
}
