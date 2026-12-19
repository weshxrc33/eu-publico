// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClanLuckyBagConfigData : CSVBaseData // TypeDefIndex: 11317
{

	// Fields
	public const string PRIMARYKEY = "key";
	public uint EffectiveHours; // 0x10
	public uint MaxDrawNumPerDay; // 0x14
	public uint MaxBagsPerClan; // 0x18
	public uint GuildTokenItemID; // 0x1C
	public uint FreezeHours; // 0x20

	// Methods

	// RVA: 0x45194C8 Offset: 0x45194C8 VA: 0x45194C8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4519548 Offset: 0x4519548 VA: 0x4519548 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4519708 Offset: 0x4519708 VA: 0x4519708
	public void .ctor() { }

	// RVA: 0x4519790 Offset: 0x4519790 VA: 0x4519790
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x45197DC Offset: 0x45197DC VA: 0x45197DC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
