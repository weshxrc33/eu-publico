// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameQuickChatV2 : CSVBaseData, IGetId // TypeDefIndex: 11581
{

	// Fields
	public uint[] MatchMode; // 0x10
	public uint[] GameMode; // 0x18
	public string SmartBubbleKey; // 0x20
	public string TeammatesKey; // 0x28
	public ResourceID SmartBubbleIcon; // 0x30
	public float param2; // 0x34
	public uint Sort; // 0x38
	public float param1; // 0x3C
	public uint Priority; // 0x40
	public uint AutoMark; // 0x44
	public uint id; // 0x48
	public uint type; // 0x4C
	public float SmartBubbleDuration; // 0x50
	public float TeamBroadCD; // 0x54
	public float CD; // 0x58
	public float param3; // 0x5C
	public uint ChatID; // 0x60
	public float SoundDistance; // 0x64
	public uint AutoPlay; // 0x68

	// Methods

	// RVA: 0x4B3EF14 Offset: 0x4B3EF14 VA: 0x4B3EF14 Slot: 14
	public uint GetId() { }

	// RVA: 0x4B3EF6C Offset: 0x4B3EF6C VA: 0x4B3EF6C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4B3EFC4 Offset: 0x4B3EFC4 VA: 0x4B3EFC4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4B3F01C Offset: 0x4B3F01C VA: 0x4B3F01C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4B3F350 Offset: 0x4B3F350 VA: 0x4B3F350
	public void .ctor() { }

	// RVA: 0x4B3F3D8 Offset: 0x4B3F3D8 VA: 0x4B3F3D8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4B3F3E0 Offset: 0x4B3F3E0 VA: 0x4B3F3E0
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4B3F3E8 Offset: 0x4B3F3E8 VA: 0x4B3F3E8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
