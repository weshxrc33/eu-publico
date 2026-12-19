// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DispatchUserCustomEventRefValue // TypeDefIndex: 13859
{

	// Fields
	public List<ValueData> Args; // 0x10
	public BlockEditContext Context; // 0x18
	public EUGCUserCustomEventSource EventSource; // 0x20
	private string m_EventUid; // 0x28

	// Properties
	public string EventUid { get; }
	public BHBCEDEGICE UserCustomEventItem { get; }

	// Methods

	// RVA: 0x6B5A018 Offset: 0x6B5A018 VA: 0x6B5A018
	public string get_EventUid() { }

	// RVA: 0x6B5A070 Offset: 0x6B5A070 VA: 0x6B5A070
	public void .ctor(BlockEditContext context) { }

	// RVA: 0x6B5A118 Offset: 0x6B5A118 VA: 0x6B5A118
	public void .ctor(BlockEditContext context, string eventUid, EUGCUserCustomEventSource eventSource) { }

	// RVA: 0x6B5A1F0 Offset: 0x6B5A1F0 VA: 0x6B5A1F0
	public void RegenerateArgs(bool isConstructingData) { }

	// RVA: 0x6B5A910 Offset: 0x6B5A910 VA: 0x6B5A910
	private void RemoveArgs(int startIndex, int endIndex) { }

	// RVA: 0x6B5A7A0 Offset: 0x6B5A7A0 VA: 0x6B5A7A0
	public BHBCEDEGICE get_UserCustomEventItem() { }

	// RVA: 0x6B5AE20 Offset: 0x6B5AE20 VA: 0x6B5AE20
	public string GetEventName() { }

	// RVA: 0x6B5AED0 Offset: 0x6B5AED0 VA: 0x6B5AED0
	public string GetParamName(int index) { }

	// RVA: 0x6B5AFF4 Offset: 0x6B5AFF4 VA: 0x6B5AFF4
	public string GetParamType(int index) { }

	// RVA: 0x6B5B118 Offset: 0x6B5B118 VA: 0x6B5B118
	public bool CheckLegality() { }

	// RVA: 0x6B5B2DC Offset: 0x6B5B2DC VA: 0x6B5B2DC
	public DispatchUserCustomEventRefValue Clone(BlockData owner, GraphData graphData) { }

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData, BlockData owner) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FA0A8 Offset: 0x78FA0A8 VA: 0x78FA0A8
	|-DispatchUserCustomEventRefValue.Deserialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FABCC Offset: 0x78FABCC VA: 0x78FABCC
	|-DispatchUserCustomEventRefValue.Serialize<object>
	*/
}
