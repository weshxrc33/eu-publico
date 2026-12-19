// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Channels
[Serializable]
internal class CrossAppDomainData // TypeDefIndex: 40644
{

	// Fields
	private object _ContextID; // 0x10
	private int _DomainID; // 0x18
	private string _processGuid; // 0x20

	// Properties
	internal int DomainID { get; }
	internal string ProcessID { get; }

	// Methods

	// RVA: 0x8A19234 Offset: 0x8A19234 VA: 0x8A19234
	internal void .ctor(int domainId) { }

	// RVA: 0x8A19304 Offset: 0x8A19304 VA: 0x8A19304
	internal int get_DomainID() { }

	// RVA: 0x8A1930C Offset: 0x8A1930C VA: 0x8A1930C
	internal string get_ProcessID() { }
}
