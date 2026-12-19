// Dll : Assembly-CSharp.dll
// Namespace: PrefabEvolution
[DefaultMember("Item")]
[Serializable]
public class PEExposedProperties : ISerializationCallbackReceiver // TypeDefIndex: 1278
{

	// Fields
	internal List<BaseExposedData> InheritedProperties; // 0x10
	public PEPrefabScript PrefabScript; // 0x18
	public List<ExposedProperty> Properties; // 0x20
	public List<ExposedPropertyGroup> Groups; // 0x28
	[SerializeField]
	private List<int> Hidden; // 0x30

	// Properties
	public BaseExposedData Item { get; }
	public BaseExposedData Item { get; }
	public IEnumerable<BaseExposedData> Items { get; }
	public IEnumerable<BaseExposedData> OrderedItems { get; }

	// Methods

	// RVA: 0x1DCDF64 Offset: 0x1DCDF64 VA: 0x1DCDF64 Slot: 4
	public void OnBeforeSerialize() { }

	// RVA: 0x1DCDF68 Offset: 0x1DCDF68 VA: 0x1DCDF68 Slot: 5
	public void OnAfterDeserialize() { }

	// RVA: 0x1DCDF6C Offset: 0x1DCDF6C VA: 0x1DCDF6C
	public IEnumerable<BaseExposedData> GetInheritedProperties() { }

	// RVA: 0x1DCECB0 Offset: 0x1DCECB0 VA: 0x1DCECB0
	public bool HasProperty(Object target, string propertyPath) { }

	// RVA: 0x1DCEDC0 Offset: 0x1DCEDC0 VA: 0x1DCEDC0
	public void Remove(Object target, string propertyPath) { }

	// RVA: 0x1DCEECC Offset: 0x1DCEECC VA: 0x1DCEECC
	public void Add(BaseExposedData exposed) { }

	// RVA: 0x1DCEFCC Offset: 0x1DCEFCC VA: 0x1DCEFCC
	public void Add(ExposedProperty exposed) { }

	// RVA: 0x1DCF0E8 Offset: 0x1DCF0E8 VA: 0x1DCF0E8
	public void Add(ExposedPropertyGroup exposed) { }

	// RVA: 0x1DCF204 Offset: 0x1DCF204 VA: 0x1DCF204
	public void Remove(int id) { }

	// RVA: 0x1DCF360 Offset: 0x1DCF360 VA: 0x1DCF360
	public ExposedProperty FindProperty(string label) { }

	// RVA: 0x1DCF480 Offset: 0x1DCF480 VA: 0x1DCF480
	public ExposedProperty FindProperty(int id) { }

	// RVA: 0x1DCF594 Offset: 0x1DCF594 VA: 0x1DCF594
	public ExposedProperty FindProperty(uint id) { }

	// RVA: 0x1DCF6A8 Offset: 0x1DCF6A8 VA: 0x1DCF6A8
	public BaseExposedData get_Item(int id) { }

	// RVA: 0x1DCF798 Offset: 0x1DCF798 VA: 0x1DCF798
	public BaseExposedData get_Item(string label) { }

	// RVA: 0x1DCEA70 Offset: 0x1DCEA70 VA: 0x1DCEA70
	public IEnumerable<BaseExposedData> get_Items() { }

	// RVA: 0x1DCF894 Offset: 0x1DCF894 VA: 0x1DCF894
	public IEnumerable<BaseExposedData> get_OrderedItems() { }

	// RVA: 0x1DCF954 Offset: 0x1DCF954 VA: 0x1DCF954
	public bool GetInherited(int id) { }

	// RVA: 0x1DCFA44 Offset: 0x1DCFA44 VA: 0x1DCFA44
	public bool GetHidden(int id) { }

	// RVA: 0x1DCFB2C Offset: 0x1DCFB2C VA: 0x1DCFB2C
	public void SetHide(BaseExposedData property, bool state) { }

	// RVA: 0x1DCFC98 Offset: 0x1DCFC98 VA: 0x1DCFC98
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1DCFD64 Offset: 0x1DCFD64 VA: 0x1DCFD64
	private BaseExposedData <GetInheritedProperties>b__7_1(BaseExposedData p) { }

