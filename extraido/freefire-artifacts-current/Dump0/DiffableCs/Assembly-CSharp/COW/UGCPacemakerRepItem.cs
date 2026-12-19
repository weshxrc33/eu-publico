// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPacemakerRepItem // TypeDefIndex: 14065
{

	// Fields
	public const int PROP_ID_HEALTH = -355000;
	public const int PROP_ID_ENERGY = -355001;
	public const int PROP_ID_PRETIME = -355002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnHealthChangeEvent; // 0x18
	public Action<int> OnEnergyChangeEvent; // 0x20
	public Action<int> OnPretimeChangeEvent; // 0x28
	[CompilerGenerated]
	private int <Health>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <Energy>k__BackingField; // 0x34
	[CompilerGenerated]
	private int <Pretime>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public int Health { get; set; }
	public int Energy { get; set; }
	public int Pretime { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7778284 Offset: 0x7778284 VA: 0x7778284
	public int get_Health() { }

	[CompilerGenerated]
	// RVA: 0x777828C Offset: 0x777828C VA: 0x777828C
	private void set_Health(int value) { }

	[CompilerGenerated]
	// RVA: 0x7778294 Offset: 0x7778294 VA: 0x7778294
	public int get_Energy() { }

	[CompilerGenerated]
	// RVA: 0x777829C Offset: 0x777829C VA: 0x777829C
	private void set_Energy(int value) { }

	[CompilerGenerated]
	// RVA: 0x77782A4 Offset: 0x77782A4 VA: 0x77782A4
	public int get_Pretime() { }

	[CompilerGenerated]
	// RVA: 0x77782AC Offset: 0x77782AC VA: 0x77782AC
	private void set_Pretime(int value) { }

	[CompilerGenerated]
	// RVA: 0x77782B4 Offset: 0x77782B4 VA: 0x77782B4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77782BC Offset: 0x77782BC VA: 0x77782BC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77782C4 Offset: 0x77782C4 VA: 0x77782C4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7778478 Offset: 0x7778478 VA: 0x7778478
	public void OnDestroy() { }

	// RVA: 0x7778590 Offset: 0x7778590 VA: 0x7778590
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
