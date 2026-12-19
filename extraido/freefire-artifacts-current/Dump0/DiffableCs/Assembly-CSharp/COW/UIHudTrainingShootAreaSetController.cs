// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTrainingShootAreaSetController : UIBaseController // TypeDefIndex: 19322
{

	// Fields
	private UIHudTrainingShootAreaSetView m_View; // 0xB0
	private bool m_IsShowConfig; // 0xB8
	private float m_CurHPValue; // 0xBC
	private float m_MinHPValue; // 0xC0
	private float m_HPIntervalValue; // 0xC4
	private int m_ConfigBGHeightDiff; // 0xC8
	private int m_ConfigBGHeight; // 0xCC
	private bool m_ClickPlusOrMinus; // 0xD0
	private bool m_SliderExcuteOnStart; // 0xD1
	private string[] DistanceDescs; // 0xD8

	// Methods

	// RVA: 0x2B52CF0 Offset: 0x2B52CF0 VA: 0x2B52CF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B52D9C Offset: 0x2B52D9C VA: 0x2B52D9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B53CD0 Offset: 0x2B53CD0 VA: 0x2B53CD0
	private void OnCloseAreaSet() { }

	// RVA: 0x2B53D44 Offset: 0x2B53D44 VA: 0x2B53D44
	private void OnGodValueChange() { }

	// RVA: 0x2B53FA0 Offset: 0x2B53FA0 VA: 0x2B53FA0
	private void OnDistanceValueChange() { }

	// RVA: 0x2B54210 Offset: 0x2B54210 VA: 0x2B54210
	private void OnTargetCountValueChange() { }

	// RVA: 0x2B54490 Offset: 0x2B54490 VA: 0x2B54490
	private void OnMoveValueChange() { }

	// RVA: 0x2B5477C Offset: 0x2B5477C VA: 0x2B5477C
	private void OnDamageInfoValueChange() { }

	// RVA: 0x2B53958 Offset: 0x2B53958 VA: 0x2B53958
	private void SetDefaultValue() { }

	// RVA: 0x2B5497C Offset: 0x2B5497C VA: 0x2B5497C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2B54B14 Offset: 0x2B54B14 VA: 0x2B54B14
	private void OnCloseBtnClick() { }

	// RVA: 0x2B54B88 Offset: 0x2B54B88 VA: 0x2B54B88
	private void OnExitTrigger() { }

	// RVA: 0x2B54BFC Offset: 0x2B54BFC VA: 0x2B54BFC
	private void OnLocalPlayerZoneChanged(int zoneType) { }

	// RVA: 0x2B54C78 Offset: 0x2B54C78 VA: 0x2B54C78 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B54DA0 Offset: 0x2B54DA0 VA: 0x2B54DA0
	private void OnBtnSwitchClick() { }

	// RVA: 0x2B54F6C Offset: 0x2B54F6C VA: 0x2B54F6C
	private void RepositionConfig() { }

	// RVA: 0x2B55098 Offset: 0x2B55098 VA: 0x2B55098
	private void OnDetailPressed(GameObject go, bool pressed) { }

	// RVA: 0x2B55134 Offset: 0x2B55134 VA: 0x2B55134
	private void OnClickResetBtn() { }

	// RVA: 0x2B551A4 Offset: 0x2B551A4 VA: 0x2B551A4
	private void ResetHPAromr() { }

	// RVA: 0x2B552CC Offset: 0x2B552CC VA: 0x2B552CC
	private void OnClickPulsBtn() { }

	// RVA: 0x2B55498 Offset: 0x2B55498 VA: 0x2B55498
	private void OnClickMinusBtn() { }

	// RVA: 0x2B55650 Offset: 0x2B55650 VA: 0x2B55650
	private void OnSliderChanged() { }

	// RVA: 0x2B55934 Offset: 0x2B55934 VA: 0x2B55934
	public void .ctor() { }

	// RVA: 0x2B559C8 Offset: 0x2B559C8 VA: 0x2B559C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B559D0 Offset: 0x2B559D0 VA: 0x2B559D0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2B559D8 Offset: 0x2B559D8 VA: 0x2B559D8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
