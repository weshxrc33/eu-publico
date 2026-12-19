// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSkateboardRepItem // TypeDefIndex: 14112
{

	// Fields
	public const int PROP_ID_SPEED = -206000;
	public const int PROP_ID_ACCELERATE = -206001;
	public const int PROP_ID_BOOSTSPEED = -206002;
	public const int PROP_ID_BOOSTDURATION = -206003;
	public const int PROP_ID_BOOSTCOOLDOWN = -206004;
	public const int PROP_ID_JUMPHEIGHT = -206005;
	public const int PROP_ID_HBJUMPCD = -206006;
	public const int PROP_ID_HBBOOSTINITIAL = -206007;
	public const int PROP_ID_HBBOOSTCDSWITCH = -206008;
	public const int PROP_ID_HOVERBOARDCDMS = -206009;
	public const int PROP_ID_HIGHSPEEDSTEERANGLE = -206010;
	public const int PROP_ID_HIGHSPEEDSTEERANGLEATSPEED = -206011;
	public const int PROP_ID_ISVISIBLE = -206012;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnSpeedChangeEvent; // 0x18
	public Action<float> OnAccelerateChangeEvent; // 0x20
	public Action<float> OnBoostSpeedChangeEvent; // 0x28
	public Action<float> OnBoostDurationChangeEvent; // 0x30
	public Action<float> OnBoostCooldownChangeEvent; // 0x38
	public Action<float> OnJumpHeightChangeEvent; // 0x40
	public Action<float> OnHBJumpCDChangeEvent; // 0x48
	public Action<float> OnHBBoostInitialChangeEvent; // 0x50
	public Action<bool> OnHBBoostCDSwitchChangeEvent; // 0x58
	public Action<float> OnHoverboardCDMsChangeEvent; // 0x60
	public Action<float> OnHighSpeedSteerAngleChangeEvent; // 0x68
	public Action<float> OnHighSpeedSteerAngleAtSpeedChangeEvent; // 0x70
	public Action<bool> OnIsVisibleChangeEvent; // 0x78
	[CompilerGenerated]
	private float <Speed>k__BackingField; // 0x80
	[CompilerGenerated]
	private float <Accelerate>k__BackingField; // 0x84
	[CompilerGenerated]
	private float <BoostSpeed>k__BackingField; // 0x88
	[CompilerGenerated]
	private float <BoostDuration>k__BackingField; // 0x8C
	[CompilerGenerated]
	private float <BoostCooldown>k__BackingField; // 0x90
	[CompilerGenerated]
	private float <JumpHeight>k__BackingField; // 0x94
	[CompilerGenerated]
	private float <HBJumpCD>k__BackingField; // 0x98
	[CompilerGenerated]
	private float <HBBoostInitial>k__BackingField; // 0x9C
	[CompilerGenerated]
	private bool <HBBoostCDSwitch>k__BackingField; // 0xA0
	[CompilerGenerated]
	private float <HoverboardCDMs>k__BackingField; // 0xA4
	[CompilerGenerated]
	private float <HighSpeedSteerAngle>k__BackingField; // 0xA8
	[CompilerGenerated]
	private float <HighSpeedSteerAngleAtSpeed>k__BackingField; // 0xAC
	[CompilerGenerated]
	private bool <IsVisible>k__BackingField; // 0xB0
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xB8

	// Properties
	public float Speed { get; set; }
	public float Accelerate { get; set; }
	public float BoostSpeed { get; set; }
	public float BoostDuration { get; set; }
	public float BoostCooldown { get; set; }
	public float JumpHeight { get; set; }
	public float HBJumpCD { get; set; }
	public float HBBoostInitial { get; set; }
	public bool HBBoostCDSwitch { get; set; }
	public float HoverboardCDMs { get; set; }
	public float HighSpeedSteerAngle { get; set; }
	public float HighSpeedSteerAngleAtSpeed { get; set; }
	public bool IsVisible { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779D450 Offset: 0x779D450 VA: 0x779D450
	public float get_Speed() { }

	[CompilerGenerated]
	// RVA: 0x779D458 Offset: 0x779D458 VA: 0x779D458
	private void set_Speed(float value) { }

	[CompilerGenerated]
	// RVA: 0x779D460 Offset: 0x779D460 VA: 0x779D460
	public float get_Accelerate() { }

	[CompilerGenerated]
	// RVA: 0x779D468 Offset: 0x779D468 VA: 0x779D468
	private void set_Accelerate(float value) { }

	[CompilerGenerated]
	// RVA: 0x779D470 Offset: 0x779D470 VA: 0x779D470
	public float get_BoostSpeed() { }

	[CompilerGenerated]
	// RVA: 0x779D478 Offset: 0x779D478 VA: 0x779D478
	private void set_BoostSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x779D480 Offset: 0x779D480 VA: 0x779D480
	public float get_BoostDuration() { }

	[CompilerGenerated]
	// RVA: 0x779D488 Offset: 0x779D488 VA: 0x779D488
	private void set_BoostDuration(float value) { }

	[CompilerGenerated]
	// RVA: 0x779D490 Offset: 0x779D490 VA: 0x779D490
	public float get_BoostCooldown() { }

	[CompilerGenerated]
	// RVA: 0x779D498 Offset: 0x779D498 VA: 0x779D498
	private void set_BoostCooldown(float value) { }

	[CompilerGenerated]
	// RVA: 0x779D4A0 Offset: 0x779D4A0 VA: 0x779D4A0
	public float get_JumpHeight() { }

	[CompilerGenerated]
	// RVA: 0x779D4A8 Offset: 0x779D4A8 VA: 0x779D4A8
	private void set_JumpHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x779D4B0 Offset: 0x779D4B0 VA: 0x779D4B0
	public float get_HBJumpCD() { }

	[CompilerGenerated]
	// RVA: 0x779D4B8 Offset: 0x779D4B8 VA: 0x779D4B8
	private void set_HBJumpCD(float value) { }

	[CompilerGenerated]
	// RVA: 0x779D4C0 Offset: 0x779D4C0 VA: 0x779D4C0
	public float get_HBBoostInitial() { }

	[CompilerGenerated]
	// RVA: 0x779D4C8 Offset: 0x779D4C8 VA: 0x779D4C8
	private void set_HBBoostInitial(float value) { }

	[CompilerGenerated]
	// RVA: 0x779D4D0 Offset: 0x779D4D0 VA: 0x779D4D0
	public bool get_HBBoostCDSwitch() { }

	[CompilerGenerated]
	// RVA: 0x779D4D8 Offset: 0x779D4D8 VA: 0x779D4D8
	private void set_HBBoostCDSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779D4E0 Offset: 0x779D4E0 VA: 0x779D4E0
	public float get_HoverboardCDMs() { }

	[CompilerGenerated]
	// RVA: 0x779D4E8 Offset: 0x779D4E8 VA: 0x779D4E8
	private void set_HoverboardCDMs(float value) { }

	[CompilerGenerated]
	// RVA: 0x779D4F0 Offset: 0x779D4F0 VA: 0x779D4F0
	public float get_HighSpeedSteerAngle() { }

	[CompilerGenerated]
	// RVA: 0x779D4F8 Offset: 0x779D4F8 VA: 0x779D4F8
	private void set_HighSpeedSteerAngle(float value) { }

	[CompilerGenerated]
	// RVA: 0x779D500 Offset: 0x779D500 VA: 0x779D500
	public float get_HighSpeedSteerAngleAtSpeed() { }

	[CompilerGenerated]
	// RVA: 0x779D508 Offset: 0x779D508 VA: 0x779D508
	private void set_HighSpeedSteerAngleAtSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x779D510 Offset: 0x779D510 VA: 0x779D510
	public bool get_IsVisible() { }

	[CompilerGenerated]
	// RVA: 0x779D518 Offset: 0x779D518 VA: 0x779D518
	private void set_IsVisible(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779D520 Offset: 0x779D520 VA: 0x779D520
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779D528 Offset: 0x779D528 VA: 0x779D528
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779D530 Offset: 0x779D530 VA: 0x779D530
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779D84C Offset: 0x779D84C VA: 0x779D84C
	public void OnDestroy() { }

	// RVA: 0x779DA04 Offset: 0x779DA04 VA: 0x779DA04
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
