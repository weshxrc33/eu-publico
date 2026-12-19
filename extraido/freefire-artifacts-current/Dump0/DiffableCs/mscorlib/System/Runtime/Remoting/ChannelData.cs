// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
internal class ChannelData // TypeDefIndex: 40595
{

	// Fields
	internal string Ref; // 0x10
	internal string Type; // 0x18
	internal string Id; // 0x20
	internal string DelayLoadAsClientChannel; // 0x28
	private ArrayList _serverProviders; // 0x30
	private ArrayList _clientProviders; // 0x38
	private Hashtable _customProperties; // 0x40

	// Properties
	internal ArrayList ServerProviders { get; }
	public ArrayList ClientProviders { get; }
	public Hashtable CustomProperties { get; }

	// Methods

	// RVA: 0x89FBFB8 Offset: 0x89FBFB8 VA: 0x89FBFB8
	internal ArrayList get_ServerProviders() { }

	// RVA: 0x89FC7E0 Offset: 0x89FC7E0 VA: 0x89FC7E0
	public ArrayList get_ClientProviders() { }

	// RVA: 0x8A00A44 Offset: 0x8A00A44 VA: 0x8A00A44
	public Hashtable get_CustomProperties() { }

	// RVA: 0x89FB3F4 Offset: 0x89FB3F4 VA: 0x89FB3F4
	public void CopyFrom(ChannelData other) { }

	// RVA: 0x8A00970 Offset: 0x8A00970 VA: 0x8A00970
	public void .ctor() { }
}
