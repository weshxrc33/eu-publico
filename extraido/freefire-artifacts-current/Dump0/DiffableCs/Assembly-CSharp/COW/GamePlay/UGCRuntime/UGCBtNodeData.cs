// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCBtNodeData // TypeDefIndex: 38430
{

	// Fields
	public string id; // 0x10
	public string name; // 0x18
	public string title; // 0x20
	public string description; // 0x28
	public List<string> children; // 0x30
	public string child; // 0x38
	public Dictionary<string, object> properties; // 0x40
	private HashSet<string> m_ParsedProperties; // 0x48

	// Methods

	// RVA: -1 Offset: -1
	public T GetProperty<T>(string propertyName, T defaultValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C1A98 Offset: 0x79C1A98 VA: 0x79C1A98
	|-UGCBtNodeData.GetProperty<int>
	|
	|-RVA: 0x79C1CE8 Offset: 0x79C1CE8 VA: 0x79C1CE8
	|-UGCBtNodeData.GetProperty<object>
	|
	|-RVA: 0x79C1F38 Offset: 0x79C1F38 VA: 0x79C1F38
	|-UGCBtNodeData.GetProperty<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x6FDDA14 Offset: 0x6FDDA14 VA: 0x6FDDA14
	public object GetProperty(string propertyName) { }

	// RVA: 0x6FDDB00 Offset: 0x6FDDB00 VA: 0x6FDDB00
	private object GetParsedProperty(string propertyName, object value) { }

	// RVA: 0x6FDDCB8 Offset: 0x6FDDCB8 VA: 0x6FDDCB8
	private object ParseJsonString(string s) { }

	// RVA: 0x6FDE35C Offset: 0x6FDE35C VA: 0x6FDE35C
	private float ToFloat(JsonData jsonData) { }

	// RVA: 0x6FDE42C Offset: 0x6FDE42C VA: 0x6FDE42C
	private byte ToByte(JsonData jsonData) { }

	// RVA: 0x6FDE4C8 Offset: 0x6FDE4C8 VA: 0x6FDE4C8
	public void .ctor() { }
}
