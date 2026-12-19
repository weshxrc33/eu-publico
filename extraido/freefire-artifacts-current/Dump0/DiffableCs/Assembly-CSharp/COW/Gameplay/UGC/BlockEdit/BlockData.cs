// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class BlockData // TypeDefIndex: 33619
{

	// Fields
	public float positionX; // 0x10
	public float positionY; // 0x14
	public string id; // 0x18
	public string blockName; // 0x20
	public List<BodyData> bodies; // 0x28
	public List<ValueData> values; // 0x30
	public BlockDefine BlockDefine; // 0x38
	public BlockEditContext Context; // 0x40
	public IBlockDataContainer Parent; // 0x48
	public GraphData Graph; // 0x50
	public bool Enabled; // 0x58
	public object UserRef; // 0x60
	private string mBlockDescKey; // 0x68
	public TypeInfo ReturnType; // 0x70
	public Action OnTypeUpdated; // 0x78
	public Action OnAvailableUpdated; // 0x80
	public int ChildrenBlockCount; // 0x88
	public bool WasAvailable; // 0x8C
	public bool IsAvailable; // 0x8D
	public LEFBKCKAHIG.FBICKHGDLIC ErrorCode; // 0x90

	// Properties
	public string typeName { get; }
	public bool IsInGraph { get; }
	public string BlockDescKey { get; }
	public UGCBlockConfigData ConfigData { get; }

	// Methods

	// RVA: 0x59F8EF4 Offset: 0x59F8EF4 VA: 0x59F8EF4
	public string get_typeName() { }

	// RVA: 0x59F9F98 Offset: 0x59F9F98 VA: 0x59F9F98
	public bool get_IsInGraph() { }

	// RVA: 0x59F9FF8 Offset: 0x59F9FF8 VA: 0x59F9FF8
	public bool GetEnabledInHierarchy() { }

	// RVA: 0x59FA1C0 Offset: 0x59FA1C0 VA: 0x59FA1C0
	public string get_BlockDescKey() { }

	// RVA: 0x59FA260 Offset: 0x59FA260 VA: 0x59FA260
	public UGCBlockConfigData get_ConfigData() { }

	// RVA: 0x59FA2C0 Offset: 0x59FA2C0 VA: 0x59FA2C0
	public void .ctor(BlockEditContext context) { }

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D5E40 Offset: 0x78D5E40 VA: 0x78D5E40
	|-BlockData.Deserialize<object>
	*/

	// RVA: 0x59FA304 Offset: 0x59FA304 VA: 0x59FA304
	private void TryRedirectTemplateEntityGetterValue() { }

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D75B4 Offset: 0x78D75B4 VA: 0x78D75B4
	|-BlockData.Serialize<object>
	*/

	// RVA: 0x59FA46C Offset: 0x59FA46C VA: 0x59FA46C
	public HJOMBGEIKCP ToExportProtoData() { }

	// RVA: 0x59FBF8C Offset: 0x59FBF8C VA: 0x59FBF8C
	public BlockData Clone(IBlockDataContainer parent, GraphData graphData) { }

	// RVA: 0x59F44E4 Offset: 0x59F44E4 VA: 0x59F44E4
	public BlockData CloneForCopy(GraphData targetGraph, bool redirectRefs) { }

	// RVA: 0x59FC75C Offset: 0x59FC75C VA: 0x59FC75C
	public BlockData CloneWithoutClearLocalVarCache(IBlockDataContainer parent, GraphData graphData) { }

	// RVA: 0x59FC0D4 Offset: 0x59FC0D4 VA: 0x59FC0D4
	internal BlockData InternalClone(IBlockDataContainer parent, GraphData graphData) { }

	// RVA: 0x59FCFE8 Offset: 0x59FCFE8 VA: 0x59FCFE8
	public void RegisterLocalVar(GraphData graphData) { }

	// RVA: 0x59FD590 Offset: 0x59FD590 VA: 0x59FD590
	public void UnregisterLocalVar(GraphData graphData) { }

	// RVA: 0x59FDA5C Offset: 0x59FDA5C VA: 0x59FDA5C
	public bool InitByDefine() { }

	// RVA: -1 Offset: -1
	public bool UpdateSelf<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D8978 Offset: 0x78D8978 VA: 0x78D8978
	|-BlockData.UpdateSelf<object>
	|
	|-RVA: 0x78D8E80 Offset: 0x78D8E80 VA: 0x78D8E80
	|-BlockData.UpdateSelf<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void UpdateRecursively<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D8120 Offset: 0x78D8120 VA: 0x78D8120
	|-BlockData.UpdateRecursively<object>
	|
	|-RVA: 0x78D835C Offset: 0x78D835C VA: 0x78D835C
	|-BlockData.UpdateRecursively<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void UpdateSelfAndParent<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D95A4 Offset: 0x78D95A4 VA: 0x78D95A4
	|-BlockData.UpdateSelfAndParent<object>
	|
	|-RVA: 0x78D96A0 Offset: 0x78D96A0 VA: 0x78D96A0
	|-BlockData.UpdateSelfAndParent<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public bool StopUpdateBodiesIf<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D8008 Offset: 0x78D8008 VA: 0x78D8008
	|-BlockData.StopUpdateBodiesIf<object>
	|
	|-RVA: 0x78D8010 Offset: 0x78D8010 VA: 0x78D8010
	|-BlockData.StopUpdateBodiesIf<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public bool StopUpdateValuesIf<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D8018 Offset: 0x78D8018 VA: 0x78D8018
	|-BlockData.StopUpdateValuesIf<object>
	|
	|-RVA: 0x78D809C Offset: 0x78D809C VA: 0x78D809C
	|-BlockData.StopUpdateValuesIf<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x59FE22C Offset: 0x59FE22C VA: 0x59FE22C
	private bool ShouldSkipEnumObsoleteCheck(string enumType) { }

	// RVA: 0x59FE30C Offset: 0x59FE30C VA: 0x59FE30C
	public void UpdateCount() { }

	// RVA: 0x59FE3A4 Offset: 0x59FE3A4 VA: 0x59FE3A4
	private void UpdateForValuesChanged() { }

	// RVA: 0x5A000B0 Offset: 0x5A000B0 VA: 0x5A000B0
	public void CheckCollectSceneEntityRef(EditorMiscData miscData) { }

	// RVA: 0x5A00490 Offset: 0x5A00490 VA: 0x5A00490
	public void CheckBlockDataWithCollectCondition(CollectBlockWithConditionContext context) { }

	// RVA: 0x5A006A0 Offset: 0x5A006A0 VA: 0x5A006A0
	public bool CheckLegality() { }

	// RVA: 0x5A01F38 Offset: 0x5A01F38 VA: 0x5A01F38
	public bool CheckLocalVarInDefineRange(string defineId, bool isParent, bool avoidCheckingBrother = false) { }

	// RVA: 0x5A02788 Offset: 0x5A02788 VA: 0x5A02788
	private bool IsLoopAPIWithVarDefine(string typeString) { }

	// RVA: 0x5A02868 Offset: 0x5A02868 VA: 0x5A02868
	public int GetSectionSplicingCount() { }

	// RVA: 0x59FFD90 Offset: 0x59FFD90 VA: 0x59FFD90
	public BlockData GetRootParent() { }

	// RVA: 0x5A02B68 Offset: 0x5A02B68 VA: 0x5A02B68
	public void AddField(ValueData target, int index, int bodyIndex) { }

	// RVA: 0x5A031B8 Offset: 0x5A031B8 VA: 0x5A031B8
	public void RemoveField(int index, int bodyIndex) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33617
{

	// Fields
	public static readonly BlockData.<>c <>9; // 0x0
	public static Func<ValueData, int> <>9__33_0; // 0x8

	// Methods

	// RVA: 0x5A0375C Offset: 0x5A0375C VA: 0x5A0375C
	private static void .cctor() { }

	// RVA: 0x5A037C0 Offset: 0x5A037C0 VA: 0x5A037C0
	public void .ctor() { }

	// RVA: 0x5A037C8 Offset: 0x5A037C8 VA: 0x5A037C8
	internal int <ToExportProtoData>b__33_0(ValueData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass48_0 // TypeDefIndex: 33618
{

	// Fields
	public BlockData <>4__this; // 0x10
	public int widgetInputIndex1; // 0x18

	// Methods

	// RVA: 0x59FFCF0 Offset: 0x59FFCF0 VA: 0x59FFCF0
	public void .ctor() { }

	// RVA: 0x5A037EC Offset: 0x5A037EC VA: 0x5A037EC
	internal bool <UpdateForValuesChanged>b__0(UGCHudWidgetIndexInfo item) { }
}
