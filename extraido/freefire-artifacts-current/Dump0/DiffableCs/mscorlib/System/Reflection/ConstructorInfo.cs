// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
public abstract class ConstructorInfo : MethodBase, _ConstructorInfo // TypeDefIndex: 40990
{

	// Fields
	public static readonly string ConstructorName; // 0x0
	public static readonly string TypeConstructorName; // 0x8

	// Properties
	public override MemberTypes MemberType { get; }

	// Methods

	// RVA: 0x8A66FAC Offset: 0x8A66FAC VA: 0x8A66FAC
	protected void .ctor() { }

	// RVA: 0x8A66FBC Offset: 0x8A66FBC VA: 0x8A66FBC Slot: 12
	public override MemberTypes get_MemberType() { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x8A66FC4 Offset: 0x8A66FC4 VA: 0x8A66FC4
	public object Invoke(object[] parameters) { }

	//  Slot: 76
	public abstract object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

	// RVA: 0x8A6700C Offset: 0x8A6700C VA: 0x8A6700C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A6701C Offset: 0x8A6701C VA: 0x8A6701C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A6702C Offset: 0x8A6702C VA: 0x8A6702C
	public static bool op_Equality(ConstructorInfo left, ConstructorInfo right) { }

	// RVA: 0x8A67088 Offset: 0x8A67088 VA: 0x8A67088
	public static bool op_Inequality(ConstructorInfo left, ConstructorInfo right) { }

	// RVA: 0x8A67144 Offset: 0x8A67144 VA: 0x8A67144
	private static void .cctor() { }

	// RVA: 0x8A671D8 Offset: 0x8A671D8 VA: 0x8A671D8 Slot: 67
	private void System.Runtime.InteropServices._ConstructorInfo.GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId) { }

	// RVA: 0x8A67214 Offset: 0x8A67214 VA: 0x8A67214 Slot: 71
	private Type System.Runtime.InteropServices._ConstructorInfo.GetType() { }

	// RVA: 0x8A67250 Offset: 0x8A67250 VA: 0x8A67250 Slot: 68
	private void System.Runtime.InteropServices._ConstructorInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo) { }

	// RVA: 0x8A6728C Offset: 0x8A6728C VA: 0x8A6728C Slot: 69
	private void System.Runtime.InteropServices._ConstructorInfo.GetTypeInfoCount(out uint pcTInfo) { }

	// RVA: 0x8A672C8 Offset: 0x8A672C8 VA: 0x8A672C8 Slot: 70
	private void System.Runtime.InteropServices._ConstructorInfo.Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr) { }

	// RVA: 0x8A67304 Offset: 0x8A67304 VA: 0x8A67304 Slot: 75
	private object System.Runtime.InteropServices._ConstructorInfo.Invoke_2(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x8A67340 Offset: 0x8A67340 VA: 0x8A67340 Slot: 73
	private object System.Runtime.InteropServices._ConstructorInfo.Invoke_3(object obj, object[] parameters) { }

	// RVA: 0x8A6737C Offset: 0x8A6737C VA: 0x8A6737C Slot: 74
	private object System.Runtime.InteropServices._ConstructorInfo.Invoke_4(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x8A673B8 Offset: 0x8A673B8 VA: 0x8A673B8 Slot: 72
	private object System.Runtime.InteropServices._ConstructorInfo.Invoke_5(object[] parameters) { }
}
