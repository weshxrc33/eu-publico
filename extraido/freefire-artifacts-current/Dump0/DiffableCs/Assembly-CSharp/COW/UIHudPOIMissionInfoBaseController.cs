// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal abstract class UIHudPOIMissionInfoBaseController : UIBaseController // TypeDefIndex: 18131
{

	// Fields
	protected uint m_POIMissionId; // 0xAC
	protected LevelObjectPOIMission m_POIMission; // 0xB0
	protected BPMEDHJEECE m_Module; // 0xB8
	protected MutableString m_CountStr; // 0xC0
	protected UITimeLabelHelper m_StartTimer; // 0xC8

	// Properties
	protected abstract UILabel MissionLabel { get; }
	protected abstract GameObject Available { get; }
	protected abstract GameObject Unavailable { get; }
	protected abstract UILabel UnavailableLabel { get; }
	protected abstract UIButton BtnAccept { get; }
	protected abstract GameObject Countdown { get; }
	protected abstract UILabel TimeLabel { get; }
	protected abstract GameObject ProgressTag { get; }
	protected abstract UILabel ProgressLabel { get; }

	// Methods

	//  Slot: 56
	protected abstract UILabel get_MissionLabel();

	//  Slot: 57
	protected abstract GameObject get_Available();

	//  Slot: 58
	protected abstract GameObject get_Unavailable();

	//  Slot: 59
	protected abstract UILabel get_UnavailableLabel();

	//  Slot: 60
	protected abstract UIButton get_BtnAccept();

	//  Slot: 61
	protected abstract GameObject get_Countdown();

	//  Slot: 62
	protected abstract UILabel get_TimeLabel();

	//  Slot: 63
	protected abstract GameObject get_ProgressTag();

	//  Slot: 64
	protected abstract UILabel get_ProgressLabel();

	// RVA: 0x264CFCC Offset: 0x264CFCC VA: 0x264CFCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x264D930 Offset: 0x264D930 VA: 0x264D930 Slot: 65
	protected virtual void OnPOIMissionOwnerChanged() { }

	// RVA: 0x264DD88 Offset: 0x264DD88 VA: 0x264DD88 Slot: 66
	protected virtual void OnPOIMissionStateChanged(uint poimissionId) { }

	// RVA: 0x264D218 Offset: 0x264D218 VA: 0x264D218 Slot: 67
	public virtual void SetData() { }

	// RVA: 0x264DDF4 Offset: 0x264DDF4 VA: 0x264DDF4
	private void OnTimerFinish() { }

	// RVA: 0x264D994 Offset: 0x264D994 VA: 0x264D994
	protected void RefreshAvailableState(LevelObjectPOIMission poimission, BPMEDHJEECE module) { }

	// RVA: 0x264DE7C Offset: 0x264DE7C VA: 0x264DE7C Slot: 68
	protected virtual void OnBtnAcceptClick() { }

	// RVA: 0x264DEF4 Offset: 0x264DEF4 VA: 0x264DEF4
	private void Update() { }

	// RVA: 0x264D8A0 Offset: 0x264D8A0 VA: 0x264D8A0
	protected void .ctor() { }

	// RVA: 0x264DF68 Offset: 0x264DF68 VA: 0x264DF68
	public void <>iFixBaseProxy_OnUIInit() { }
}
