// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class HudEventDefineData // TypeDefIndex: 33636
{

	// Fields
	public BlockEditContext Context; // 0x10
	protected BlockData m_BlockData; // 0x18
	protected int m_WidgetId; // 0x20
	protected string m_TypeName; // 0x28
	protected string m_WidgetName; // 0x30
	protected int m_LogicEntityType; // 0x38
	public string graphId; // 0x40

	// Properties
	public GraphData Graph { get; }
	public string WidgetName { get; }
	public int WidgetId { get; set; }
	public int LogicEntityType { get; set; }
	public string EntityID { get; }
	public BlockData EventData { get; set; }
	public string TypeName { get; }

	// Methods

	// RVA: 0x5A0C9F4 Offset: 0x5A0C9F4 VA: 0x5A0C9F4
	public GraphData get_Graph() { }

	// RVA: 0x5A0CBC4 Offset: 0x5A0CBC4 VA: 0x5A0CBC4
	public string get_WidgetName() { }

	// RVA: 0x5A0C528 Offset: 0x5A0C528 VA: 0x5A0C528
	public int get_WidgetId() { }

	// RVA: 0x5A0CDF8 Offset: 0x5A0CDF8 VA: 0x5A0CDF8
	public void set_WidgetId(int value) { }

	// RVA: 0x5A0CE64 Offset: 0x5A0CE64 VA: 0x5A0CE64
	public int get_LogicEntityType() { }

	// RVA: 0x5A0CEC4 Offset: 0x5A0CEC4 VA: 0x5A0CEC4
	public void set_LogicEntityType(int value) { }

	// RVA: 0x5A0CF30 Offset: 0x5A0CF30 VA: 0x5A0CF30
	public string get_EntityID() { }

	// RVA: 0x5A0D054 Offset: 0x5A0D054 VA: 0x5A0D054
	public BlockData get_EventData() { }

	// RVA: 0x5A0D0B4 Offset: 0x5A0D0B4 VA: 0x5A0D0B4
	public void set_EventData(BlockData value) { }

	// RVA: 0x5A0D14C Offset: 0x5A0D14C VA: 0x5A0D14C
	public string get_TypeName() { }

	// RVA: 0x5A0D1AC Offset: 0x5A0D1AC VA: 0x5A0D1AC
	public void .ctor(BlockEditContext context) { }

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData, BlockData owner) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795C9A0 Offset: 0x795C9A0 VA: 0x795C9A0
	|-HudEventDefineData.Deserialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795CE44 Offset: 0x795CE44 VA: 0x795CE44
	|-HudEventDefineData.Serialize<object>
	*/

	// RVA: 0x5A0D1E0 Offset: 0x5A0D1E0 VA: 0x5A0D1E0
	public HudEventDefineData Clone(BlockData owner, GraphData graphData) { }

	// RVA: 0x5A0D2EC Offset: 0x5A0D2EC VA: 0x5A0D2EC
	public int GetHudEventType() { }

	[CompilerGenerated]
	// RVA: 0x5A0D438 Offset: 0x5A0D438 VA: 0x5A0D438
	private bool <get_WidgetName>b__10_0(UGCHudEventBlockInfo x) { }
}
