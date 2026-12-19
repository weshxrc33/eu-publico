// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIVeteranV3SignRewardController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23986
{

	// Fields
	private UIVeteranV3SignRewardView m_View; // 0xF0
	private UIModelVeteran m_ModelVeteran; // 0xF8
	private List<VeteranRewardItem> m_DailyRewardList; // 0x100
	private readonly List<UIVeteranV3SignRewardItemController> m_DailyRewardItemCtrlList; // 0x108
	private bool m_ClaimRewardUrgent; // 0x110

	// Methods

	// RVA: 0x421994C Offset: 0x421994C VA: 0x421994C
	public static ResourceID GetResourceID() { }

	// RVA: 0x42199F8 Offset: 0x42199F8 VA: 0x42199F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4219DA4 Offset: 0x4219DA4 VA: 0x4219DA4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4219E08 Offset: 0x4219E08 VA: 0x4219E08
	private void OnBtnCloseClick() { }

	// RVA: 0x4219E74 Offset: 0x4219E74 VA: 0x4219E74
	public void ClaimTodayRewards() { }

	// RVA: 0x4219F14 Offset: 0x4219F14 VA: 0x4219F14
	private void LoadStaticContent() { }

	// RVA: 0x421A13C Offset: 0x421A13C VA: 0x421A13C
	private void RefreshDynamicContent() { }

	// RVA: 0x4219CA0 Offset: 0x4219CA0 VA: 0x4219CA0
	private void RefreshView() { }

	// RVA: 0x4210C70 Offset: 0x4210C70 VA: 0x4210C70
	public void SetUrgent() { }

	// RVA: 0x421A378 Offset: 0x421A378 VA: 0x421A378 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x421A444 Offset: 0x421A444 VA: 0x421A444 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x421A4D0 Offset: 0x421A4D0 VA: 0x421A4D0
	public void .ctor() { }

	// RVA: 0x421A55C Offset: 0x421A55C VA: 0x421A55C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x421A564 Offset: 0x421A564 VA: 0x421A564
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
