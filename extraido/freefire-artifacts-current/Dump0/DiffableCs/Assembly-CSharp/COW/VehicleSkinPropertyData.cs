// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VehicleSkinPropertyData : CSVBaseData // TypeDefIndex: 12015
{

	// Fields
	public uint SkinID; // 0x10
	public uint VehicleID; // 0x14
	public string Region; // 0x18
	public bool IsTaillight; // 0x20
	public string HornAudioRes; // 0x28
	public string StartSoundRes; // 0x30
	public string ShiftSoundRes; // 0x38
	public string HighAccRes; // 0x40
	public string DeadEffectRes; // 0x48
	public string DeadSoundRes; // 0x50
	public string DeadSmokeLoopSoundRes; // 0x58
	public Dictionary<string, TssSdtFloat> Params; // 0x60
	public const string PROPERTYTYPE_MAXSPEED = "max_speed";
	public const string PROPERTYTYPE_REDUCEDAMGE = "reduce_damage";
	public const string PROPERTYTYPE_HIGHTSPEEDANGLE = "high_speed_steerangle";
	public const string PROPERTYTYPE_ENGINETORQUE = "engine_torque";
	public const string PROPERTYTYPE_BRAKETORQUE = "brake_torque";
	public const string PROPERTYTYPE_BOOSTDURATION = "boost_duration";
	public const string PROPERTYTYPE_BOOSTCD = "boost_cd";
	public const string PROPERTYTYPE_JUMPHEIGHT = "jump_height";
	public const string PROPERTYTYPE_JUMPCD = "jump_cd";
	public const string PROPERTYTYPE_ENABLEMARK = "mark_leave";
	public const string PROPERTYTYPE_MESSFACTOR = "mess_factor";
	public const string PROPERTYTYPE_CHIP_REDUCE_MAX_SPEED = "vehicle_chip_fortress_reduce_maxspeed";
	public const string PROPERTYTYPE_INV_CHANGE_SPEED_ZONE = "vehicle_inv_change_speed_zone";
	public static string[] PROPERTYTYPE_SHOWLIST; // 0x0

	// Methods

	// RVA: 0x50E3FF0 Offset: 0x50E3FF0 VA: 0x50E3FF0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50E4084 Offset: 0x50E4084 VA: 0x50E4084 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50E4628 Offset: 0x50E4628 VA: 0x50E4628
	public void .ctor() { }

	// RVA: 0x50E4760 Offset: 0x50E4760 VA: 0x50E4760
	private static void .cctor() { }

	// RVA: 0x50E49E0 Offset: 0x50E49E0 VA: 0x50E49E0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50E4A2C Offset: 0x50E4A2C VA: 0x50E4A2C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
