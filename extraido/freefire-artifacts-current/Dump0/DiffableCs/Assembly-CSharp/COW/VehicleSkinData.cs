// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VehicleSkinData : CSVBaseData, IEventContext // TypeDefIndex: 11346
{

	// Fields
	public static bool LocIdxSerialized; // 0x0
	public uint nameId; // 0x10
	public string PropertyDescription; // 0x18
	public ResourceID OverdriveSkin; // 0x20
	public ResourceID OverdriveSkinSound2D; // 0x24
	public ResourceID OverdriveSkinSound3D; // 0x28
	public ResourceID PreviewHorseMoveEffect; // 0x2C
	public ResourceID HorseMoveEffect; // 0x30
	public uint NewMatType; // 0x34
	public uint VehicleID; // 0x38
	public uint basedConfigID; // 0x3C
	public ResourceID HorseMoveEndSound; // 0x40
	public uint sortId; // 0x44
	public ResourceID previewAnim; // 0x48
	public ResourceID inGameWithEffectRes; // 0x4C
	public ResourceID inGameRes; // 0x50
	public ResourceID previewRes; // 0x54
	public ResourceID PreviewOverdriveSkin; // 0x58
	public uint iID; // 0x5C
	public ResourceID HorseMoveStartSound; // 0x60
	public bool IsWithEffect; // 0x64

	// Properties
	public string name { get; }

	// Methods

	// RVA: 0x46292F0 Offset: 0x46292F0 VA: 0x46292F0
	public string get_name() { }

	// RVA: 0x4629380 Offset: 0x4629380 VA: 0x4629380 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x46293DC Offset: 0x46293DC VA: 0x46293DC
	public bool IsNewMatType() { }

	// RVA: 0x462943C Offset: 0x462943C VA: 0x462943C Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x4629D9C Offset: 0x4629D9C VA: 0x4629D9C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x462A154 Offset: 0x462A154 VA: 0x462A154
	public void .ctor() { }

	// RVA: 0x462A1F4 Offset: 0x462A1F4 VA: 0x462A1F4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x462A240 Offset: 0x462A240 VA: 0x462A240
	public bool <>iFixBaseProxy_AfterParseData() { }

	// RVA: 0x462A248 Offset: 0x462A248 VA: 0x462A248
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
