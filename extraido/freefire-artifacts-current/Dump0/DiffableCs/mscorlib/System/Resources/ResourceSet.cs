// Dll : mscorlib.dll
// Namespace: System.Resources
[ComVisible(true)]
[Serializable]
public class ResourceSet : IDisposable, IEnumerable // TypeDefIndex: 40964
{

	// Fields
	protected IResourceReader Reader; // 0x10
	protected Hashtable Table; // 0x18
	private Hashtable _caseInsensitiveTable; // 0x20

	// Methods

	// RVA: 0x8A65E5C Offset: 0x8A65E5C VA: 0x8A65E5C
	protected void .ctor() { }

	// RVA: 0x8A65F3C Offset: 0x8A65F3C VA: 0x8A65F3C
	internal void .ctor(bool junk) { }

	// RVA: 0x8A65ED0 Offset: 0x8A65ED0 VA: 0x8A65ED0
	private void CommonInit() { }

	// RVA: 0x8A65F44 Offset: 0x8A65F44 VA: 0x8A65F44 Slot: 6
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8A66040 Offset: 0x8A66040 VA: 0x8A66040 Slot: 4
	public void Dispose() { }

	[ComVisible(false)]
	// RVA: 0x8A66074 Offset: 0x8A66074 VA: 0x8A66074 Slot: 7
	public virtual IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x8A66104 Offset: 0x8A66104 VA: 0x8A66104 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x8A66078 Offset: 0x8A66078 VA: 0x8A66078
	private IDictionaryEnumerator GetEnumeratorHelper() { }

	// RVA: 0x8A66108 Offset: 0x8A66108 VA: 0x8A66108 Slot: 8
	public virtual string GetString(string name) { }

	// RVA: 0x8A66360 Offset: 0x8A66360 VA: 0x8A66360 Slot: 9
	public virtual string GetString(string name, bool ignoreCase) { }

	// RVA: 0x8A668FC Offset: 0x8A668FC VA: 0x8A668FC Slot: 10
	public virtual object GetObject(string name) { }

	// RVA: 0x8A66900 Offset: 0x8A66900 VA: 0x8A66900 Slot: 11
	public virtual object GetObject(string name, bool ignoreCase) { }

	// RVA: 0x8A66280 Offset: 0x8A66280 VA: 0x8A66280
	private object GetObjectInternal(string name) { }

	// RVA: 0x8A6657C Offset: 0x8A6657C VA: 0x8A6657C
	private object GetCaseInsensitiveObjectInternal(string name) { }
}
