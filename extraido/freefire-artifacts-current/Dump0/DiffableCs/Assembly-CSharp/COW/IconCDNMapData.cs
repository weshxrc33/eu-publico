// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IconCDNMapData : CSVBaseData, IGetId // TypeDefIndex: 11539
{

	// Fields
	public string IconName; // 0x10
	public string CDNUrl; // 0x18
	public uint ID; // 0x20

	// Methods

	// RVA: 0x49C2E14 Offset: 0x49C2E14 VA: 0x49C2E14 Slot: 14
	public uint GetId() { }

	// RVA: 0x49C2E6C Offset: 0x49C2E6C VA: 0x49C2E6C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49C2EC4 Offset: 0x49C2EC4 VA: 0x49C2EC4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49C2F1C Offset: 0x49C2F1C VA: 0x49C2F1C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49C2FF4 Offset: 0x49C2FF4 VA: 0x49C2FF4
	public void .ctor() { }

	// RVA: 0x49C307C Offset: 0x49C307C VA: 0x49C307C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49C3084 Offset: 0x49C3084 VA: 0x49C3084
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49C308C Offset: 0x49C308C VA: 0x49C308C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
