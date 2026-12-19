// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudEscortVehicleProgressController : UIBaseController // TypeDefIndex: 21359
{

	// Fields
	private UIHudEscortVehicleProgressView m_View; // 0xB0
	private HONKKOMAFHP mGame; // 0xB8
	private UIHudEscortVehicleProgressController.MileStoneInfo[] m_MileStoneInfos; // 0xC0
	private const int TOTAL_MILESTONE_COUNT = 4;
	private const float TOTAL_PROGRESS_BAR_LENGHTH = 331.75;
	private Color FLAG_FINISH_COLOR; // 0xC8
	private Color FLAG_UNFINISH_COLOR; // 0xD8
	private uint m_DelayCallID; // 0xE8

	// Methods

	// RVA: 0x34F863C Offset: 0x34F863C VA: 0x34F863C
	public static ResourceID GetResourceID() { }

	// RVA: 0x34F86E8 Offset: 0x34F86E8 VA: 0x34F86E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34F92BC Offset: 0x34F92BC VA: 0x34F92BC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34F9630 Offset: 0x34F9630 VA: 0x34F9630
	private void OnCurrentMileStoneChanged() { }

	// RVA: 0x34F8F00 Offset: 0x34F8F00 VA: 0x34F8F00
	private void UpdateMileStoneUI() { }

	// RVA: 0x34F9690 Offset: 0x34F9690 VA: 0x34F9690
	private void OnNewPhaseEnter(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x34F9A10 Offset: 0x34F9A10 VA: 0x34F9A10
	private void OnVehiclePositionChanged(float progress) { }

	// RVA: 0x34F9BE4 Offset: 0x34F9BE4 VA: 0x34F9BE4
	private void OnEffectiveAttackerChanged() { }

	// RVA: 0x34F9214 Offset: 0x34F9214 VA: 0x34F9214
	private void RefreshEffectiveAttacker() { }

	// RVA: 0x34F9C44 Offset: 0x34F9C44 VA: 0x34F9C44
	private void OnEffectiveDefenderChanged() { }

	// RVA: 0x34F916C Offset: 0x34F916C VA: 0x34F916C
	private void RefreshEffectiveDefender() { }

	// RVA: 0x34F9CA4 Offset: 0x34F9CA4 VA: 0x34F9CA4
	private void OnEquipmentConfirmed() { }

	// RVA: 0x34F9F40 Offset: 0x34F9F40 VA: 0x34F9F40
	protected void WaitAndHide() { }

	// RVA: 0x34F9FB8 Offset: 0x34F9FB8 VA: 0x34F9FB8
	public void .ctor() { }

	// RVA: 0x34FA060 Offset: 0x34FA060 VA: 0x34FA060
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34FA068 Offset: 0x34FA068 VA: 0x34FA068
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MileStoneInfo // TypeDefIndex: 21358
{

	// Fields
	public UISprite ProgressBar; // 0x10
	public UISprite FlagIcon; // 0x18

	// Methods

	// RVA: 0x34F8EB0 Offset: 0x34F8EB0 VA: 0x34F8EB0
	public void .ctor(UISprite progressBar, UISprite flag) { }
}
