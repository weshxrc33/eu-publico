// Dll : Assembly-CSharp.dll
// Namespace: PrefabEvolution
[Serializable]
public class ExposedProperty : BaseExposedData // TypeDefIndex: 1286
{

	// Fields
	public Object Target; // 0x30
	public string PropertyPath; // 0x38
	private ExposedProperty.PropertyInvocationChain _invocationChain; // 0x40

	// Properties
	private ExposedProperty.PropertyInvocationChain invocationChain { get; }
	public bool IsValid { get; }
	public object Value { get; set; }

	// Methods

	// RVA: 0x1DD0B40 Offset: 0x1DD0B40 VA: 0x1DD0B40 Slot: 8
	public override BaseExposedData Clone() { }

	// RVA: 0x1DD0BF0 Offset: 0x1DD0BF0 VA: 0x1DD0BF0 Slot: 7
	public override void OnAfterDeserialize() { }

	// RVA: 0x1DD0BFC Offset: 0x1DD0BFC VA: 0x1DD0BFC
	private ExposedProperty.PropertyInvocationChain get_invocationChain() { }

	// RVA: 0x1DD1104 Offset: 0x1DD1104 VA: 0x1DD1104
	public bool get_IsValid() { }

	// RVA: 0x1DD0DF8 Offset: 0x1DD0DF8 VA: 0x1DD0DF8
	public object get_Value() { }

	// RVA: 0x1DD0F0C Offset: 0x1DD0F0C VA: 0x1DD0F0C
	public void set_Value(object value) { }

	// RVA: 0x1DD13E4 Offset: 0x1DD13E4 VA: 0x1DD13E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PropertyInvocationChain // TypeDefIndex: 1285
{

	// Fields
	public object root; // 0x10
	public string path; // 0x18
	public ExposedProperty.PropertyInvocationChain.InvokeInfo[] members; // 0x20

	// Properties
	public object value { get; set; }
	public bool isValid { get; }

	// Methods

	// RVA: 0x1DD0D98 Offset: 0x1DD0D98 VA: 0x1DD0D98
	public void .ctor(object root, string path) { }

	// RVA: 0x1DD1174 Offset: 0x1DD1174 VA: 0x1DD1174
	public object get_value() { }

	// RVA: 0x1DD1210 Offset: 0x1DD1210 VA: 0x1DD1210
	public void set_value(object value) { }

	// RVA: 0x1DD112C Offset: 0x1DD112C VA: 0x1DD112C
	public bool get_isValid() { }

	// RVA: 0x1DD1430 Offset: 0x1DD1430 VA: 0x1DD1430
	internal static object GetInstance(object obj, string path, out ExposedProperty.PropertyInvocationChain.InvokeInfo[] members) { }

	// RVA: 0x1DD2190 Offset: 0x1DD2190 VA: 0x1DD2190
	private static object GetMemberValue(object target, MemberInfo member, int index = -1) { }

	// RVA: 0x1DD23F8 Offset: 0x1DD23F8 VA: 0x1DD23F8
	private static void setValue(object target, MemberInfo member, object value, int index = -1) { }

	// RVA: 0x1DD1A64 Offset: 0x1DD1A64 VA: 0x1DD1A64
	public static string GetValidFieldName(ref object obj, string fieldName) { }

	// RVA: 0x1DD1D3C Offset: 0x1DD1D3C VA: 0x1DD1D3C
	private static object getField(object obj, string field, out MemberInfo member, int index = -1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InvokeInfo // TypeDefIndex: 1283
{

	// Fields
	public MemberInfo member; // 0x10
	public int index; // 0x18
	public object tempTarget; // 0x20
	public Type valueType; // 0x28

	// Methods

	// RVA: 0x1DD1C94 Offset: 0x1DD1C94 VA: 0x1DD1C94
	public object GetValue(object target) { }

	// RVA: 0x1DD1CCC Offset: 0x1DD1CCC VA: 0x1DD1CCC
	public void SetValue(object target, object value) { }

	// RVA: 0x1DD1D14 Offset: 0x1DD1D14 VA: 0x1DD1D14
	public void SetValue(object value) { }

	// RVA: 0x1DD1D2C Offset: 0x1DD1D2C VA: 0x1DD1D2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 1284
{

	// Fields
	public string field; // 0x10

	// Methods

	// RVA: 0x1DD2684 Offset: 0x1DD2684 VA: 0x1DD2684
	public void .ctor() { }

	// RVA: 0x1DD268C Offset: 0x1DD268C VA: 0x1DD268C
	internal bool <getField>b__0(MemberInfo m) { }
}
