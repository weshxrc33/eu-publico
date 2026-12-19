// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTKWeaponInfoController : UIBaseController // TypeDefIndex: 22145
{

	// Fields
	private UIHudTKWeaponInfoView m_View; // 0xB0
	private LLKBKJNHFAO m_LastWeaponInHand; // 0xB8
	private bool m_weaponChanged; // 0xC0
	private StringBuilder m_Sb; // 0xC8
	private int m_GenStartTime; // 0xD0
	private int m_GenEndTime; // 0xD4

	// Methods

	// RVA: 0x395C064 Offset: 0x395C064 VA: 0x395C064
	public static ResourceID GetResourceID() { }

	// RVA: 0x395C110 Offset: 0x395C110 VA: 0x395C110 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x395C6AC Offset: 0x395C6AC VA: 0x395C6AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x395C9D0 Offset: 0x395C9D0 VA: 0x395C9D0
	private void Update() { }

	// RVA: 0x395D2C0 Offset: 0x395D2C0 VA: 0x395D2C0
	private void OnLastWeaponInit(PlayerNetwork ctx) { }

	// RVA: 0x395D460 Offset: 0x395D460 VA: 0x395D460
	private void OnInventoryItemChanged() { }

	// RVA: 0x395D574 Offset: 0x395D574 VA: 0x395D574
	private void OnThrowKnifePhaseChanged(uint id) { }

	// RVA: 0x395D020 Offset: 0x395D020 VA: 0x395D020
	private void SetProgressBarAndCntUI(bool equipThrowKnife, int cnt) { }

	// RVA: 0x395D5E4 Offset: 0x395D5E4 VA: 0x395D5E4
	private void OnShowKnifeAutoGenTutorial() { }

	// RVA: 0x395D7C4 Offset: 0x395D7C4 VA: 0x395D7C4
	private void OnObserverInfoListVisibleChanged(bool flag) { }

	// RVA: 0x395D92C Offset: 0x395D92C VA: 0x395D92C
	private void OnAdminAbusePanelVisibleChanged(bool visible) { }

	// RVA: 0x395D894 Offset: 0x395D894 VA: 0x395D894
	private void RefreshObserverInfoListVisibility(bool visible) { }

	// RVA: 0x395D9FC Offset: 0x395D9FC VA: 0x395D9FC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x395DA84 Offset: 0x395DA84 VA: 0x395DA84
	private void <OnUIInit>b__7_0() { }

	// RVA: 0x395DB24 Offset: 0x395DB24 VA: 0x395DB24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x395DB2C Offset: 0x395DB2C VA: 0x395DB2C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
