// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class SceneGraphicsQuality : MonoBehaviour // TypeDefIndex: 37305
{

	// Fields
	public bool enableShadow; // 0x20
	public bool useUnityShadowForSecondary; // 0x21
	public bool useUnityDefaultFog; // 0x22
	[Range(-1, 100)]
	public float shadowDistance; // 0x24
	public static GIEBCJDKJJF currentQuality; // 0x0
	private static int KEDDLGFCJIH; // 0x4
	private static int OCHFABBBEMJ; // 0x8
	public static int DeviceWidth; // 0xC
	public static int DeviceHeight; // 0x10
	private static readonly int GGICPAJBHIF; // 0x14
	private static readonly int BMHDJGPLBFK; // 0x18
	private static readonly int MKNGGBEKMAK; // 0x1C
	private static readonly int EJGPJODHOEE; // 0x20
	public static float m_resolutionResetScale; // 0x24
	public static EInGameFilterSetting lutEffectFilter; // 0x28
	public static NCJAOEIFGGA shadowType; // 0x2C
	private static bool BLGFFFNIJCJ; // 0x30
	private static bool EMCNCPKMPGM; // 0x31
	public static bool needReduceResLow; // 0x32
	private static ShadowResolution DCKCPPBLEHL; // 0x34
	private static bool NEGNPEMFLMA; // 0x38
	private static float IDNCCIPGCCB; // 0x3C
	private static Light IAGCLBBDKEN; // 0x40
	private static Light GLBHEGAAOCP; // 0x48
	private static float HOKMGFHAFOD; // 0x50
	private static float HHCABFEONMK; // 0x54
	private static Dictionary<Streamer, int> DFPKODFAPEP; // 0x58

	// Properties
	public static Light OCLPJCMCNNL { get; }
	public static int CNOLFLEIHNP { get; }
	public static int KKAMECPONKH { get; }
	public static bool EHGFIIDHLPG { get; }

	// Methods

	// RVA: 0x6B7D86C Offset: 0x6B7D86C VA: 0x6B7D86C
	public static Light get_mainLight() { }

	// RVA: 0x6B7DA54 Offset: 0x6B7DA54 VA: 0x6B7DA54
	public static void SetShadowStrength(Light IMMEKHIDIFL, float HBFMIPGIFLA) { }

	// RVA: 0x6B7DB8C Offset: 0x6B7DB8C VA: 0x6B7DB8C
	public static float GetRawShadowStrength(Light IMMEKHIDIFL) { }

	// RVA: 0x6B7DD68 Offset: 0x6B7DD68 VA: 0x6B7DD68
	public static int get_ScreenWidth() { }

	// RVA: 0x6B7DE14 Offset: 0x6B7DE14 VA: 0x6B7DE14
	public static int get_ScreenHeight() { }

	// RVA: 0x6B7DEC0 Offset: 0x6B7DEC0 VA: 0x6B7DEC0
	public static bool get_IsEnergySavingEnabled() { }

	// RVA: 0x6B7DF6C Offset: 0x6B7DF6C VA: 0x6B7DF6C
	private void Awake() { }

	// RVA: 0x6B7EA30 Offset: 0x6B7EA30 VA: 0x6B7EA30
	private void Start() { }

	// RVA: 0x6B7EE78 Offset: 0x6B7EE78 VA: 0x6B7EE78
	public static void ShrinkStreamerRange(int[] LNNLEEIPGCE, bool MDEKOJNHMCJ = false) { }

	// RVA: 0x6B7F460 Offset: 0x6B7F460 VA: 0x6B7F460
	public static float GetLevelContainerStreamerRangeScale() { }

	// RVA: 0x6B7F570 Offset: 0x6B7F570 VA: 0x6B7F570
	public static void SetLevelContainerStreamerRangeScale(float MIKKIMGJLHB) { }

	// RVA: 0x6B7F7A0 Offset: 0x6B7F7A0 VA: 0x6B7F7A0
	public static void ResetShrinkStreamerRange(bool MDEKOJNHMCJ = false) { }

	// RVA: 0x6B7FA58 Offset: 0x6B7FA58 VA: 0x6B7FA58
	public static void ClearStreamerRangeCache() { }

	// RVA: 0x6B7E3D8 Offset: 0x6B7E3D8 VA: 0x6B7E3D8
	private static void BBGEDFNBGEN(Streamer CEHBCHOIFOH, int BKGJFNMBHMO, bool MDEKOJNHMCJ = false) { }

	// RVA: 0x6B7E524 Offset: 0x6B7E524 VA: 0x6B7E524
	public static void SetShadowType(NCJAOEIFGGA NFGODEOKJDM, bool HDPPFNDLCNJ = true, float KGIEEEIPAIF = -1) { }

	// RVA: 0x6B7FB3C Offset: 0x6B7FB3C VA: 0x6B7FB3C
	public static void SetGlobalShaderLod() { }

	// RVA: 0x6B7FCF0 Offset: 0x6B7FCF0 VA: 0x6B7FCF0
	public static void SetGraphicsQuality(Type EOGKCABHAFF) { }

	// RVA: 0x6B8045C Offset: 0x6B8045C VA: 0x6B8045C
	public static void ResetGraphicsQuality() { }

	// RVA: 0x6B80848 Offset: 0x6B80848 VA: 0x6B80848
	public static void ResetScreenSize(bool EKCEEJHALID = false) { }

	// RVA: 0x6B80DD8 Offset: 0x6B80DD8 VA: 0x6B80DD8
	public static int GetDesignWidth() { }

	// RVA: 0x6B81060 Offset: 0x6B81060 VA: 0x6B81060
	public static int GetDesignHeight() { }

	// RVA: 0x6B813C0 Offset: 0x6B813C0 VA: 0x6B813C0
	public static bool IsLobbyHDRecipeEnabled() { }

	// RVA: 0x6B814EC Offset: 0x6B814EC VA: 0x6B814EC
	public static void SetResolutionRegionEnable(bool NKJBGGDEANL) { }

	// RVA: 0x6B815A0 Offset: 0x6B815A0 VA: 0x6B815A0
	public static bool GetResolutionRegionEnable() { }

	// RVA: 0x6B81674 Offset: 0x6B81674 VA: 0x6B81674
	public static void SetShouldReduceResolution(bool JBBOKLKMFBG) { }

	// RVA: 0x6B812E8 Offset: 0x6B812E8 VA: 0x6B812E8
	public static bool NeedReduceResolution() { }

	// RVA: 0x6B81728 Offset: 0x6B81728 VA: 0x6B81728
	public static bool IsQualityGreaterEqualThanRef(GIEBCJDKJJF KNIGEKJIADO) { }

	// RVA: 0x6B806D4 Offset: 0x6B806D4 VA: 0x6B806D4
	public static int GetDefaultGlobalMaximumLOD() { }

	// RVA: 0x6B7FBE4 Offset: 0x6B7FBE4 VA: 0x6B7FBE4
	public static int GetGlobalShaderLOD() { }

	// RVA: 0x6B817FC Offset: 0x6B817FC VA: 0x6B817FC
	public static void SetGraphicsQualityForSocialLobby() { }

	// RVA: 0x6B8199C Offset: 0x6B8199C VA: 0x6B8199C
	public static void ResetGraphicsQualityForSocialLobby() { }

	// RVA: 0x6B8030C Offset: 0x6B8030C VA: 0x6B8030C
	public static void ResetLowMemoryAsyncUploadBufferSize() { }

	// RVA: 0x6B81A6C Offset: 0x6B81A6C VA: 0x6B81A6C
	public void .ctor() { }

	// RVA: 0x6B81A8C Offset: 0x6B81A8C VA: 0x6B81A8C
	private static void .cctor() { }
}
