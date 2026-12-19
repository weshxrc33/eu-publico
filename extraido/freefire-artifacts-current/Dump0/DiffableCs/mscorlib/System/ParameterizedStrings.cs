// Dll : mscorlib.dll
// Namespace: System
internal static class ParameterizedStrings // TypeDefIndex: 40209
{

	// Fields
	[ThreadStatic]
	private static ParameterizedStrings.LowLevelStack _cachedStack; // 0x0

	// Methods

	// RVA: 0x8BD3BA8 Offset: 0x8BD3BA8 VA: 0x8BD3BA8
	public static string Evaluate(string format, ParameterizedStrings.FormatParam[] args) { }

	// RVA: 0x8BD64BC Offset: 0x8BD64BC VA: 0x8BD64BC
	private static string EvaluateInternal(string format, ref int pos, ParameterizedStrings.FormatParam[] args, ParameterizedStrings.LowLevelStack stack, ref ParameterizedStrings.FormatParam[] dynamicVars, ref ParameterizedStrings.FormatParam[] staticVars) { }

	// RVA: 0x8BD760C Offset: 0x8BD760C VA: 0x8BD760C
	private static bool AsBool(int i) { }

	// RVA: 0x8BD7608 Offset: 0x8BD7608 VA: 0x8BD7608
	private static int AsInt(bool b) { }

	// RVA: 0x8BD7618 Offset: 0x8BD7618 VA: 0x8BD7618
	private static string StringFromAsciiBytes(byte[] buffer, int offset, int length) { }

	// RVA: 0x8BD7724 Offset: 0x8BD7724 VA: 0x8BD7724
	private static extern int snprintf(byte* str, IntPtr size, string format, string arg1) { }

	// RVA: 0x8BD77FC Offset: 0x8BD77FC VA: 0x8BD77FC
	private static extern int snprintf(byte* str, IntPtr size, string format, int arg1) { }

	// RVA: 0x8BD6FD8 Offset: 0x8BD6FD8 VA: 0x8BD6FD8
	private static string FormatPrintF(string format, object arg) { }

	// RVA: 0x8BD74E8 Offset: 0x8BD74E8 VA: 0x8BD74E8
	private static ParameterizedStrings.FormatParam[] GetDynamicOrStaticVariables(char c, ref ParameterizedStrings.FormatParam[] dynamicVars, ref ParameterizedStrings.FormatParam[] staticVars, out int index) { }
}

// Dll : mscorlib.dll
// Namespace: 
public struct FormatParam // TypeDefIndex: 40207
{

	// Fields
	private readonly int _int32; // 0x0
	private readonly string _string; // 0x8

	// Properties
	public int Int32 { get; }
	public string String { get; }
	public object Object { get; }

	// Methods

	// RVA: 0x8BD795C Offset: 0x8BD795C VA: 0x8BD795C
	public void .ctor(int value) { }

	// RVA: 0x8BD796C Offset: 0x8BD796C VA: 0x8BD796C
	private void .ctor(int intValue, string stringValue) { }

	// RVA: 0x8BD3B74 Offset: 0x8BD3B74 VA: 0x8BD3B74
	public static ParameterizedStrings.FormatParam op_Implicit(int value) { }

	// RVA: 0x8BD799C Offset: 0x8BD799C VA: 0x8BD799C
	public int get_Int32() { }

	// RVA: 0x8BD6EEC Offset: 0x8BD6EEC VA: 0x8BD6EEC
	public string get_String() { }

	// RVA: 0x8BD6F58 Offset: 0x8BD6F58 VA: 0x8BD6F58
	public object get_Object() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class LowLevelStack // TypeDefIndex: 40208
{

	// Fields
	private ParameterizedStrings.FormatParam[] _arr; // 0x10
	private int _count; // 0x18

	// Methods

	// RVA: 0x8BD6424 Offset: 0x8BD6424 VA: 0x8BD6424
	public void .ctor() { }

	// RVA: 0x8BD6E54 Offset: 0x8BD6E54 VA: 0x8BD6E54
	public ParameterizedStrings.FormatParam Pop() { }

	// RVA: 0x8BD73F0 Offset: 0x8BD73F0 VA: 0x8BD73F0
	public void Push(ParameterizedStrings.FormatParam item) { }

	// RVA: 0x8BD6488 Offset: 0x8BD6488 VA: 0x8BD6488
	public void Clear() { }
}
