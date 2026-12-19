// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCFirstAidKitRepItem // TypeDefIndex: 13978
{

	// Fields
	public const int PROP_ID_HEALTH = -353000;
	public const int PROP_ID_DURATION = -353001;
	public const int PROP_ID_PRETIME = -353002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnHealthChangeEvent; // 0x18
	public Action<int> OnDurationChangeEvent; // 0x20
	public Action<int> OnPretimeChangeEvent; // 0x28
	[CompilerGenerated]
	private int <Health>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <Duration>k__BackingField; // 0x34
	[CompilerGenerated]
	private int <Pretime>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public int Health { get; set; }
	public int Duration { get; set; }
	public int Pretime { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCCD74 Offset: 0x6FCCD74 VA: 0x6FCCD74
	public int get_Health() { }

	[CompilerGenerated]
	// RVA: 0x6FCCD7C Offset: 0x6FCCD7C VA: 0x6FCCD7C
	private void set_Health(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCCD84 Offset: 0x6FCCD84 VA: 0x6FCCD84
	public int get_Duration() { }

	[CompilerGenerated]
	// RVA: 0x6FCCD8C Offset: 0x6FCCD8C VA: 0x6FCCD8C
	private void set_Duration(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCCD94 Offset: 0x6FCCD94 VA: 0x6FCCD94
	public int get_Pretime() { }

	[CompilerGenerated]
	// RVA: 0x6FCCD9C Offset: 0x6FCCD9C VA: 0x6FCCD9C
	private void set_Pretime(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCCDA4 Offset: 0x6FCCDA4 VA: 0x6FCCDA4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCCDAC Offset: 0x6FCCDAC VA: 0x6FCCDAC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCCDB4 Offset: 0x6FCCDB4 VA: 0x6FCCDB4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCCF68 Offset: 0x6FCCF68 VA: 0x6FCCF68
	public void OnDestroy() { }

	// RVA: 0x6FCD080 Offset: 0x6FCD080 VA: 0x6FCD080
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
