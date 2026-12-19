// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCLogicEntityLinkInfo // TypeDefIndex: 38318
{

	// Fields
	public UGCRuntime ugcRuntime; // 0x10
	public string entityID; // 0x18
	public long entityBridgingType; // 0x20
	public string archTypeID; // 0x28

	// Methods

	// RVA: 0x6F69504 Offset: 0x6F69504 VA: 0x6F69504
	public UGCLogicEntityLinkInfo Create(UGCRuntime ugcRuntime, string entityRefID, long[] componentsRefID) { }

	// RVA: 0x6F69760 Offset: 0x6F69760 VA: 0x6F69760
	public UGCLogicEntityLinkInfo CreateForTarget(UGCRuntime ugcRuntime, string targetEntityID, UGCLogicEntity prefabEntity) { }

	// RVA: 0x6F699E8 Offset: 0x6F699E8 VA: 0x6F699E8
	public UGCLogicEntityInternal FindLinkTarget() { }

	// RVA: 0x6F69B78 Offset: 0x6F69B78 VA: 0x6F69B78
	public void .ctor() { }
}
