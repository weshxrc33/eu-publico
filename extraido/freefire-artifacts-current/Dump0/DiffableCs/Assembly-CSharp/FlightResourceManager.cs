// Dll : Assembly-CSharp.dll
// Namespace: 
public static class FlightResourceManager // TypeDefIndex: 232
{

	// Fields
	private static Dictionary<ResourceID, Object> flightResourceObj; // 0x0
	private static Dictionary<ResourceID, uint> flightResourceRef; // 0x8
	private static Dictionary<ResourceID, bool> flightResourceReleaseIntent; // 0x10
	private static Dictionary<ResourceID, HashSet<ResourceID>> flightAudioPerModel; // 0x18
	private static Dictionary<ResourceID, uint> flightAudioResourceRef; // 0x20
	private static Dictionary<ResourceID, bool> flightAudioReleaseIntent; // 0x28
	private static Dictionary<ResourceID, HashSet<ResourceID>> flightPlayerAnimControllersPerModel; // 0x30
	private static Dictionary<ResourceID, uint> flightPlayerAnimControllerRef; // 0x38
	private static Dictionary<ResourceID, bool> flightPlayerAnimControllerReleaseIntent; // 0x40
	private static List<KeyValuePair<AnimationClip, AnimationClip>> flightPlayerAnimOverridePairs; // 0x48
	private static HashSet<AnimationClip> flightPlayerAnimOverrideClipSet; // 0x50
	private static int[] m_texturIDPropertys; // 0x58

	// Methods

	// RVA: 0x155E374 Offset: 0x155E374 VA: 0x155E374
	private static bool IsLowMemOr32bit() { }

	// RVA: 0x155E490 Offset: 0x155E490 VA: 0x155E490
	private static bool IsIOS4GMem() { }

	// RVA: 0x155E55C Offset: 0x155E55C VA: 0x155E55C
	public static bool IsReleaseFlightResOpen() { }

	// RVA: 0x155E700 Offset: 0x155E700 VA: 0x155E700
	public static bool NeedReleaseFlightRes(bool islocal, bool isteammate) { }

	// RVA: 0x155E8FC Offset: 0x155E8FC VA: 0x155E8FC
	public static void AddRef(ResourceID id, Object obj) { }

	// RVA: 0x155EAEC Offset: 0x155EAEC VA: 0x155EAEC
	public static void AttachResID(ResourceID id) { }

	// RVA: 0x155EA40 Offset: 0x155EA40 VA: 0x155EA40
	public static void AttachGameObj(ResourceID id, Object obj) { }

	// RVA: 0x155ECBC Offset: 0x155ECBC VA: 0x155ECBC
	public static void AttachFlightExtraRes(ResourceID modelId, FlightData flightData) { }

	// RVA: 0x155F508 Offset: 0x155F508 VA: 0x155F508
	private static void AttachFlightPlayerAnimControllers(ResourceID modelId, DLJCAKFMPIB formation) { }

	// RVA: 0x155F1E0 Offset: 0x155F1E0 VA: 0x155F1E0
	private static void AttachFlightPlayerAnimController(ResourceID modelId, ResourceID controllerId) { }

	// RVA: 0x155F618 Offset: 0x155F618 VA: 0x155F618
	private static void ReleaseFlightPlayerAnimControllers(ResourceID modelId, bool needRelease) { }

	// RVA: 0x155FAC8 Offset: 0x155FAC8 VA: 0x155FAC8
	private static void ReleaseFlightPlayerAnimClips(ResourceID controllerId) { }

	// RVA: 0x155EFEC Offset: 0x155EFEC VA: 0x155EFEC
	private static void AddAudioRef(HashSet<ResourceID> modelSet, ResourceID audioId) { }

	// RVA: 0x155FEC8 Offset: 0x155FEC8 VA: 0x155FEC8
	private static void ReleaseFlightAudios(ResourceID modelId, bool needRelease) { }

	// RVA: 0x156036C Offset: 0x156036C VA: 0x156036C
	public static bool EaraseRef(ResourceID id, bool needRelease) { }

	// RVA: 0x1560790 Offset: 0x1560790 VA: 0x1560790
	private static void UnloadFlightResources(Object obj) { }

	// RVA: 0x1561314 Offset: 0x1561314 VA: 0x1561314
	public static void Clear() { }

	// RVA: 0x156151C Offset: 0x156151C VA: 0x156151C
	private static void .cctor() { }
}
