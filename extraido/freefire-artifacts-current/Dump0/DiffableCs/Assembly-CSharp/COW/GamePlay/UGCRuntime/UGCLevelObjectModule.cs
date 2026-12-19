// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCLevelObjectModule : IUGCModule // TypeDefIndex: 38407
{

	// Fields
	private UGCRuntime ugcRuntime; // 0x10
	private UGCEntityDataStore entityModule; // 0x18
	private Dictionary<int, string> itemIDToTypeName; // 0x20

	// Methods

	// RVA: 0x6FD1404 Offset: 0x6FD1404 VA: 0x6FD1404
	public UGCLevelObjectModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6FD147C Offset: 0x6FD147C VA: 0x6FD147C Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x6FD1650 Offset: 0x6FD1650 VA: 0x6FD1650 Slot: 6
	public void Destroy() { }

	// RVA: 0x6FD16B8 Offset: 0x6FD16B8 VA: 0x6FD16B8 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6FD171C Offset: 0x6FD171C VA: 0x6FD171C
	public int UGCTypeNameToSceneEditItemID(string typeName) { }

	// RVA: 0x6FD18E8 Offset: 0x6FD18E8 VA: 0x6FD18E8
	public string SceneEditItemIDToUGCTypeName(int itemID) { }

	// RVA: 0x6FD19EC Offset: 0x6FD19EC VA: 0x6FD19EC
	public UGCLogicEntity CreateUGCLevelObject(int itemID, string ugcEntityID, string subLevelGUID, Func<int, string, long, UGCEntityDataStore, bool> prepareDataFunc) { }

	// RVA: 0x6FD2044 Offset: 0x6FD2044 VA: 0x6FD2044
	public void RemoveUGCLevelObject(UGCLogicEntity entityToDelete) { }

	// RVA: 0x6FD20DC Offset: 0x6FD20DC VA: 0x6FD20DC
	public UGCLogicEntity CloneUGCLevelObjectWithoutAwake(UGCLogicEntity entityToClone) { }

	// RVA: 0x6FD26A4 Offset: 0x6FD26A4 VA: 0x6FD26A4
	public void .ctor() { }
}
