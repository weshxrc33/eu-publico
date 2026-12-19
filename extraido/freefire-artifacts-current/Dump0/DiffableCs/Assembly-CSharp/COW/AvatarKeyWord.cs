// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarKeyWord : CSVBaseData, IGetId // TypeDefIndex: 11253
{

	// Fields
	public uint AvatarId; // 0x10
	public string Keywords; // 0x18
	public string KeywordChinese; // 0x20

	// Methods

	// RVA: 0x43E87AC Offset: 0x43E87AC VA: 0x43E87AC Slot: 14
	public uint GetId() { }

	// RVA: 0x43E8804 Offset: 0x43E8804 VA: 0x43E8804 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x43E885C Offset: 0x43E885C VA: 0x43E885C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x43E88B4 Offset: 0x43E88B4 VA: 0x43E88B4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43E8988 Offset: 0x43E8988 VA: 0x43E8988
	public void .ctor() { }

	// RVA: 0x43E8A10 Offset: 0x43E8A10 VA: 0x43E8A10
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x43E8A18 Offset: 0x43E8A18 VA: 0x43E8A18
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x43E8A20 Offset: 0x43E8A20 VA: 0x43E8A20
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
