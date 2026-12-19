// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class SimplePool // TypeDefIndex: 38363
{

	// Fields
	private List<object> buf; // 0x10
	[CompilerGenerated]
	private Func<object> <New>k__BackingField; // 0x18
	private bool enableStatistics; // 0x20
	private int poolHitCount; // 0x24
	private int newCreateCount; // 0x28

	// Properties
	public Func<object> New { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6F8C974 Offset: 0x6F8C974 VA: 0x6F8C974
	public Func<object> get_New() { }

	[CompilerGenerated]
	// RVA: 0x6F8C97C Offset: 0x6F8C97C VA: 0x6F8C97C
	public void set_New(Func<object> value) { }

	// RVA: 0x6F8C984 Offset: 0x6F8C984 VA: 0x6F8C984
	public SimplePool Create(Func<object> New) { }

	// RVA: 0x6F8C9FC Offset: 0x6F8C9FC VA: 0x6F8C9FC
	public void AddInitItem() { }

	// RVA: 0x6F8CB1C Offset: 0x6F8CB1C VA: 0x6F8CB1C
	public object Get() { }

	// RVA: 0x6F8CC70 Offset: 0x6F8CC70 VA: 0x6F8CC70
	public void Put(object x) { }

	// RVA: 0x6F8CD78 Offset: 0x6F8CD78 VA: 0x6F8CD78
	public int GetCount() { }

	// RVA: 0x6F8CE00 Offset: 0x6F8CE00 VA: 0x6F8CE00
	public void EnableStatistics() { }

	// RVA: 0x6F8CE68 Offset: 0x6F8CE68 VA: 0x6F8CE68
	public void GetStatistics(out int poolHits, out int newCreates) { }

	// RVA: 0x6F8CEF0 Offset: 0x6F8CEF0 VA: 0x6F8CEF0
	public void ResetStatistics() { }

	// RVA: 0x6F8CF50 Offset: 0x6F8CF50 VA: 0x6F8CF50
	public void .ctor() { }
}
