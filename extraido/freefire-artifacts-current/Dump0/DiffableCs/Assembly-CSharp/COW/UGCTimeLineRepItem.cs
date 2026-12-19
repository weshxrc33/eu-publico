// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTimeLineRepItem // TypeDefIndex: 14135
{

	// Fields
	public const int PROP_ID_ELAPSEDTIME = -440000;
	public const int PROP_ID_RESOURCE = -440001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnElapsedTimeChangeEvent; // 0x18
	public Action<string> OnResourceChangeEvent; // 0x20
	[CompilerGenerated]
	private int <ElapsedTime>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <Resource>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public int ElapsedTime { get; set; }
	public string Resource { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A6E1C Offset: 0x77A6E1C VA: 0x77A6E1C
	public int get_ElapsedTime() { }

	[CompilerGenerated]
	// RVA: 0x77A6E24 Offset: 0x77A6E24 VA: 0x77A6E24
	private void set_ElapsedTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A6E2C Offset: 0x77A6E2C VA: 0x77A6E2C
	public string get_Resource() { }

	[CompilerGenerated]
	// RVA: 0x77A6E34 Offset: 0x77A6E34 VA: 0x77A6E34
	private void set_Resource(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A6E3C Offset: 0x77A6E3C VA: 0x77A6E3C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A6E44 Offset: 0x77A6E44 VA: 0x77A6E44
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A6E4C Offset: 0x77A6E4C VA: 0x77A6E4C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A6FF8 Offset: 0x77A6FF8 VA: 0x77A6FF8
	public void OnDestroy() { }

	// RVA: 0x77A7100 Offset: 0x77A7100 VA: 0x77A7100
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
