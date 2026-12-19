// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[Usage(Days = )]
[ComVisible(, true)]
public sealed class DllImportAttribute : Attribute // TypeDefIndex: 40855
{

	// Fields
	internal string _val; // 0x10
	public string EntryPoint; // 0x18
	public CharSet CharSet; // 0x20
	public bool SetLastError; // 0x24
	public bool ExactSpelling; // 0x25
	public bool PreserveSig; // 0x26
	public CallingConvention CallingConvention; // 0x28
	public bool BestFitMapping; // 0x2C
	public bool ThrowOnUnmappableChar; // 0x2D

	// Properties
	public string Value { get; }

	// Methods

	// RVA: 0x8A58AD0 Offset: 0x8A58AD0 VA: 0x8A58AD0
	internal static Attribute GetCustomAttribute(RuntimeMethodInfo method) { }

	// RVA: 0x8A58D4C Offset: 0x8A58D4C VA: 0x8A58D4C
	internal static bool IsDefined(RuntimeMethodInfo method) { }

	// RVA: 0x8A58CA8 Offset: 0x8A58CA8 VA: 0x8A58CA8
	internal void .ctor(string dllName, string entryPoint, CharSet charSet, bool exactSpelling, bool setLastError, bool preserveSig, CallingConvention callingConvention, bool bestFitMapping, bool throwOnUnmappableChar) { }

	// RVA: 0x8A58D94 Offset: 0x8A58D94 VA: 0x8A58D94
	public void .ctor(string dllName) { }

	// RVA: 0x8A58DC8 Offset: 0x8A58DC8 VA: 0x8A58DC8
	public string get_Value() { }
}
