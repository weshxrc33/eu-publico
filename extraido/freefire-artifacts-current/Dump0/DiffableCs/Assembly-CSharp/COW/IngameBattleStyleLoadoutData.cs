// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IngameBattleStyleLoadoutData : CSVBaseData, IGetId // TypeDefIndex: 11555
{

	// Fields
	public uint PrimaryKey; // 0x10
	public uint ID; // 0x14
	public uint Mode; // 0x18
	public uint[] AbilityID; // 0x20
	public string HudIcon; // 0x28
	public string DescKey; // 0x30
	public string NameKey; // 0x38
	public string LobbyIcon; // 0x40
	public string BrDescKey; // 0x48
	public string CsDescKey; // 0x50
	public ResourceID EquipEffect; // 0x58
	public string BgIcon; // 0x60
	public string HudTipsKey; // 0x68
	public ResourceID BgEffect; // 0x70

	// Methods

	// RVA: 0x49C770C Offset: 0x49C770C VA: 0x49C770C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49C7768 Offset: 0x49C7768 VA: 0x49C7768 Slot: 14
	public uint GetId() { }

	// RVA: 0x49C77C0 Offset: 0x49C77C0 VA: 0x49C77C0 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x49C7830 Offset: 0x49C7830 VA: 0x49C7830 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x49C7C48 Offset: 0x49C7C48 VA: 0x49C7C48 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49C7F04 Offset: 0x49C7F04 VA: 0x49C7F04
	public void .ctor() { }

	// RVA: 0x49C7F8C Offset: 0x49C7F8C VA: 0x49C7F8C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49C7FD8 Offset: 0x49C7FD8 VA: 0x49C7FD8
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x49C7FE0 Offset: 0x49C7FE0 VA: 0x49C7FE0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x49C7FE8 Offset: 0x49C7FE8 VA: 0x49C7FE8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
