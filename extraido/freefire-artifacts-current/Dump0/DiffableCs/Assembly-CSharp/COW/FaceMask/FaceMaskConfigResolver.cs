// Dll : Assembly-CSharp.dll
// Namespace: COW.FaceMask
public static class FaceMaskConfigResolver // TypeDefIndex: 33719
{

	// Fields
	public const string DefaultConfigName = "FaceAnchorConfig_default";
	public const string BindPoseConfigKey = "bindpose";
	private static FaceAnchorConfig s_BindPoseConfig; // 0x0
	private static ResourceID s_DefaultResID; // 0x8
	private static ResourceID s_CachedResID; // 0xC
	private static FaceAnchorConfig s_CachedConfig; // 0x10

	// Methods

	// RVA: 0x5A39384 Offset: 0x5A39384 VA: 0x5A39384
	public static FaceAnchorConfig Resolve(uint avatarId, out string configKey) { }

	// RVA: 0x5A3A73C Offset: 0x5A3A73C VA: 0x5A3A73C
	private static FaceAnchorConfig GetBindPoseConfig() { }

	// RVA: 0x5A3A4BC Offset: 0x5A3A4BC VA: 0x5A3A4BC
	private static FaceAnchorConfig LoadDefaultConfig() { }

	// RVA: 0x5A3A258 Offset: 0x5A3A258 VA: 0x5A3A258
	private static FaceAnchorConfig LoadByResID(ResourceID resID) { }

	// RVA: 0x5A3A934 Offset: 0x5A3A934 VA: 0x5A3A934
	private static void .cctor() { }
}
