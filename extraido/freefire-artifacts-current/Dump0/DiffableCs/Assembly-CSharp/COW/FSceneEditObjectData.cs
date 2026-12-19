// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FSceneEditObjectData // TypeDefIndex: 26986
{

	// Fields
	public uint Index; // 0x10
	public uint ItemID; // 0x14
	public uint Direction; // 0x18
	public uint FreeDirection; // 0x1C
	public Vector3 RotatorEulerForRuntime; // 0x20
	public Vector3 ScaleForRuntime; // 0x2C
	public Vector3 Position; // 0x38
	public uint LevelObjectIDByTag; // 0x44
	public string LogicEntityID; // 0x48
	public string CustomizedName; // 0x50
	public uint ResetPerRound; // 0x58
	public bool IsEditorInvisible; // 0x5C
	[Obsolete]
	public string Color; // 0x60
	public int surColor; // 0x68
	public int borColor; // 0x6C
	public string surTex; // 0x70
	public string borTex; // 0x78
	public int GroupID; // 0x80
	public FSceneEditObjectTeleportDoorData doorData; // 0x88
	public FSceneEditObjectBuffData buffData; // 0x90
	public FSceneEditObjectMusicElementData musicData; // 0x98
	public FSceneEditObjectMoveObjectData moveData; // 0xA0
	public FSceneEditObjectScaleData scaleData; // 0xA8
	public FSceneEditObjectTriggerData triggerData; // 0xB0
	public FSceneEditObjectItemBoxData itemboxData; // 0xB8
	public OMCFACAINKF miniSentryData; // 0xC0
	public FNECAIDMBDO customPathData; // 0xC8
	public EOPOOPGFAIP botGenData; // 0xD0
	public FSceneEditObjectBigToyBallData ballData; // 0xD8
	public DLLHBLJABMD vendingMachineData; // 0xE0
	public BNIABOOBMND ugcAIData; // 0xE8
	public FOLFGFCOMBB entityGeneratorData; // 0xF0
	public NEFAPKGFFGD coinGeneratorData; // 0xF8
	public PLLDEEJDMKN wardrobeData; // 0x100
	public DECBLFIFIAH footballData; // 0x108
	public LBNNEINAACP goalData; // 0x110
	public HAAIMKHHHDN spawnBoxData; // 0x118
	public MEDNLIKMAHG oildrumData; // 0x120
	public IEBEOJGEELO basicSphereData; // 0x128
	public JLOMLOCABBA pointLightData; // 0x130
	public FSceneEditShapeTriggerShapeData triggerShapeData; // 0x138

	// Methods

	[IDTag(1)]
	// RVA: 0x4CD02A0 Offset: 0x4CD02A0 VA: 0x4CD02A0
	public static FSceneEditObjectData FromProtoData(float mapGridWidth, DMADGMEICMI protoData) { }

	[IDTag(0)]
	// RVA: 0x4CD05EC Offset: 0x4CD05EC VA: 0x4CD05EC
	public static FSceneEditObjectData FromProtoData(PEAFFGEAGMG protoData) { }

	// RVA: 0x4CD04B4 Offset: 0x4CD04B4 VA: 0x4CD04B4
	public void .ctor() { }
}
