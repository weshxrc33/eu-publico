// Dll : Assembly-CSharp.dll
// Namespace: COW
[CreateAssetMenu(fileName = "AdminAbuseShareDisplaySettings", menuName = "ScriptableObjects/Admin Abuse Share Display Settings", order = 1)]
public class AdminAbuseShareDisplaySettings : ScriptableObject // TypeDefIndex: 15678
{

	// Fields
	public string CameraResourceName; // 0x18
	public string[] MalePoseResourceNames; // 0x20
	public string[] FemalePoseResourceNames; // 0x28
	[Tooltip("Self's avatar slot (left to right). Avatar names, layers, positions, rotations, poses and debug sizes all use the slot index; teammates fill the other slots in order")]
	[Range(0, 3)]
	public int SelfAvatarSlotIndex; // 0x30
	[Tooltip("The camera prefab's shadow-casting light")]
	public Color MainLightColor; // 0x34
	public float MainLightIntensity; // 0x44
	[Tooltip("The camera prefab's light without shadows")]
	public Color FillLightColor; // 0x48
	public float FillLightIntensity; // 0x58
	public AdminAbuseShareLayoutSettings Large; // 0x60
	public AdminAbuseShareLayoutSettings Medium; // 0x68
	public AdminAbuseShareLayoutSettings Small; // 0x70
	[Header("Debug Only")]
	[Tooltip("Debug only. Use male avatars for all players in matchresultAdminAbuseShare / matchresultAdminAbuseShareScene; disabled uses female avatars")]
	public bool DebugUseMaleAvatar; // 0x78
	[Tooltip("Debug only. Use the lobby avatar, clothes and skin color for all players in matchresultAdminAbuseShare / matchresultAdminAbuseShareScene; overrides DebugUseMaleAvatar")]
	public bool DebugUseLobbyAvatar; // 0x79
	[Tooltip("Debug only. Indexed by avatar slot, same as AvatarPositionOffsets")]
	public AdminAbuseShareAvatarSize[] DebugPlayerAvatarSizes; // 0x80

	// Methods

	// RVA: 0x1A45B58 Offset: 0x1A45B58 VA: 0x1A45B58
	public AdminAbuseShareLayoutSettings GetLayout(AdminAbuseShareAvatarSize avatarSize) { }

	// RVA: 0x1A45BE4 Offset: 0x1A45BE4 VA: 0x1A45BE4
	public ResourceID GetCameraResource() { }

	// RVA: 0x1A45D9C Offset: 0x1A45D9C VA: 0x1A45D9C
	public ResourceID GetMalePoseResource(int index) { }

	// RVA: 0x1A45EF0 Offset: 0x1A45EF0 VA: 0x1A45EF0
	public ResourceID GetFemalePoseResource(int index) { }

	// RVA: 0x1A45F54 Offset: 0x1A45F54 VA: 0x1A45F54
	public int GetAvatarSlotIndex(int playerIndex) { }

	// RVA: 0x1A45FC8 Offset: 0x1A45FC8 VA: 0x1A45FC8
	public AdminAbuseShareAvatarSize GetDebugPlayerAvatarSize(int playerIndex) { }

	// RVA: 0x1A460F0 Offset: 0x1A460F0 VA: 0x1A460F0
	public static AdminAbuseShareAvatarSize GetDefaultDebugPlayerAvatarSize(int index) { }

	// RVA: 0x1A45E00 Offset: 0x1A45E00 VA: 0x1A45E00
	private static ResourceID GetPoseResource(string[] resourceNames, int index) { }

	// RVA: 0x1A45C3C Offset: 0x1A45C3C VA: 0x1A45C3C
	private static ResourceID GetResource(string resourceName) { }

	// RVA: 0x1A46158 Offset: 0x1A46158 VA: 0x1A46158
	public void .ctor() { }
}
