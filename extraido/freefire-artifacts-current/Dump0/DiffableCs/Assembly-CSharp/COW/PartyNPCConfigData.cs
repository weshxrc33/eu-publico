// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class PartyNPCConfigData : CSVBaseData // TypeDefIndex: 11732
{

	// Fields
	[CompilerGenerated]
	private uint <NPCID>k__BackingField; // 0x10
	[CompilerGenerated]
	private uint <CharID>k__BackingField; // 0x14
	[CompilerGenerated]
	private string <CharName>k__BackingField; // 0x18
	[CompilerGenerated]
	private uint <CharSuit>k__BackingField; // 0x20
	[CompilerGenerated]
	private ResourceID <ActionID>k__BackingField; // 0x24
	[CompilerGenerated]
	private bool <IsInteractive>k__BackingField; // 0x28
	[CompilerGenerated]
	private uint <DialogID>k__BackingField; // 0x2C

	// Properties
	public uint NPCID { get; set; }
	public uint CharID { get; set; }
	public string CharName { get; set; }
	public uint CharSuit { get; set; }
	public ResourceID ActionID { get; set; }
	public bool IsInteractive { get; set; }
	public uint DialogID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4DE527C Offset: 0x4DE527C VA: 0x4DE527C
	public uint get_NPCID() { }

	[CompilerGenerated]
	// RVA: 0x4DE5284 Offset: 0x4DE5284 VA: 0x4DE5284
	private void set_NPCID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DE528C Offset: 0x4DE528C VA: 0x4DE528C
	public uint get_CharID() { }

	[CompilerGenerated]
	// RVA: 0x4DE5294 Offset: 0x4DE5294 VA: 0x4DE5294
	private void set_CharID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DE529C Offset: 0x4DE529C VA: 0x4DE529C
	public string get_CharName() { }

	[CompilerGenerated]
	// RVA: 0x4DE52A4 Offset: 0x4DE52A4 VA: 0x4DE52A4
	private void set_CharName(string value) { }

	[CompilerGenerated]
	// RVA: 0x4DE52AC Offset: 0x4DE52AC VA: 0x4DE52AC
	public uint get_CharSuit() { }

	[CompilerGenerated]
	// RVA: 0x4DE52B4 Offset: 0x4DE52B4 VA: 0x4DE52B4
	private void set_CharSuit(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DE52BC Offset: 0x4DE52BC VA: 0x4DE52BC
	public ResourceID get_ActionID() { }

	[CompilerGenerated]
	// RVA: 0x4DE52C4 Offset: 0x4DE52C4 VA: 0x4DE52C4
	private void set_ActionID(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x4DE52CC Offset: 0x4DE52CC VA: 0x4DE52CC
	public bool get_IsInteractive() { }

	[CompilerGenerated]
	// RVA: 0x4DE52D4 Offset: 0x4DE52D4 VA: 0x4DE52D4
	private void set_IsInteractive(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4DE52DC Offset: 0x4DE52DC VA: 0x4DE52DC
	public uint get_DialogID() { }

	[CompilerGenerated]
	// RVA: 0x4DE52E4 Offset: 0x4DE52E4 VA: 0x4DE52E4
	private void set_DialogID(uint value) { }

	// RVA: 0x4DE52EC Offset: 0x4DE52EC VA: 0x4DE52EC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DE5360 Offset: 0x4DE5360 VA: 0x4DE5360 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DE55F0 Offset: 0x4DE55F0 VA: 0x4DE55F0
	public static PartyNPCConfigData GetDataByCharID(uint charID) { }

	// RVA: 0x4DE5850 Offset: 0x4DE5850 VA: 0x4DE5850
	public void .ctor() { }

	// RVA: 0x4DE58D8 Offset: 0x4DE58D8 VA: 0x4DE58D8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DE5924 Offset: 0x4DE5924 VA: 0x4DE5924
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
