// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLogicEntityBridgingMgr // TypeDefIndex: 32842
{

	// Fields
	private Dictionary<string, IUGCLogicEntityBridging> m_logicEntityBridgingMap; // 0x10

	// Methods

	// RVA: 0x57652A8 Offset: 0x57652A8 VA: 0x57652A8
	public void Destroy() { }

	// RVA: 0x5765524 Offset: 0x5765524 VA: 0x5765524
	public IUGCLogicEntityBridging CreateBridging(string typeName, string entityID, SceneEditObjectBase editObj) { }

	// RVA: 0x5765864 Offset: 0x5765864 VA: 0x5765864
	public void RemoveBridging(string entityID) { }

	// RVA: 0x57659F4 Offset: 0x57659F4 VA: 0x57659F4
	public void InitializeUGCLogicEntityRepDataItem(string entityID, OJHNAENLBIO entityData) { }

	// RVA: 0x5766134 Offset: 0x5766134 VA: 0x5766134
	private void RemoveEmptyLevelObjectIDRepItems(UGCRuntime ugcRuntime, UGCEntityRepData entityRepData) { }

	// RVA: 0x576666C Offset: 0x576666C VA: 0x576666C
	public IUGCLogicEntityBridging GetBridging(string entityID) { }

	// RVA: 0x5766740 Offset: 0x5766740 VA: 0x5766740
	public void .ctor() { }
}
