// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[ComVisible(true)]
[Usage()]
public sealed class MarshalAsAttribute : Attribute // TypeDefIndex: 40865
{

	// Fields
	public string MarshalCookie; // 0x10
	[ComVisible(true)]
	public string MarshalType; // 0x18
	[ComVisible(true)]
	public Type MarshalTypeRef; // 0x20
	public Type SafeArrayUserDefinedSubType; // 0x28
	private UnmanagedType utype; // 0x30
	public UnmanagedType ArraySubType; // 0x34
	public VarEnum SafeArraySubType; // 0x38
	public int SizeConst; // 0x3C
	public int IidParameterIndex; // 0x40
	public short SizeParamIndex; // 0x44

	// Properties
	public UnmanagedType Value { get; }

	// Methods

	// RVA: 0x8A5B30C Offset: 0x8A5B30C VA: 0x8A5B30C
	public void .ctor(UnmanagedType unmanagedType) { }

	// RVA: 0x8A5B338 Offset: 0x8A5B338 VA: 0x8A5B338
	public UnmanagedType get_Value() { }

	// RVA: 0x8A5B340 Offset: 0x8A5B340 VA: 0x8A5B340
	internal MarshalAsAttribute Copy() { }
}
