// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudNameBaseController : UIBaseController // TypeDefIndex: 21707
{

	// Fields
	private FollowCamera m_FollowCamera; // 0xB0
	protected Camera m_FollowCameraComponent; // 0xB8
	protected OUTSCREEN_DIRCTION_TYPE m_dirctionType; // 0xC0
	protected GameObject m_ArrowLeft; // 0xC8
	protected GameObject m_ArrowUp; // 0xD0
	protected GameObject m_ArrowRight; // 0xD8
	protected GameObject m_ArrowDown; // 0xE0
	protected UILabel m_DistanceLabel; // 0xE8
	protected int m_PrevDistance; // 0xF0
	private StringBuilder m_DistanceStr; // 0xF8
	private MutableString m_DistanceMutableStr; // 0x100

	// Properties
	protected Camera FollowTargetCamera { get; }

	// Methods

	// RVA: 0x3726050 Offset: 0x3726050 VA: 0x3726050
	protected Camera get_FollowTargetCamera() { }

	// RVA: 0x3726124 Offset: 0x3726124 VA: 0x3726124 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x37262AC Offset: 0x37262AC VA: 0x37262AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37263C4 Offset: 0x37263C4 VA: 0x37263C4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x37264E4 Offset: 0x37264E4 VA: 0x37264E4 Slot: 56
	protected virtual Vector3 TargetPosition() { }

	// RVA: 0x3726570 Offset: 0x3726570 VA: 0x3726570 Slot: 57
	protected virtual bool NeedAutoScaleByDistance() { }

	// RVA: 0x37265C4 Offset: 0x37265C4 VA: 0x37265C4 Slot: 58
	protected virtual bool NeedKeepInScreen() { }

	// RVA: 0x3726618 Offset: 0x3726618 VA: 0x3726618 Slot: 59
	protected virtual bool NeedUpdatePosition() { }

	// RVA: 0x3726670 Offset: 0x3726670 VA: 0x3726670 Slot: 60
	protected virtual bool NeedShowDistance() { }

	// RVA: 0x37266C4 Offset: 0x37266C4 VA: 0x37266C4 Slot: 61
	protected virtual bool NeedOptDistanceUpdate() { }

	// RVA: 0x3726718 Offset: 0x3726718 VA: 0x3726718 Slot: 62
	protected virtual void OnDistanceChanged(float distance) { }

	// RVA: 0x3726780 Offset: 0x3726780 VA: 0x3726780 Slot: 63
	protected virtual bool NeedShowOutScreenAllow() { }

	// RVA: 0x37267D8 Offset: 0x37267D8 VA: 0x37267D8 Slot: 64
	protected virtual bool KeepShowDownArrow() { }

	// RVA: 0x372682C Offset: 0x372682C VA: 0x372682C Slot: 65
	protected virtual void OnHudOutScreen(OUTSCREEN_DIRCTION_TYPE OutType) { }

	// RVA: 0x37269E0 Offset: 0x37269E0 VA: 0x37269E0 Slot: 66
	protected virtual void LateUpdate() { }

	// RVA: 0x37270C8 Offset: 0x37270C8 VA: 0x37270C8 Slot: 67
	protected virtual void UpdateNamePosition() { }

	// RVA: 0x37279D4 Offset: 0x37279D4 VA: 0x37279D4 Slot: 68
	protected virtual float GetScaleFactorMin() { }

	// RVA: 0x3727A2C Offset: 0x3727A2C VA: 0x3727A2C Slot: 69
	protected virtual float GetScaleFactorDefault() { }

	// RVA: 0x3727A84 Offset: 0x3727A84 VA: 0x3727A84 Slot: 70
	protected virtual float GetScaleFactorAtZeroDistance() { }

	// RVA: 0x3727ADC Offset: 0x3727ADC VA: 0x3727ADC Slot: 71
	protected virtual float GetScaleFactorDeltaChangeByMetre() { }

	// RVA: 0x3726D38 Offset: 0x3726D38 VA: 0x3726D38
	private void SetDistance(int distance) { }

	// RVA: 0x3727B3C Offset: 0x3727B3C VA: 0x3727B3C Slot: 72
	protected virtual void OnDistanceLabelChanged() { }

	// RVA: 0x3727B90 Offset: 0x3727B90 VA: 0x3727B90 Slot: 73
	protected virtual Vector2 GetWidgetBound() { }

	// RVA: 0x3727C18 Offset: 0x3727C18 VA: 0x3727C18 Slot: 74
	protected virtual Vector4 GetWidgetDirOffset() { }

	// RVA: 0x3727CA4 Offset: 0x3727CA4 VA: 0x3727CA4 Slot: 75
	protected virtual Vector3 ExtraScreenGap() { }

	// RVA: 0x3727D30 Offset: 0x3727D30 VA: 0x3727D30 Slot: 76
	protected virtual bool IsVisibleWithZoneType(int zonetype) { }

	// RVA: 0x3727D90 Offset: 0x3727D90 VA: 0x3727D90 Slot: 77
	protected virtual void OnTrainingZoneChanged(int zone_type) { }

	// RVA: 0x3727E84 Offset: 0x3727E84 VA: 0x3727E84
	public void .ctor() { }

	// RVA: 0x3727F0C Offset: 0x3727F0C VA: 0x3727F0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3727F14 Offset: 0x3727F14 VA: 0x3727F14
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3727F1C Offset: 0x3727F1C VA: 0x3727F1C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
