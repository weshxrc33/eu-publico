// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FlightData : CSVBaseData, IGetId // TypeDefIndex: 11338
{

	// Fields
	public uint iID; // 0x10
	public uint sortId; // 0x14
	public uint flightType; // 0x18
	public string name; // 0x20
	public ResourceID previewRes; // 0x28
	public ResourceID flyMoveAnimIdMale; // 0x2C
	public ResourceID flyMoveAnimIdFemale; // 0x30
	public ResourceID inGameRes; // 0x34
	public ResourceID FemaleInGameRes; // 0x38
	public ResourceID inGameRes3P; // 0x3C
	public ResourceID FemaleInGameRes3P; // 0x40
	public ResourceID FrameResId; // 0x44
	public ResourceID OpenParaSoundID; // 0x48
	public ResourceID DivingOnceSoundIDOn; // 0x4C
	public ResourceID DivingOnceSoundIDOff; // 0x50
	public ResourceID AccOnceSoundIDOn; // 0x54
	public ResourceID AccOnceSoundIDOff; // 0x58
	public ResourceID EngineLoopSoundID; // 0x5C
	public ResourceID EngineLoopSoundIDWwise; // 0x60
	public ResourceID AnimID; // 0x64
	public ResourceID FemaleAnimID; // 0x68
	public ResourceID EjectSoundID; // 0x6C
	public ResourceID EndSoundID; // 0x70
	public ResourceID MusicID; // 0x74
	public ResourceID FlightLevelSoundRes; // 0x78
	public int HideModelPhyicsState; // 0x7C
	public ResourceID FlightOpeningAnimRes; // 0x80
	public ResourceID OpeningCameraEndEffect; // 0x84
	public float OpeningAnimDuration; // 0x88
	public ResourceID LandAnimClip; // 0x8C
	public ResourceID LandAnimClipFemale; // 0x90
	public float LandAnimDuration; // 0x94
	public ResourceID EjectLoopSoundID; // 0x98
	public ResourceID SkinUpgradeAnimRes; // 0x9C
	public ResourceID LandAnimEffectRes; // 0xA0
	public bool IsMultiStageFlight; // 0xA4
	public int OpeningCameraMountPos; // 0xA8
	public FlightData.EFlightParentTransform ParentTransformID; // 0xAC
	public uint NewMatType; // 0xB0
	public uint FormationId; // 0xB4
	public string TipsBackgroundSpriteName; // 0xB8
	public ResourceID ParachuteStateParameter; // 0xC0
	public ESourceType sourceTypeKey; // 0xC4
	public bool EnableFlightShow; // 0xC5

	// Methods

	// RVA: 0x451D778 Offset: 0x451D778 VA: 0x451D778 Slot: 14
	public uint GetId() { }

	// RVA: 0x451D7D0 Offset: 0x451D7D0 VA: 0x451D7D0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451D82C Offset: 0x451D82C VA: 0x451D82C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x451ECF8 Offset: 0x451ECF8 VA: 0x451ECF8
	public bool IsMultiSeatFlight() { }

	// RVA: 0x451ED58 Offset: 0x451ED58 VA: 0x451ED58
	public bool IsFlightMove() { }

	// RVA: 0x451EDB8 Offset: 0x451EDB8 VA: 0x451EDB8
	public bool IsMultiSeatFlightMove() { }

	// RVA: 0x451EE90 Offset: 0x451EE90 VA: 0x451EE90
	public bool HasOpenAnim() { }

	// RVA: 0x451EF34 Offset: 0x451EF34 VA: 0x451EF34
	public List<int> GetFlightPrivilegeType() { }

	// RVA: 0x451F5D0 Offset: 0x451F5D0 VA: 0x451F5D0
	public ResourceID GetResId(bool isFemale, bool is3P) { }

	// RVA: 0x451F740 Offset: 0x451F740 VA: 0x451F740
	public void .ctor() { }

	// RVA: 0x451F86C Offset: 0x451F86C VA: 0x451F86C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451F8B8 Offset: 0x451F8B8 VA: 0x451F8B8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFlightParentTransform // TypeDefIndex: 11335
{

	// Fields
	public int value__; // 0x0
	public const FlightData.EFlightParentTransform EFlightParentTransform_Bip = 0;
	public const FlightData.EFlightParentTransform EFlightParentTransform_Toe = 1;
	public const FlightData.EFlightParentTransform EFlightParentTransform_Root = 2;
	public const FlightData.EFlightParentTransform EFlightParentTransform_FilghtSelf = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFlightType // TypeDefIndex: 11336
{

	// Fields
	public int value__; // 0x0
	public const FlightData.EFlightType Flight = 0;
	public const FlightData.EFlightType MultiFlight = 1;
	public const FlightData.EFlightType FlightMove = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11337
{

	// Fields
	public static readonly FlightData.<>c <>9; // 0x0
	public static Comparison<int> <>9__53_0; // 0x8

	// Methods

	// RVA: 0x451F8C0 Offset: 0x451F8C0 VA: 0x451F8C0
	private static void .cctor() { }

	// RVA: 0x451F924 Offset: 0x451F924 VA: 0x451F924
	public void .ctor() { }

	// RVA: 0x451F92C Offset: 0x451F92C VA: 0x451F92C
	internal int <GetFlightPrivilegeType>b__53_0(int x, int y) { }
}
