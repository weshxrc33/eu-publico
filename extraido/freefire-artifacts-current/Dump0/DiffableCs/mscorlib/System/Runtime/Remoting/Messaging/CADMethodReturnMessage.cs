// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
internal class CADMethodReturnMessage : CADMessageBase // TypeDefIndex: 40686
{

	// Fields
	private object _returnValue; // 0x38
	private CADArgHolder _exception; // 0x40
	private Type[] _sig; // 0x48

	// Properties
	internal int PropertiesCount { get; }

	// Methods

	// RVA: 0x8A22794 Offset: 0x8A22794 VA: 0x8A22794
	internal static CADMethodReturnMessage Create(IMessage callMsg) { }

	// RVA: 0x8A2283C Offset: 0x8A2283C VA: 0x8A2283C
	internal void .ctor(IMethodReturnMessage retMsg) { }

	// RVA: 0x8A22D1C Offset: 0x8A22D1C VA: 0x8A22D1C
	internal ArrayList GetArguments() { }

	// RVA: 0x8A22E6C Offset: 0x8A22E6C VA: 0x8A22E6C
	internal object[] GetArgs(ArrayList args) { }

	// RVA: 0x8A22E78 Offset: 0x8A22E78 VA: 0x8A22E78
	internal object GetReturnValue(ArrayList args) { }

	// RVA: 0x8A22E84 Offset: 0x8A22E84 VA: 0x8A22E84
	internal Exception GetException(ArrayList args) { }

	// RVA: 0x8A22F50 Offset: 0x8A22F50 VA: 0x8A22F50
	internal int get_PropertiesCount() { }
}
