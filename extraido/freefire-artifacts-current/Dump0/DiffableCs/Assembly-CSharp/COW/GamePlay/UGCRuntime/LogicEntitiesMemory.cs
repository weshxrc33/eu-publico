// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class LogicEntitiesMemory // TypeDefIndex: 38302
{

	// Fields
	public Dictionary<string, UGCLogicEntity> pairs; // 0x10
	public List<UGCLogicEntity> cache; // 0x18

	// Methods

	// RVA: 0x6F4F714 Offset: 0x6F4F714 VA: 0x6F4F714
	public LogicEntitiesMemory Create() { }

	// RVA: 0x6F4F83C Offset: 0x6F4F83C VA: 0x6F4F83C
	public void Reset() { }

	// RVA: 0x6F4F9A8 Offset: 0x6F4F9A8 VA: 0x6F4F9A8
	public void Iterator(Action<EntityIndex, UGCLogicEntity> delegate) { }

	// RVA: 0x6F4FC14 Offset: 0x6F4FC14 VA: 0x6F4FC14
	public void Add(UGCLogicEntity logicEntity) { }

	// RVA: 0x6F4FE30 Offset: 0x6F4FE30 VA: 0x6F4FE30
	public void Del(EntityIndex entityIndex) { }

	// RVA: 0x6F4FF54 Offset: 0x6F4FF54 VA: 0x6F4FF54
	public bool Exist(EntityIndex entityIndex) { }

	// RVA: 0x6F4FFF0 Offset: 0x6F4FFF0 VA: 0x6F4FFF0
	public bool TryGet(EntityIndex entityIndex, out UGCLogicEntity logicEntity) { }

	// RVA: 0x6F50140 Offset: 0x6F50140 VA: 0x6F50140
	public bool TryGetByEntityID(string entityID, out UGCLogicEntity logicEntity) { }

	// RVA: 0x6F4F89C Offset: 0x6F4F89C VA: 0x6F4F89C
	public void Clean() { }

	// RVA: 0x6F501EC Offset: 0x6F501EC VA: 0x6F501EC
	public int Length() { }

	// RVA: 0x6F50274 Offset: 0x6F50274 VA: 0x6F50274
	public void .ctor() { }
}
