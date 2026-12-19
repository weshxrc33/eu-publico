// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
internal class CADMethodCallMessage : CADMessageBase // TypeDefIndex: 40685
{

	// Fields
	private string _uri; // 0x38

	// Properties
	internal string Uri { get; }
	internal int PropertiesCount { get; }

	// Methods

	// RVA: 0x8A223C0 Offset: 0x8A223C0 VA: 0x8A223C0
	internal string get_Uri() { }

	// RVA: 0x8A1A2A8 Offset: 0x8A1A2A8 VA: 0x8A1A2A8
	internal static CADMethodCallMessage Create(IMessage callMsg) { }

	// RVA: 0x8A223C8 Offset: 0x8A223C8 VA: 0x8A223C8
	internal void .ctor(IMethodCallMessage callMsg) { }

	// RVA: 0x8A22630 Offset: 0x8A22630 VA: 0x8A22630
	internal ArrayList GetArguments() { }

	// RVA: 0x8A22780 Offset: 0x8A22780 VA: 0x8A22780
	internal object[] GetArgs(ArrayList args) { }

	// RVA: 0x8A2278C Offset: 0x8A2278C VA: 0x8A2278C
	internal int get_PropertiesCount() { }
}
