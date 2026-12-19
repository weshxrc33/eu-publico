// Dll : Assembly-CSharp.dll
// Namespace: PrefabEvolution
public class BaseExposedData : ISerializationCallbackReceiver // TypeDefIndex: 1281
{

	// Fields
	public PEExposedProperties Container; // 0x10
	[SerializeField]
	private int guid; // 0x18
	public string Label; // 0x20
	public int ParentId; // 0x28
	public float Order; // 0x2C

	// Properties
	public int SiblingIndex { get; }
	public int Id { get; }
	public BaseExposedData Parent { get; set; }
	public IEnumerable<BaseExposedData> Children { get; }
	public IEnumerable<BaseExposedData> Brothers { get; }
	public bool Inherited { get; }
	public bool Hidden { get; set; }

	// Methods

	// RVA: 0x1DD0290 Offset: 0x1DD0290 VA: 0x1DD0290 Slot: 6
	public virtual void OnBeforeSerialize() { }

	// RVA: 0x1DD0294 Offset: 0x1DD0294 VA: 0x1DD0294 Slot: 7
	public virtual void OnAfterDeserialize() { }

	// RVA: 0x1DD0298 Offset: 0x1DD0298 VA: 0x1DD0298
	public int get_SiblingIndex() { }

	// RVA: 0x1DD041C Offset: 0x1DD041C VA: 0x1DD041C
	public float GetOrder(bool next) { }

	// RVA: 0x1DD057C Offset: 0x1DD057C VA: 0x1DD057C Slot: 8
	public virtual BaseExposedData Clone() { }

	// RVA: 0x1DD063C Offset: 0x1DD063C VA: 0x1DD063C
	public int get_Id() { }

	// RVA: 0x1DD0644 Offset: 0x1DD0644 VA: 0x1DD0644
	public BaseExposedData get_Parent() { }

	// RVA: 0x1DD0664 Offset: 0x1DD0664 VA: 0x1DD0664
	public void set_Parent(BaseExposedData value) { }

	// RVA: 0x1DD0680 Offset: 0x1DD0680 VA: 0x1DD0680
	public IEnumerable<BaseExposedData> get_Children() { }

	// RVA: 0x1DD0318 Offset: 0x1DD0318 VA: 0x1DD0318
	public IEnumerable<BaseExposedData> get_Brothers() { }

	// RVA: 0x1DCFF90 Offset: 0x1DCFF90 VA: 0x1DCFF90
	public bool get_Inherited() { }

	// RVA: 0x1DCFF4C Offset: 0x1DCFF4C VA: 0x1DCFF4C
	public bool get_Hidden() { }

	// RVA: 0x1DD0740 Offset: 0x1DD0740 VA: 0x1DD0740
	public void set_Hidden(bool value) { }

	// RVA: 0x1DD0760 Offset: 0x1DD0760 VA: 0x1DD0760
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1DD07AC Offset: 0x1DD07AC VA: 0x1DD07AC
	private bool <get_Children>b__17_0(BaseExposedData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct Comparer : IComparer<BaseExposedData> // TypeDefIndex: 1279
{

	// Methods

	// RVA: 0x1DD07D0 Offset: 0x1DD07D0 VA: 0x1DD07D0 Slot: 4
	public int Compare(BaseExposedData x, BaseExposedData y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 1280
{

	// Fields
	public BaseExposedData parent; // 0x10

	// Methods

	// RVA: 0x1DD0738 Offset: 0x1DD0738 VA: 0x1DD0738
	public void .ctor() { }

	// RVA: 0x1DD0848 Offset: 0x1DD0848 VA: 0x1DD0848
	internal bool <get_Brothers>b__0(BaseExposedData i) { }
}
