// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPOIMissionInfoController : UIHudPOIMissionInfoBaseController // TypeDefIndex: 18132
{

	// Fields
	private UIHudPOIMissionInfoView m_View; // 0xD0
	private bool m_RequestAcceptMission; // 0xD8
	private uint m_DelayHideID; // 0xDC

	// Properties
	protected override UILabel MissionLabel { get; }
	protected override GameObject Available { get; }
	protected override GameObject Unavailable { get; }
	protected override UILabel UnavailableLabel { get; }
	protected override UIButton BtnAccept { get; }
	protected override GameObject Countdown { get; }
	protected override UILabel TimeLabel { get; }
	protected override GameObject ProgressTag { get; }
	protected override UILabel ProgressLabel { get; }

	// Methods

	// RVA: 0x264DF70 Offset: 0x264DF70 VA: 0x264DF70 Slot: 56
	protected override UILabel get_MissionLabel() { }

	// RVA: 0x264DFD8 Offset: 0x264DFD8 VA: 0x264DFD8 Slot: 57
	protected override GameObject get_Available() { }

	// RVA: 0x264E040 Offset: 0x264E040 VA: 0x264E040 Slot: 58
	protected override GameObject get_Unavailable() { }

	// RVA: 0x264E0A8 Offset: 0x264E0A8 VA: 0x264E0A8 Slot: 59
	protected override UILabel get_UnavailableLabel() { }

	// RVA: 0x264E110 Offset: 0x264E110 VA: 0x264E110 Slot: 60
	protected override UIButton get_BtnAccept() { }

	// RVA: 0x264E178 Offset: 0x264E178 VA: 0x264E178 Slot: 61
	protected override GameObject get_Countdown() { }

	// RVA: 0x264E1E0 Offset: 0x264E1E0 VA: 0x264E1E0 Slot: 62
	protected override UILabel get_TimeLabel() { }

	// RVA: 0x264E248 Offset: 0x264E248 VA: 0x264E248 Slot: 63
	protected override GameObject get_ProgressTag() { }

	// RVA: 0x264E2A8 Offset: 0x264E2A8 VA: 0x264E2A8 Slot: 64
	protected override UILabel get_ProgressLabel() { }

	// RVA: 0x264E308 Offset: 0x264E308 VA: 0x264E308
	public static ResourceID GetResourceID() { }

	// RVA: 0x264E3B4 Offset: 0x264E3B4 VA: 0x264E3B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x264E640 Offset: 0x264E640 VA: 0x264E640
	private void OnBtnCloseClick() { }

	// RVA: 0x264E8E8 Offset: 0x264E8E8 VA: 0x264E8E8 Slot: 68
	protected override void OnBtnAcceptClick() { }

	// RVA: 0x264E9A8 Offset: 0x264E9A8 VA: 0x264E9A8 Slot: 65
	protected override void OnPOIMissionOwnerChanged() { }

	// RVA: 0x264EAEC Offset: 0x264EAEC VA: 0x264EAEC Slot: 67
	public override void SetData() { }

	// RVA: 0x264E6A0 Offset: 0x264E6A0 VA: 0x264E6A0
	private void DelayHide() { }

	// RVA: 0x264ECC0 Offset: 0x264ECC0 VA: 0x264ECC0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x264EDC0 Offset: 0x264EDC0 VA: 0x264EDC0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x264EE48 Offset: 0x264EE48 VA: 0x264EE48
	private void <DelayHide>b__27_0() { }

	// RVA: 0x264EE80 Offset: 0x264EE80 VA: 0x264EE80
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x264EE84 Offset: 0x264EE84 VA: 0x264EE84
	public void <>iFixBaseProxy_OnBtnAcceptClick() { }

	// RVA: 0x264EEFC Offset: 0x264EEFC VA: 0x264EEFC
	public void <>iFixBaseProxy_OnPOIMissionOwnerChanged() { }

	// RVA: 0x264EF60 Offset: 0x264EF60 VA: 0x264EF60
	public void <>iFixBaseProxy_SetData() { }

	// RVA: 0x264EF64 Offset: 0x264EF64 VA: 0x264EF64
	public void <>iFixBaseProxy_OnUIDestory() { }
}
