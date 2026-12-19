// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal abstract class UIHudBloodmoon_GP_WolfInfoBaseController : UIBaseController // TypeDefIndex: 21157
{

	// Fields
	private UIHudBloodmoon_GP_WolfInfoBaseController.WolfInfoViewRefs m_ViewRefs; // 0xB0
	private UITimeLabelHelper m_CountDownHelper; // 0xC0

	// Methods

	//  Slot: 56
	protected abstract void BindWolfInfoView();

	// RVA: 0x3415100 Offset: 0x3415100 VA: 0x3415100 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x341420C Offset: 0x341420C VA: 0x341420C
	protected void SetWolfInfoViewRefs(UIHudBloodmoon_GP_WolfInfoBaseController.WolfInfoViewRefs viewRefs) { }

	// RVA: 0x34151E4 Offset: 0x34151E4 VA: 0x34151E4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3415258 Offset: 0x3415258 VA: 0x3415258 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x34152E0 Offset: 0x34152E0 VA: 0x34152E0
	public void SetViewData(int currentKillCount, int targetKillCount) { }

	// RVA: 0x341544C Offset: 0x341544C VA: 0x341544C
	public void SetTaskEndServerTime(float taskEndServerTimeSec) { }

	// RVA: 0x34156FC Offset: 0x34156FC VA: 0x34156FC
	private void Update() { }

	// RVA: 0x3414318 Offset: 0x3414318 VA: 0x3414318
	protected void .ctor() { }

	// RVA: 0x3415770 Offset: 0x3415770 VA: 0x3415770
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3415778 Offset: 0x3415778 VA: 0x3415778
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3415780 Offset: 0x3415780 VA: 0x3415780
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected struct WolfInfoViewRefs // TypeDefIndex: 21156
{

	// Fields
	public UILabel CountDownLabel; // 0x0
	public UILabel WolfKillLabel; // 0x8
}
