// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class ABLevelObjectInfo // TypeDefIndex: 716
{

	// Fields
	public int GoInfoIndex; // 0x10

	// Methods

	// RVA: 0x62BCB98 Offset: 0x62BCB98 VA: 0x62BCB98
	public static ABLevelObjectInfo CreateInfoDataByType(EABLevelObjectInfoType type) { }

	//  Slot: 4
	public abstract EABLevelObjectInfoType GetABLevelObjectInfoType();

	// RVA: 0x62BCC50 Offset: 0x62BCC50 VA: 0x62BCC50
	public void UnSerializedData(ref BinaryReader reader) { }

	//  Slot: 5
	protected abstract void OnUnSerializedData(ref BinaryReader reader);

	//  Slot: 6
	public abstract void ApplyData(GameObject inst_object);

	//  Slot: 7
	public abstract bool CreateInfo(GameObject level_object);

	// RVA: 0x62BCCBC Offset: 0x62BCCBC VA: 0x62BCCBC
	protected void .ctor() { }
}
