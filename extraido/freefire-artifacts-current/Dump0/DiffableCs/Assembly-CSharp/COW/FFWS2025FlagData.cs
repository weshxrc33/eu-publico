// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FFWS2025FlagData : CSVBaseData, IGetId // TypeDefIndex: 11462
{

	// Fields
	public string NotificationIcon; // 0x10
	public string TweenTipTexture; // 0x18
	public string MapFlag; // 0x20
	public uint Flag_id; // 0x28
	public ResourceID TrophyFlag; // 0x2C
	public float uvy; // 0x30
	public ResourceID WorldFlag; // 0x34
	public float uvx; // 0x38

	// Methods

	// RVA: 0x4886814 Offset: 0x4886814 VA: 0x4886814 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4886870 Offset: 0x4886870 VA: 0x4886870 Slot: 14
	public uint GetId() { }

	// RVA: 0x48868C8 Offset: 0x48868C8 VA: 0x48868C8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4886920 Offset: 0x4886920 VA: 0x4886920 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4886978 Offset: 0x4886978 VA: 0x4886978 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4886B58 Offset: 0x4886B58 VA: 0x4886B58
	public void .ctor() { }

	// RVA: 0x4886BE0 Offset: 0x4886BE0 VA: 0x4886BE0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4886C2C Offset: 0x4886C2C VA: 0x4886C2C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4886C34 Offset: 0x4886C34 VA: 0x4886C34
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4886C3C Offset: 0x4886C3C VA: 0x4886C3C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
