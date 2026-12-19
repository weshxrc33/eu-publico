// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UserCustomEventRefValue // TypeDefIndex: 13860
{

	// Fields
	private BlockEditContext m_Context; // 0x10
	private GraphData m_Graph; // 0x18
	public List<LocalVarDefineData> ParamDefines; // 0x20
	public EUGCUserCustomEventSource EventSource; // 0x28
	private string m_TypeName; // 0x30
	private string m_EventUid; // 0x38
	private BlockData m_BlockData; // 0x40

	// Properties
	public BlockData BlockData { get; set; }
	public string EventUid { get; }
	public BHBCEDEGICE UserCustomEventItem { get; }

	// Methods

	// RVA: 0x6C695F0 Offset: 0x6C695F0 VA: 0x6C695F0
	public BlockData get_BlockData() { }

	// RVA: 0x6C69648 Offset: 0x6C69648 VA: 0x6C69648
	public void set_BlockData(BlockData value) { }

	// RVA: 0x6C696F0 Offset: 0x6C696F0 VA: 0x6C696F0
	public string get_EventUid() { }

	// RVA: 0x6C69748 Offset: 0x6C69748 VA: 0x6C69748
	public void .ctor(BlockEditContext context) { }

	// RVA: 0x6C697F0 Offset: 0x6C697F0 VA: 0x6C697F0
	public void .ctor(BlockEditContext context, BlockData blockData, string eventUid, GraphData graph, EUGCUserCustomEventSource eventSource) { }

	// RVA: 0x6C698F4 Offset: 0x6C698F4 VA: 0x6C698F4
	public void RegenerateParamDefine(bool isConstructingData) { }

	// RVA: 0x6C69F18 Offset: 0x6C69F18 VA: 0x6C69F18
	private void RemoveParamDefines(int startIndex, int endIndex) { }

	// RVA: 0x6C69DA8 Offset: 0x6C69DA8 VA: 0x6C69DA8
	public BHBCEDEGICE get_UserCustomEventItem() { }

	// RVA: 0x6C6A324 Offset: 0x6C6A324 VA: 0x6C6A324
	public string GetEventName() { }

	// RVA: 0x6C6A3D4 Offset: 0x6C6A3D4 VA: 0x6C6A3D4
	public string GetParamName(int index) { }

	// RVA: 0x6C6A4F8 Offset: 0x6C6A4F8 VA: 0x6C6A4F8
	public string GetParamType(int index) { }

	// RVA: 0x6C6A61C Offset: 0x6C6A61C VA: 0x6C6A61C
	public bool CheckLegality() { }

	// RVA: 0x6C6A7E4 Offset: 0x6C6A7E4 VA: 0x6C6A7E4
	public UserCustomEventRefValue Clone(BlockData owner, GraphData graphData) { }

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData, BlockData owner) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EF3EC Offset: 0x79EF3EC VA: 0x79EF3EC
	|-UserCustomEventRefValue.Deserialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EFD84 Offset: 0x79EFD84 VA: 0x79EFD84
	|-UserCustomEventRefValue.Serialize<object>
	*/
}
