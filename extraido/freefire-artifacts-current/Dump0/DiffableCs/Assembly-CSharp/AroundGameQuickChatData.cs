// Dll : Assembly-CSharp.dll
// Namespace: 
public class AroundGameQuickChatData : CSVBaseData, IGetId // TypeDefIndex: 7
{

	// Fields
	public uint Id; // 0x10
	public string MessageKey; // 0x18
	public string GameModeCategory; // 0x20
	public uint Sort; // 0x28

	// Methods

	// RVA: 0x1538014 Offset: 0x1538014 VA: 0x1538014 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x1538160 Offset: 0x1538160 VA: 0x1538160 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153816C Offset: 0x153816C VA: 0x153816C Slot: 14
	public uint GetId() { }

	// RVA: 0x1538174 Offset: 0x1538174 VA: 0x1538174
	public void .ctor() { }
}
