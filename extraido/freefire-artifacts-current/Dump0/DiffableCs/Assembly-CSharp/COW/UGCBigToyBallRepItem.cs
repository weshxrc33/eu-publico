// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBigToyBallRepItem // TypeDefIndex: 13938
{

	// Fields
	public const int PROP_ID_VELOCITYXZ = -62000;
	public const int PROP_ID_VELOCITYY = -62001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnVelocityXZChangeEvent; // 0x18
	public Action<int> OnVelocityYChangeEvent; // 0x20
	[CompilerGenerated]
	private int <VelocityXZ>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <VelocityY>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public int VelocityXZ { get; set; }
	public int VelocityY { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAF19C Offset: 0x6EAF19C VA: 0x6EAF19C
	public int get_VelocityXZ() { }

	[CompilerGenerated]
	// RVA: 0x6EAF1A4 Offset: 0x6EAF1A4 VA: 0x6EAF1A4
	private void set_VelocityXZ(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAF1AC Offset: 0x6EAF1AC VA: 0x6EAF1AC
	public int get_VelocityY() { }

	[CompilerGenerated]
	// RVA: 0x6EAF1B4 Offset: 0x6EAF1B4 VA: 0x6EAF1B4
	private void set_VelocityY(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAF1BC Offset: 0x6EAF1BC VA: 0x6EAF1BC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAF1C4 Offset: 0x6EAF1C4 VA: 0x6EAF1C4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAF1CC Offset: 0x6EAF1CC VA: 0x6EAF1CC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAF350 Offset: 0x6EAF350 VA: 0x6EAF350
	public void OnDestroy() { }

	// RVA: 0x6EAF458 Offset: 0x6EAF458 VA: 0x6EAF458
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
