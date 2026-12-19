// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UGCDataContainerInfo // TypeDefIndex: 25090
{

	// Fields
	private object m_value; // 0x10
	private Dictionary<string, List<long>> parents; // 0x18

	// Methods

	// RVA: 0x45A08E0 Offset: 0x45A08E0 VA: 0x45A08E0
	public void SetValue(object value) { }

	// RVA: 0x45A0948 Offset: 0x45A0948 VA: 0x45A0948
	public object GetValue() { }

	// RVA: 0x45A09A0 Offset: 0x45A09A0 VA: 0x45A09A0
	public void AddParent(string entityID, long propID) { }

	// RVA: 0x45A0C10 Offset: 0x45A0C10 VA: 0x45A0C10
	public bool RemoveParent(string entityID, long propID) { }

	// RVA: 0x45A0D60 Offset: 0x45A0D60 VA: 0x45A0D60
	public void RemoveParentAllPropID(string entityID) { }

	// RVA: 0x45A0E3C Offset: 0x45A0E3C VA: 0x45A0E3C
	public bool IsParentEmpty() { }

	// RVA: 0x45A0ED0 Offset: 0x45A0ED0 VA: 0x45A0ED0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 25089
{

	// Fields
	public long propID; // 0x10

	// Methods

	// RVA: 0x45A0C08 Offset: 0x45A0C08 VA: 0x45A0C08
	public void .ctor() { }

	// RVA: 0x45A0F5C Offset: 0x45A0F5C VA: 0x45A0F5C
	internal bool <AddParent>b__0(long n) { }
}
