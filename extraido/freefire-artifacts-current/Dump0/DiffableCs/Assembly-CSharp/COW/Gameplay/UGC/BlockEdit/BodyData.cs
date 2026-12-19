// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class BodyData : IBlockDataContainer // TypeDefIndex: 33624
{

	// Fields
	public List<BlockData> actions; // 0x10
	public List<ValueData> values; // 0x18
	public BlockEditContext Context; // 0x20
	public ProcessBlockBodyDefine BodyDefine; // 0x28
	public BlockData Owner; // 0x30
	public GraphData Graph; // 0x38
	public object UserRef; // 0x40

	// Methods

	// RVA: 0x59FDF0C Offset: 0x59FDF0C VA: 0x59FDF0C
	public void .ctor(BlockEditContext context) { }

	// RVA: 0x59FDFB4 Offset: 0x59FDFB4 VA: 0x59FDFB4
	public bool InitByDefine() { }

	// RVA: -1 Offset: -1 Slot: 10
	public virtual bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DD7EC Offset: 0x78DD7EC VA: 0x78DD7EC
	|-BodyData.Deserialize<object>
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public virtual bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DE508 Offset: 0x78DE508 VA: 0x78DE508
	|-BodyData.Serialize<object>
	*/

	// RVA: 0x59FB870 Offset: 0x59FB870 VA: 0x59FB870
	public HJOMBGEIKCP ToExportProtoData() { }

	// RVA: 0x59FCAFC Offset: 0x59FCAFC VA: 0x59FCAFC
	internal BodyData Clone(BlockData owner, ProcessBlockBodyDefine bodyDefine, GraphData graphData) { }

	// RVA: 0x59FD3D8 Offset: 0x59FD3D8 VA: 0x59FD3D8
	public void RegisterLocalVar(GraphData graphData) { }

	// RVA: 0x59FD97C Offset: 0x59FD97C VA: 0x59FD97C
	public void UnregisterLocalVar(GraphData graphData) { }

	// RVA: 0x5A03EE4 Offset: 0x5A03EE4 VA: 0x5A03EE4 Slot: 4
	public BlockData GetOwner() { }

	// RVA: 0x59FC84C Offset: 0x59FC84C VA: 0x59FC84C Slot: 5
	public int GetChildIndex(BlockData blockData) { }

	[IDTag(0)]
	// RVA: 0x59FC900 Offset: 0x59FC900 VA: 0x59FC900 Slot: 6
	public bool AddBlockData(BlockData blockData, int index, bool doRegistering = false) { }

	[IDTag(0)]
	// RVA: 0x5A03F44 Offset: 0x5A03F44 VA: 0x5A03F44 Slot: 7
	public bool RemoveBlockData(BlockData blockData, bool doUnregistering = false) { }

	[IDTag(1)]
	// RVA: 0x5A0401C Offset: 0x5A0401C VA: 0x5A0401C Slot: 8
	public bool AddBlockData(BlockRecord record) { }

	[IDTag(1)]
	// RVA: 0x5A0425C Offset: 0x5A0425C VA: 0x5A0425C Slot: 9
	public bool RemoveBlockData(BlockRecord record) { }

	// RVA: -1 Offset: -1
	public bool UpdateSelf<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DF148 Offset: 0x78DF148 VA: 0x78DF148
	|-BodyData.UpdateSelf<object>
	|
	|-RVA: 0x78DF248 Offset: 0x78DF248 VA: 0x78DF248
	|-BodyData.UpdateSelf<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void UpdateRecursively<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DE894 Offset: 0x78DE894 VA: 0x78DE894
	|-BodyData.UpdateRecursively<object>
	|
	|-RVA: 0x78DEC24 Offset: 0x78DEC24 VA: 0x78DEC24
	|-BodyData.UpdateRecursively<__Il2CppFullySharedGenericType>
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33623
{

	// Fields
	public static readonly BodyData.<>c <>9; // 0x0
	public static Func<ValueData, int> <>9__11_0; // 0x8

	// Methods

	// RVA: 0x5A043AC Offset: 0x5A043AC VA: 0x5A043AC
	private static void .cctor() { }

	// RVA: 0x5A04410 Offset: 0x5A04410 VA: 0x5A04410
	public void .ctor() { }

	// RVA: 0x5A04418 Offset: 0x5A04418 VA: 0x5A04418
	internal int <ToExportProtoData>b__11_0(ValueData item) { }
}
