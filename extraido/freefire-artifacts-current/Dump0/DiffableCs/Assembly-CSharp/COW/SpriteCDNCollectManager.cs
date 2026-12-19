// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SpriteCDNCollectManager : SingletonModule<SpriteCDNCollectManager> // TypeDefIndex: 24584
{

	// Fields
	private ObjectPool<AtlasIconCDNResource> m_AtlasCDNResourcePool; // 0x18
	private Dictionary<int, AtlasIconCDNResource> m_AtlasGoInDict; // 0x20
	private bool m_OpenCDNSprite; // 0x28
	private bool m_HaveLoadedBannerOrHeadPicInfo; // 0x29
	private Dictionary<string, string> m_IconModifyUrlDict; // 0x30
	private CSVAsyncDataMap<uint, IconCDNMapData> m_Ob47IconCDNMapDataDict; // 0x38
	private CSVAsyncDataMap<uint, PreLoadIconCDNData> m_Ob47PreloadCDNMapDataDict; // 0x40
	private Shader m_AlphaSplit; // 0x48
	private Shader m_NoAlpha; // 0x50
	private Dictionary<ResourceID, string> m_IconCDNResToIconNameDict; // 0x58
	public static string CDNIconAddr; // 0x0
	private GameObject m_SpriteCDNParentObj; // 0x60

	// Properties
	protected ObjectPool<AtlasIconCDNResource> AtlasCDNResourcePool { get; }
	public Dictionary<string, string> IconModifyUrlDict { get; }
	public Dictionary<ResourceID, string> IconResToNameDict { get; }
	public Shader AlphaSplit { get; }
	public Shader NoAlpha { get; }
	public GameObject SpriteCDNParentObj { get; }
	public Transform SpriteCDNParentObjTrans { get; }
	public static string PlatformIdentifier { get; }

	// Methods

	// RVA: 0x445BF84 Offset: 0x445BF84 VA: 0x445BF84
	protected ObjectPool<AtlasIconCDNResource> get_AtlasCDNResourcePool() { }

	// RVA: 0x445C050 Offset: 0x445C050 VA: 0x445C050
	public Dictionary<string, string> get_IconModifyUrlDict() { }

	// RVA: 0x445C368 Offset: 0x445C368 VA: 0x445C368
	public Dictionary<ResourceID, string> get_IconResToNameDict() { }

	// RVA: 0x4458CE0 Offset: 0x4458CE0 VA: 0x4458CE0
	public Shader get_AlphaSplit() { }

	// RVA: 0x4458ADC Offset: 0x4458ADC VA: 0x4458ADC
	public Shader get_NoAlpha() { }

	// RVA: 0x445D2EC Offset: 0x445D2EC VA: 0x445D2EC
	public GameObject get_SpriteCDNParentObj() { }

	// RVA: 0x4458A70 Offset: 0x4458A70 VA: 0x4458A70
	public Transform get_SpriteCDNParentObjTrans() { }

	// RVA: 0x445D420 Offset: 0x445D420 VA: 0x445D420 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x445D524 Offset: 0x445D524 VA: 0x445D524
	public void ClearSpriteCDNOBJCache() { }

	// RVA: 0x445D758 Offset: 0x445D758 VA: 0x445D758 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x445C0FC Offset: 0x445C0FC VA: 0x445C0FC
	public void LoadIconCDNMapData() { }

	// RVA: 0x4459E4C Offset: 0x4459E4C VA: 0x4459E4C
	public string GetModifySpriteName(ResourceID spriteResource) { }

	// RVA: 0x445D8EC Offset: 0x445D8EC VA: 0x445D8EC
	public void RegisterAndLoadAtlasBaseRes(Object obj, ResourceID resourceID, Action<bool> onTextureLoadCallBack) { }

	// RVA: 0x445D980 Offset: 0x445D980 VA: 0x445D980
	private void RegisterAndLoadAtlasBaseResCore(Object obj, ResourceID resourceID, Action<bool> onTextureLoadCallBack, Func<bool> requestValidity, bool notifyFailure, Action<Action> setCancelOperation) { }

	// RVA: 0x445DDF4 Offset: 0x445DDF4 VA: 0x445DDF4
	public void RegisterAndLoadAtlasSpriteRes(UISprite sprite, ResourceID spriteResource, Action<bool> onTextureLoadCallBack) { }

	// RVA: 0x445DF84 Offset: 0x445DF84 VA: 0x445DF84
	internal void RegisterAndLoadAtlasSpriteResValidated(UISprite sprite, ResourceID spriteResource, Action<bool> completed, Func<bool> requestValidity, Action<Action> setCancelOperation) { }

	// RVA: 0x445E1F0 Offset: 0x445E1F0 VA: 0x445E1F0
	private void UnregisterValidatedAtlas(int instanceID, AtlasIconCDNResource expected, ulong registrationVersion) { }

	// RVA: 0x44592D8 Offset: 0x44592D8 VA: 0x44592D8
	public void UnRegisterAtlasRegisterInfo(int spriteInsID) { }

	// RVA: 0x445E534 Offset: 0x445E534 VA: 0x445E534
	private void OnSpriteAtlasLoadSuccess(UISprite sprite, AtlasIconCDNResource atlasInfoRes) { }

	// RVA: 0x445E8B8 Offset: 0x445E8B8 VA: 0x445E8B8
	private void OnLabelAtlasLoadSuccess(UILabel label, AtlasIconCDNResource atlasInfoRes) { }

	// RVA: 0x445ECE8 Offset: 0x445ECE8 VA: 0x445ECE8
	public void RegisterAndLoadAtlasLabel(UILabel label, ResourceID iconResourceID, Action<bool, string, bool> onTextureLoadCallBack) { }

	// RVA: 0x445C3D0 Offset: 0x445C3D0 VA: 0x445C3D0
	private void LoadIconNotInCDNUse() { }

	// RVA: 0x445F030 Offset: 0x445F030 VA: 0x445F030
	public void RegisterIconResIconName(ResourceID resID, string iconName) { }

	// RVA: 0x445F0DC Offset: 0x445F0DC VA: 0x445F0DC
	public List<uint> GetAllPreloadCDNIconItemID() { }

	// RVA: 0x445F3E8 Offset: 0x445F3E8 VA: 0x445F3E8
	public bool PreLoadIconCDN(List<uint> needPreloadItemID) { }

	// RVA: 0x445FF60 Offset: 0x445FF60 VA: 0x445FF60
	public bool PreLoadIconCDNInCSV() { }

	// RVA: 0x445A248 Offset: 0x445A248 VA: 0x445A248
	public static string GetCDNDownloadTextureName(string spriteName) { }

	// RVA: 0x445A608 Offset: 0x445A608 VA: 0x445A608
	public static string GetCDNDownloadTextureAlphaName(string spriteName) { }

	// RVA: 0x445A048 Offset: 0x445A048 VA: 0x445A048
	public static string GetCDNDownloadTextureUrl(string spriteName) { }

	// RVA: 0x445A484 Offset: 0x445A484 VA: 0x445A484
	public static string GetCDNDownloadTextureAlphaUrl(string spriteName) { }

	// RVA: 0x445FFCC Offset: 0x445FFCC VA: 0x445FFCC
	public static string get_PlatformIdentifier() { }

	// RVA: 0x4460044 Offset: 0x4460044 VA: 0x4460044
	public void .ctor() { }

	// RVA: 0x446014C Offset: 0x446014C VA: 0x446014C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 24582
{

	// Fields
	public SpriteCDNCollectManager <>4__this; // 0x10
	public int instanceID; // 0x18
	public AtlasIconCDNResource res; // 0x20
	public ulong registrationVersion; // 0x28
	public bool notifyFailure; // 0x30
	public Object obj; // 0x38
	public Func<bool> requestValidity; // 0x40
	public Action<bool> onTextureLoadCallBack; // 0x48

	// Methods

	// RVA: 0x445DDEC Offset: 0x445DDEC VA: 0x445DDEC
	public void .ctor() { }

	// RVA: 0x44601B8 Offset: 0x44601B8 VA: 0x44601B8
	internal void <RegisterAndLoadAtlasBaseResCore>b__0() { }

	// RVA: 0x44601DC Offset: 0x44601DC VA: 0x44601DC
	internal void <RegisterAndLoadAtlasBaseResCore>b__1(bool success) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 24583
{

	// Fields
	public SpriteCDNCollectManager <>4__this; // 0x10
	public UILabel label; // 0x18
	public Action<bool, string, bool> onTextureLoadCallBack; // 0x20

	// Methods

	// RVA: 0x445EF28 Offset: 0x445EF28 VA: 0x445EF28
	public void .ctor() { }

	// RVA: 0x446052C Offset: 0x446052C VA: 0x446052C
	internal void <RegisterAndLoadAtlasLabel>b__0(bool success) { }
}
