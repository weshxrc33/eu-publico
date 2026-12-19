// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[Serializable]
internal class CallContextRemotingData : ICloneable // TypeDefIndex: 40677
{

	// Fields
	private string _logicalCallID; // 0x10

	// Properties
	internal string LogicalCallID { get; set; }
	internal bool HasInfo { get; }

	// Methods

	// RVA: 0x8A1EFF8 Offset: 0x8A1EFF8 VA: 0x8A1EFF8
	internal string get_LogicalCallID() { }

	// RVA: 0x8A1F000 Offset: 0x8A1F000 VA: 0x8A1F000
	internal void set_LogicalCallID(string value) { }

	// RVA: 0x8A1EC6C Offset: 0x8A1EC6C VA: 0x8A1EC6C
	internal bool get_HasInfo() { }

	// RVA: 0x8A1EB74 Offset: 0x8A1EB74 VA: 0x8A1EB74 Slot: 4
	public object Clone() { }

	// RVA: 0x8A1F008 Offset: 0x8A1F008 VA: 0x8A1F008
	public void .ctor() { }
}
