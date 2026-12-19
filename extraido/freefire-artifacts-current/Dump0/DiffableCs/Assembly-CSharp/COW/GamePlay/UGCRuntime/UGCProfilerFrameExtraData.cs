// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
[Serializable]
public class UGCProfilerFrameExtraData // TypeDefIndex: 38237
{

	// Fields
	public ProfilerEntityInfo[] addEntityData; // 0x10
	public ProfilerEntityInfo[] removeEntityData; // 0x18
	public ProfilerGraphInfo[] graphData; // 0x20
	public ProfilerCodeInfo[] dispatch2ServerData; // 0x28
	public long gcAllocatedBytes; // 0x30
	public int entityTotalCount; // 0x38
	public ProfilerTypeInfo[] entityTypeData; // 0x40
	public int sceneDrawCalls; // 0x48
	public float physicsCostMs; // 0x4C
	public int triangleCount; // 0x50
	public int effectCount; // 0x54
	public int particleCount; // 0x58
	public long totalUsedBytes; // 0x60
	public int graphCount; // 0x68
	public int ruleCount; // 0x6C
	public int functionCount; // 0x70
	public int eventCount; // 0x74
	public int dirtyEntityCount; // 0x78
	public int dirtyPropertyCount; // 0x7C
	public int syncBatchCount; // 0x80

	// Methods

	// RVA: 0x6EE904C Offset: 0x6EE904C VA: 0x6EE904C
	public void .ctor() { }
}
