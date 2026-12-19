// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCFoldWingRepItem // TypeDefIndex: 13980
{

	// Fields
	public const int PROP_ID_MINFLYHEIGHT = -205000;
	public const int PROP_ID_MINENDHEIGHT = -205001;
	public const int PROP_ID_FLYSPEEDHORIZONTAL = -205002;
	public const int PROP_ID_FLYSPEEDVERTICAL = -205003;
	public const int PROP_ID_FALLSPEED = -205004;
	public const int PROP_ID_TURNSPEED = -205005;
	public const int PROP_ID_FLYMAXHEIGHT = -205006;
	public const int PROP_ID_OVERHEIGHTFALLSPEED = -205007;
	public const int PROP_ID_ACCELERATEDSPEED = -205008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnMinFlyHeightChangeEvent; // 0x18
	public Action<float> OnMinEndHeightChangeEvent; // 0x20
	public Action<float> OnFlySpeedHorizontalChangeEvent; // 0x28
	public Action<float> OnFlySpeedVerticalChangeEvent; // 0x30
	public Action<float> OnFallSpeedChangeEvent; // 0x38
	public Action<float> OnTurnSpeedChangeEvent; // 0x40
	public Action<float> OnFlyMaxHeightChangeEvent; // 0x48
	public Action<float> OnOverheightFallSpeedChangeEvent; // 0x50
	public Action<float> OnAcceleratedSpeedChangeEvent; // 0x58
	[CompilerGenerated]
	private float <MinFlyHeight>k__BackingField; // 0x60
	[CompilerGenerated]
	private float <MinEndHeight>k__BackingField; // 0x64
	[CompilerGenerated]
	private float <FlySpeedHorizontal>k__BackingField; // 0x68
	[CompilerGenerated]
	private float <FlySpeedVertical>k__BackingField; // 0x6C
	[CompilerGenerated]
	private float <FallSpeed>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <TurnSpeed>k__BackingField; // 0x74
	[CompilerGenerated]
	private float <FlyMaxHeight>k__BackingField; // 0x78
	[CompilerGenerated]
	private float <OverheightFallSpeed>k__BackingField; // 0x7C
	[CompilerGenerated]
	private float <AcceleratedSpeed>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x88

	// Properties
	public float MinFlyHeight { get; set; }
	public float MinEndHeight { get; set; }
	public float FlySpeedHorizontal { get; set; }
	public float FlySpeedVertical { get; set; }
	public float FallSpeed { get; set; }
	public float TurnSpeed { get; set; }
	public float FlyMaxHeight { get; set; }
	public float OverheightFallSpeed { get; set; }
	public float AcceleratedSpeed { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCD61C Offset: 0x6FCD61C VA: 0x6FCD61C
	public float get_MinFlyHeight() { }

	[CompilerGenerated]
	// RVA: 0x6FCD624 Offset: 0x6FCD624 VA: 0x6FCD624
	private void set_MinFlyHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCD62C Offset: 0x6FCD62C VA: 0x6FCD62C
	public float get_MinEndHeight() { }

	[CompilerGenerated]
	// RVA: 0x6FCD634 Offset: 0x6FCD634 VA: 0x6FCD634
	private void set_MinEndHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCD63C Offset: 0x6FCD63C VA: 0x6FCD63C
	public float get_FlySpeedHorizontal() { }

	[CompilerGenerated]
	// RVA: 0x6FCD644 Offset: 0x6FCD644 VA: 0x6FCD644
	private void set_FlySpeedHorizontal(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCD64C Offset: 0x6FCD64C VA: 0x6FCD64C
	public float get_FlySpeedVertical() { }

	[CompilerGenerated]
	// RVA: 0x6FCD654 Offset: 0x6FCD654 VA: 0x6FCD654
	private void set_FlySpeedVertical(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCD65C Offset: 0x6FCD65C VA: 0x6FCD65C
	public float get_FallSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6FCD664 Offset: 0x6FCD664 VA: 0x6FCD664
	private void set_FallSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCD66C Offset: 0x6FCD66C VA: 0x6FCD66C
	public float get_TurnSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6FCD674 Offset: 0x6FCD674 VA: 0x6FCD674
	private void set_TurnSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCD67C Offset: 0x6FCD67C VA: 0x6FCD67C
	public float get_FlyMaxHeight() { }

	[CompilerGenerated]
	// RVA: 0x6FCD684 Offset: 0x6FCD684 VA: 0x6FCD684
	private void set_FlyMaxHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCD68C Offset: 0x6FCD68C VA: 0x6FCD68C
	public float get_OverheightFallSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6FCD694 Offset: 0x6FCD694 VA: 0x6FCD694
	private void set_OverheightFallSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCD69C Offset: 0x6FCD69C VA: 0x6FCD69C
	public float get_AcceleratedSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6FCD6A4 Offset: 0x6FCD6A4 VA: 0x6FCD6A4
	private void set_AcceleratedSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCD6AC Offset: 0x6FCD6AC VA: 0x6FCD6AC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCD6B4 Offset: 0x6FCD6B4 VA: 0x6FCD6B4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCD6BC Offset: 0x6FCD6BC VA: 0x6FCD6BC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCD948 Offset: 0x6FCD948 VA: 0x6FCD948
	public void OnDestroy() { }

	// RVA: 0x6FCDAC0 Offset: 0x6FCDAC0 VA: 0x6FCDAC0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
