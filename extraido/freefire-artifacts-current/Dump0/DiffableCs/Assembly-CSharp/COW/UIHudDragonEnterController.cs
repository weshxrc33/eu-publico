// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudDragonEnterController : UIBaseController // TypeDefIndex: 18440
{

	// Fields
	private UIHudDragonEnterView m_View; // 0xB0
	private UILabel m_TimeLabel; // 0xB8
	private bool m_HasSendStillChallengeMsg; // 0xC0
	private bool m_CanSkipChallenge; // 0xC1
	private int m_CurTxtNum; // 0xC4
	private float m_CloseTime; // 0xC8
	private UIQuickMatchController m_QuickMatchController; // 0xD0

	// Methods

	// RVA: 0x277F70C Offset: 0x277F70C VA: 0x277F70C
	public static ResourceID GetResourceID() { }

	// RVA: 0x277F7B8 Offset: 0x277F7B8 VA: 0x277F7B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x277FDB4 Offset: 0x277FDB4 VA: 0x277FDB4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x277FEDC Offset: 0x277FEDC VA: 0x277FEDC
	private void OnMatchMakingHide() { }

	// RVA: 0x277FF38 Offset: 0x277FF38 VA: 0x277FF38
	private void OnMatchMakingShow() { }

	// RVA: 0x277FFAC Offset: 0x277FFAC VA: 0x277FFAC
	private void OnDragonSkip() { }

	// RVA: 0x2780084 Offset: 0x2780084 VA: 0x2780084 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x27800E8 Offset: 0x27800E8 VA: 0x27800E8
	private void SetViewData(bool canSkip) { }

	// RVA: 0x2780424 Offset: 0x2780424 VA: 0x2780424
	private void OnBtnStillDragonTaskClick() { }

	// RVA: 0x2780680 Offset: 0x2780680 VA: 0x2780680
	public void ShowPrepareEnterDragonTask(uint duration, bool canSkipTask) { }

	// RVA: 0x2780714 Offset: 0x2780714 VA: 0x2780714
	private void FixedUpdate() { }

	// RVA: 0x2780870 Offset: 0x2780870 VA: 0x2780870
	private void ShowResult() { }

	// RVA: 0x2780A8C Offset: 0x2780A8C VA: 0x2780A8C
	private void HideDragonTask() { }

	// RVA: 0x2780B00 Offset: 0x2780B00 VA: 0x2780B00
	public void .ctor() { }

	// RVA: 0x2780B88 Offset: 0x2780B88 VA: 0x2780B88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2780B90 Offset: 0x2780B90 VA: 0x2780B90
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2780B98 Offset: 0x2780B98 VA: 0x2780B98
	public void <>iFixBaseProxy_OnUIDestory() { }
}