	[CompilerGenerated]
	// RVA: 0x1DCFDC4 Offset: 0x1DCFDC4 VA: 0x1DCFDC4
	private bool <GetInheritedProperties>b__7_4(int p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 1266
{

	// Fields
	public static readonly PEExposedProperties.<>c <>9; // 0x0
	public static Func<BaseExposedData, bool> <>9__7_0; // 0x8
	public static Predicate<ExposedProperty> <>9__7_2; // 0x10
	public static Predicate<ExposedPropertyGroup> <>9__7_3; // 0x18

	// Methods

	// RVA: 0x1DCFEB4 Offset: 0x1DCFEB4 VA: 0x1DCFEB4
	private static void .cctor() { }

	// RVA: 0x1DCFF18 Offset: 0x1DCFF18 VA: 0x1DCFF18
	public void .ctor() { }

	// RVA: 0x1DCFF20 Offset: 0x1DCFF20 VA: 0x1DCFF20
	internal bool <GetInheritedProperties>b__7_0(BaseExposedData i) { }

	// RVA: 0x1DCFF6C Offset: 0x1DCFF6C VA: 0x1DCFF6C
	internal bool <GetInheritedProperties>b__7_2(ExposedProperty p) { }

	// RVA: 0x1DCFFB0 Offset: 0x1DCFFB0 VA: 0x1DCFFB0
	internal bool <GetInheritedProperties>b__7_3(ExposedPropertyGroup p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 1267
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x1DCF358 Offset: 0x1DCF358 VA: 0x1DCF358
	public void .ctor() { }

	// RVA: 0x1DCFFD4 Offset: 0x1DCFFD4 VA: 0x1DCFFD4
	internal bool <Remove>b__0(ExposedProperty p) { }

	// RVA: 0x1DCFFF8 Offset: 0x1DCFFF8 VA: 0x1DCFFF8
	internal bool <Remove>b__1(ExposedPropertyGroup p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 1268
{

	// Fields
	public string label; // 0x10

	// Methods

	// RVA: 0x1DCF478 Offset: 0x1DCF478 VA: 0x1DCF478
	public void .ctor() { }

	// RVA: 0x1DD001C Offset: 0x1DD001C VA: 0x1DD001C
	internal bool <FindProperty>b__0(ExposedProperty p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 1269
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x1DCF58C Offset: 0x1DCF58C VA: 0x1DCF58C
	public void .ctor() { }

	// RVA: 0x1DD0040 Offset: 0x1DD0040 VA: 0x1DD0040
	internal bool <FindProperty>b__0(ExposedProperty p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 1270
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x1DCF6A0 Offset: 0x1DCF6A0 VA: 0x1DCF6A0
	public void .ctor() { }

	// RVA: 0x1DD0064 Offset: 0x1DD0064 VA: 0x1DD0064
	internal bool <FindProperty>b__0(ExposedProperty p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 1271
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x1DCF790 Offset: 0x1DCF790 VA: 0x1DCF790
	public void .ctor() { }

	// RVA: 0x1DD0088 Offset: 0x1DD0088 VA: 0x1DD0088
	internal bool <get_Item>b__0(BaseExposedData p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 1272
{

	// Fields
	public string label; // 0x10

	// Methods

	// RVA: 0x1DCF88C Offset: 0x1DCF88C VA: 0x1DCF88C
	public void .ctor() { }

	// RVA: 0x1DD00AC Offset: 0x1DD00AC VA: 0x1DD00AC
	internal bool <get_Item>b__0(BaseExposedData p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 1273
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x1DCFA3C Offset: 0x1DCFA3C VA: 0x1DCFA3C
	public void .ctor() { }

	// RVA: 0x1DD00D0 Offset: 0x1DD00D0 VA: 0x1DD00D0
	internal bool <GetInherited>b__0(BaseExposedData i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 1274
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x1DCFB24 Offset: 0x1DCFB24 VA: 0x1DCFB24
	public void .ctor() { }

	// RVA: 0x1DD00F4 Offset: 0x1DD00F4 VA: 0x1DD00F4
	internal bool <GetHidden>b__0(int i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 1275
{

	// Fields
	public int p; // 0x10

	// Methods

	// RVA: 0x1DCFEAC Offset: 0x1DCFEAC VA: 0x1DCFEAC
	public void .ctor() { }

	// RVA: 0x1DD0104 Offset: 0x1DD0104 VA: 0x1DD0104
	internal bool <GetInheritedProperties>b__5(BaseExposedData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 1276
{

	// Fields
	public Object target; // 0x10
	public string propertyPath; // 0x18

	// Methods

	// RVA: 0x1DCEDB8 Offset: 0x1DCEDB8 VA: 0x1DCEDB8
	public void .ctor() { }

	// RVA: 0x1DD0128 Offset: 0x1DD0128 VA: 0x1DD0128
	internal bool <HasProperty>b__0(ExposedProperty p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 1277
{

	// Fields
	public Object target; // 0x10
	public string propertyPath; // 0x18

	// Methods

	// RVA: 0x1DCEEC4 Offset: 0x1DCEEC4 VA: 0x1DCEEC4
	public void .ctor() { }

	// RVA: 0x1DD01DC Offset: 0x1DD01DC VA: 0x1DD01DC
	internal bool <Remove>b__0(ExposedProperty p) { }
}
