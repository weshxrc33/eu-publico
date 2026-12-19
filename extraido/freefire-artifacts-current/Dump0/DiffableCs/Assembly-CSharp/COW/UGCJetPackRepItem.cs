// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCJetPackRepItem // TypeDefIndex: 14026
{

	// Fields
	public const int PROP_ID_MAXENERGY = -199000;
	public const int PROP_ID_BASEENERGYCOST = -199001;
	public const int PROP_ID_UPCHANGEENERGYCOST = -199002;
	public const int PROP_ID_DASHENERGYCOST = -199003;
	public const int PROP_ID_RUSHENERGYCOST = -199004;
	public const int PROP_ID_BASEHSPEED = -199005;
	public const int PROP_ID_DASHHSPEED = -199006;
	public const int PROP_ID_BASEVSPEED = -199007;
	public const int PROP_ID_RUSHVSPEED = -199008;
	public const int PROP_ID_DISTANCETOREADY = -199009;
	public const int PROP_ID_FALLINGDAMAGESCALE = -199010;
	public const int PROP_ID_CURENERGY = -199011;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnMaxEnergyChangeEvent; // 0x18
	public Action<float> OnBaseHSpeedChangeEvent; // 0x20
	public Action<float> OnDashHSpeedChangeEvent; // 0x28
	public Action<float> OnBaseVSpeedChangeEvent; // 0x30
	public Action<float> OnRushVSpeedChangeEvent; // 0x38
	public Action<float> OnDistanceToReadyChangeEvent; // 0x40
	[CompilerGenerated]
	private int <MaxEnergy>k__BackingField; // 0x48
	[CompilerGenerated]
	private float <BaseHSpeed>k__BackingField; // 0x4C
	[CompilerGenerated]
	private float <DashHSpeed>k__BackingField; // 0x50
	[CompilerGenerated]
	private float <BaseVSpeed>k__BackingField; // 0x54
	[CompilerGenerated]
	private float <RushVSpeed>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <DistanceToReady>k__BackingField; // 0x5C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x60

	// Properties
	public int MaxEnergy { get; set; }
	public float BaseHSpeed { get; set; }
	public float DashHSpeed { get; set; }
	public float BaseVSpeed { get; set; }
	public float RushVSpeed { get; set; }
	public float DistanceToReady { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724FCD0 Offset: 0x724FCD0 VA: 0x724FCD0
	public int get_MaxEnergy() { }

	[CompilerGenerated]
	// RVA: 0x724FCD8 Offset: 0x724FCD8 VA: 0x724FCD8
	private void set_MaxEnergy(int value) { }

	[CompilerGenerated]
	// RVA: 0x724FCE0 Offset: 0x724FCE0 VA: 0x724FCE0
	public float get_BaseHSpeed() { }

	[CompilerGenerated]
	// RVA: 0x724FCE8 Offset: 0x724FCE8 VA: 0x724FCE8
	private void set_BaseHSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x724FCF0 Offset: 0x724FCF0 VA: 0x724FCF0
	public float get_DashHSpeed() { }

	[CompilerGenerated]
	// RVA: 0x724FCF8 Offset: 0x724FCF8 VA: 0x724FCF8
	private void set_DashHSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x724FD00 Offset: 0x724FD00 VA: 0x724FD00
	public float get_BaseVSpeed() { }

	[CompilerGenerated]
	// RVA: 0x724FD08 Offset: 0x724FD08 VA: 0x724FD08
	private void set_BaseVSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x724FD10 Offset: 0x724FD10 VA: 0x724FD10
	public float get_RushVSpeed() { }

	[CompilerGenerated]
	// RVA: 0x724FD18 Offset: 0x724FD18 VA: 0x724FD18
	private void set_RushVSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x724FD20 Offset: 0x724FD20 VA: 0x724FD20
	public float get_DistanceToReady() { }

	[CompilerGenerated]
	// RVA: 0x724FD28 Offset: 0x724FD28 VA: 0x724FD28
	private void set_DistanceToReady(float value) { }

	[CompilerGenerated]
	// RVA: 0x724FD30 Offset: 0x724FD30 VA: 0x724FD30
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724FD38 Offset: 0x724FD38 VA: 0x724FD38
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724FD40 Offset: 0x724FD40 VA: 0x724FD40
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724FF60 Offset: 0x724FF60 VA: 0x724FF60
	public void OnDestroy() { }

	// RVA: 0x72500A8 Offset: 0x72500A8 VA: 0x72500A8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
