// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SkyboardData : CSVBaseData, IGetId // TypeDefIndex: 11339
{

	// Fields
	public static bool LocIdxSerialized; // 0x0
	public uint nameId; // 0x10
	public Vector3 HDLobbyPreviewPosition; // 0x14
	public Vector3 HDLobbyPreviewScale; // 0x20
	public Vector3 HDLobbyPreviewAngle; // 0x2C
	public Vector3 HDLobbyInGamePosition; // 0x38
	public Vector3 HDLobbyInGameScale; // 0x44
	public Vector3 HDLobbyInGameAngle; // 0x50
	public ESourceType sourceTypeKey; // 0x5C
	public float skySurfingSpeedDelta; // 0x60
	public float skySurfingMaxHSpeed; // 0x64
	public float skySurfingMinHSpeed; // 0x68
	public ResourceID previewRes; // 0x6C
	public float skySurfingMinVSpeed; // 0x70
	public float skyDivingSpeedDelta; // 0x74
	public float skyDivingMaxHSpeed; // 0x78
	public float skyDivingMinHSpeed; // 0x7C
	public float skyDivingMaxVSpeed; // 0x80
	public float skyDivingMinVSpeed; // 0x84
	public float swimSurfingSpeed; // 0x88
	public uint sortId; // 0x8C
	public ResourceID inGameRes; // 0x90
	public uint NewMatType; // 0x94
	public uint iID; // 0x98
	public float skySurfingMaxVSpeed; // 0x9C
	public bool MAXShow; // 0xA0
	public bool IsWithEffect; // 0xA1
	public bool showHoverboardComponent; // 0xA2

	// Properties
	public string name { get; }

	// Methods

	// RVA: 0x451F9E0 Offset: 0x451F9E0 VA: 0x451F9E0
	public string get_name() { }

	// RVA: 0x451FA70 Offset: 0x451FA70 VA: 0x451FA70 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451FACC Offset: 0x451FACC VA: 0x451FACC Slot: 14
	public uint GetId() { }

	// RVA: 0x451FB24 Offset: 0x451FB24 VA: 0x451FB24 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x451FB7C Offset: 0x451FB7C VA: 0x451FB7C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x451FBD4 Offset: 0x451FBD4 VA: 0x451FBD4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4520048 Offset: 0x4520048 VA: 0x4520048
	public void .ctor() { }

	// RVA: 0x45200D0 Offset: 0x45200D0 VA: 0x45200D0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x452011C Offset: 0x452011C VA: 0x452011C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4520124 Offset: 0x4520124 VA: 0x4520124
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x452012C Offset: 0x452012C VA: 0x452012C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
