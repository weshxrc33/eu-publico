// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class SortedMap // TypeDefIndex: 38365
{

	// Fields
	private Dictionary<object, object> pairs; // 0x10
	private List<object> keys; // 0x18

	// Methods

	// RVA: 0x6F8CFDC Offset: 0x6F8CFDC VA: 0x6F8CFDC
	public SortedMap Create() { }

	// RVA: 0x6F8D100 Offset: 0x6F8D100 VA: 0x6F8D100
	public void Reset() { }

	// RVA: 0x6F8D26C Offset: 0x6F8D26C VA: 0x6F8D26C Slot: 3
	public override string ToString() { }

	// RVA: 0x6F8D440 Offset: 0x6F8D440 VA: 0x6F8D440
	public void Iterator(Action<object, object> callback) { }

	// RVA: 0x6F8D664 Offset: 0x6F8D664 VA: 0x6F8D664
	public void SetKV(object key, object value) { }

	// RVA: 0x6F8D7CC Offset: 0x6F8D7CC VA: 0x6F8D7CC
	public bool Exist(object key) { }

	// RVA: 0x6F8D874 Offset: 0x6F8D874 VA: 0x6F8D874
	public bool TryGet(object key, out object value) { }

	// RVA: 0x6F8D928 Offset: 0x6F8D928 VA: 0x6F8D928
	public object Get(object key) { }

	// RVA: 0x6F8D9EC Offset: 0x6F8D9EC VA: 0x6F8D9EC
	public void Del(object key) { }

	// RVA: 0x6F8D160 Offset: 0x6F8D160 VA: 0x6F8D160
	public void Clean() { }

	// RVA: 0x6F8DAF8 Offset: 0x6F8DAF8 VA: 0x6F8DAF8
	public int Length() { }

	// RVA: 0x6F8DB80 Offset: 0x6F8DB80 VA: 0x6F8DB80
	public void .ctor() { }

	// RVA: 0x6F8DB88 Offset: 0x6F8DB88 VA: 0x6F8DB88
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 38364
{

	// Fields
	public StringBuilder toStr; // 0x10

	// Methods

	// RVA: 0x6F8D438 Offset: 0x6F8D438 VA: 0x6F8D438
	public void .ctor() { }

	// RVA: 0x6F8DB90 Offset: 0x6F8DB90 VA: 0x6F8DB90
	internal void <ToString>b__0(object key, object value) { }
}
