// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceManager : TSingleton<UGCResourceManager> // TypeDefIndex: 33366
{

	// Fields
	public static string UrlTag_AbsUrl; // 0x0
	public static string UrlTag_RelationUrl; // 0x8
	public Action<string> OnLoadVirtualResourceByUUID; // 0x10
	private bool m_isEnableResourceChangeNotify; // 0x18
	private bool m_isLoadAssetBundleAsync; // 0x19
	private UGCResFFConfigs m_configs; // 0x20
	private Dictionary<string, UGCResourceManager.RegisterResource> UUID2PackageItem; // 0x28
	private Dictionary<string, UGCResource> m_loadedResource; // 0x30
	private Dictionary<string, UGCResource> m_virtualResource; // 0x38
	private List<GameObject> DelegateObjectList; // 0x40
	private List<UGCICodeResourcePackage> m_codePackageList; // 0x48
	private UGCMaterial m_defaultMaterial; // 0x50
	private UGCResourcePackage m_defaultResourcePackage; // 0x58
	private Material m_virtualMaterial; // 0x60
	private MonoBehaviour m_corObject; // 0x68
	private Dictionary<string, UGCResourcePackage> m_loadedResourcePackage; // 0x70
	private MemoryStream m_sharedWriteStream; // 0x78
	private GZipInputStream m_sharedGZipStream; // 0x80
	public UGCResourceManager.MemProfileData m_memoryProfile; // 0x88
	private int m_dynamicWebPackageID; // 0x90
	private Dictionary<string, UGCResourcePackage> DynamicWebPackageMap; // 0x98
	private Dictionary<object, Dictionary<string, string>> m_ResourceUsingMap_NameOrUUID; // 0xA0
	private Dictionary<object, Dictionary<string, ResourceID>> m_ResourceUsingMap_ResourceID; // 0xA8
	private List<UGCResourceLoadChunk> m_resLoadChunkList; // 0xB0
	private int m_totalResourceBytes; // 0xB8
	private int m_totalLoadedResourceBytes; // 0xBC
	private int m_realTotalResourceBytes; // 0xC0

	// Properties
	public static string PlatformIdentifier { get; }
	public static string PlatformSubFileID { get; }
	public static string PackageSubFileID { get; }
	public static CCNBAANGNIF PackagePlatformRequire { get; }
	public static int CurrentLanguageMask { get; }
	public bool IsUseWebFile { get; }
	public bool EnableRuntimeChange { get; }
	public UGCResFFConfigs Configs { get; }
	public MonoBehaviour CoroutinueObject { get; }
	public MemoryStream ShareWriteStream { get; }

	// Methods

	// RVA: 0x5910190 Offset: 0x5910190 VA: 0x5910190
	public static string get_PlatformIdentifier() { }

	// RVA: 0x5912674 Offset: 0x5912674 VA: 0x5912674
	public static string get_PlatformSubFileID() { }

	// RVA: 0x59126EC Offset: 0x59126EC VA: 0x59126EC
	public static string get_PackageSubFileID() { }

	// RVA: 0x5911154 Offset: 0x5911154 VA: 0x5911154
	public static CCNBAANGNIF get_PackagePlatformRequire() { }

	// RVA: 0x59110B0 Offset: 0x59110B0 VA: 0x59110B0
	public static int get_CurrentLanguageMask() { }

	// RVA: 0x5914AC8 Offset: 0x5914AC8 VA: 0x5914AC8
	public bool get_IsUseWebFile() { }

	// RVA: 0x590A3C0 Offset: 0x590A3C0 VA: 0x590A3C0
	public bool get_EnableRuntimeChange() { }

	// RVA: 0x5906EC0 Offset: 0x5906EC0 VA: 0x5906EC0
	public UGCResFFConfigs get_Configs() { }

	// RVA: 0x590F9D4 Offset: 0x590F9D4 VA: 0x590F9D4
	public void Init(MonoBehaviour coroutinueRoot, bool enableResourceChangeNotify = true) { }

	// RVA: 0x5917454 Offset: 0x5917454 VA: 0x5917454
	public void AddDelegateGO(GameObject go) { }

	// RVA: 0x5917564 Offset: 0x5917564 VA: 0x5917564
	public static void Cleanup() { }

	// RVA: 0x5917658 Offset: 0x5917658 VA: 0x5917658
	public void ClearAllPackage() { }

	// RVA: 0x5917FD0 Offset: 0x5917FD0 VA: 0x5917FD0
	public Material GetVirtualMaterial() { }

	// RVA: 0x5917030 Offset: 0x5917030 VA: 0x5917030
	private void InitDefaultResource() { }

	// RVA: 0x591352C Offset: 0x591352C VA: 0x591352C
	public void InitForStart(List<MFGBDNOGGJB> policyList) { }

	// RVA: 0x5918300 Offset: 0x5918300 VA: 0x5918300
	public void RegisterCodePackage(UGCResourcePackage package, UGCICodeResourcePackage codePackage) { }

	// RVA: 0x591843C Offset: 0x591843C VA: 0x591843C
	public void RegisterPackageResource(UGCResourcePackage package) { }

	// RVA: 0x5918B58 Offset: 0x5918B58 VA: 0x5918B58
	public void UpdateOrAddPackageItem(UGCResourcePackage package, DDBPKDMLJAE item) { }

	// RVA: 0x5918E34 Offset: 0x5918E34 VA: 0x5918E34
	public void ReleaseItemMemoryAndResource(string uuid) { }

	// RVA: 0x591922C Offset: 0x591922C VA: 0x591922C
	public DDBPKDMLJAE GetResourceDataByUUID(string uuid) { }

	// RVA: 0x591930C Offset: 0x591930C VA: 0x591930C
	public List<DDBPKDMLJAE> GetResourceDataByType(MFABJLNMPLP resourceType) { }

	// RVA: -1 Offset: -1
	public T GetOrAddVirtualResource<T>(string uuid, out bool isAddNew, bool addRef = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C37DC Offset: 0x79C37DC VA: 0x79C37DC
	|-UGCResourceManager.GetOrAddVirtualResource<object>
	*/

	// RVA: -1 Offset: -1
	public T LoadResourceByUUID<T>(string uuid, Action<bool, T> callback, IUGCResourceLoadParams loadParams) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C3A0C Offset: 0x79C3A0C VA: 0x79C3A0C
	|-UGCResourceManager.LoadResourceByUUID<object>
	*/

	// RVA: -1 Offset: -1
	public T LoadResourceByUUIDAsync<T>(string uuid, Action<bool, T> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C3A90 Offset: 0x79C3A90 VA: 0x79C3A90
	|-UGCResourceManager.LoadResourceByUUIDAsync<object>
	*/

	// RVA: -1 Offset: -1
	private T LoadResourceByUUIDInternal<T>(string uuid, Action<bool, T> callback, bool useVFSAsync, IUGCResourceLoadParams loadParams) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C3B08 Offset: 0x79C3B08 VA: 0x79C3B08
	|-UGCResourceManager.LoadResourceByUUIDInternal<object>
	*/

	// RVA: 0x5919624 Offset: 0x5919624 VA: 0x5919624
	public List<UGCResource> GetLoadedResources() { }

	// RVA: 0x5909D30 Offset: 0x5909D30 VA: 0x5909D30
	public void UnloadResource(UGCResource res) { }

	// RVA: -1 Offset: -1
	private void invokeLoadCallback<T>(bool isSucc, T res) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C5448 Offset: 0x79C5448 VA: 0x79C5448
	|-UGCResourceManager.invokeLoadCallback<object>
	*/

	// RVA: -1 Offset: -1
	public void ReloadResource<T>(T res, string uuid, Action<bool, T> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C468C Offset: 0x79C468C VA: 0x79C468C
	|-UGCResourceManager.ReloadResource<object>
	*/

	// RVA: -1 Offset: -1
	public void ReloadResourceAsync<T>(T res, string uuid, Action<bool, T> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C4710 Offset: 0x79C4710 VA: 0x79C4710
	|-UGCResourceManager.ReloadResourceAsync<object>
	*/

	// RVA: -1 Offset: -1
	private void ReloadResourceInternal<T>(T res, string uuid, Action<bool, T> callback, bool useVFSAsync) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C4794 Offset: 0x79C4794 VA: 0x79C4794
	|-UGCResourceManager.ReloadResourceInternal<object>
	*/

	// RVA: -1 Offset: -1
	public void ForceReloadFFBuildinResource<T>(T res, string uuid, Action<bool, T> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C34D0 Offset: 0x79C34D0 VA: 0x79C34D0
	|-UGCResourceManager.ForceReloadFFBuildinResource<object>
	*/

	// RVA: 0x591972C Offset: 0x591972C VA: 0x591972C
	public MonoBehaviour get_CoroutinueObject() { }

	// RVA: 0x5916ACC Offset: 0x5916ACC VA: 0x5916ACC
	public UGCResourcePackage GetLoadedPackage(string packageUUID) { }

	// RVA: 0x591978C Offset: 0x591978C VA: 0x591978C
	public MemoryStream get_ShareWriteStream() { }

	// RVA: 0x5919844 Offset: 0x5919844 VA: 0x5919844
	public GZipInputStream GetShareGZipStream(MemoryStream srcStream) { }

	// RVA: 0x5917ED8 Offset: 0x5917ED8 VA: 0x5917ED8
	private void ClearSharedStream() { }

	// RVA: 0x5913490 Offset: 0x5913490 VA: 0x5913490
	public void BeginLoadAllPackage() { }

	// RVA: 0x5913BDC Offset: 0x5913BDC VA: 0x5913BDC
	public void EndLoadAllPackage() { }

	// RVA: 0x5913A64 Offset: 0x5913A64 VA: 0x5913A64
	public UGCResourcePackage LoadFromVFSPackageMemory(byte[] vfsData) { }

	// RVA: 0x59138D4 Offset: 0x59138D4 VA: 0x59138D4
	public UGCResourcePackage LoadVFSPackage(string packageUUID, string localFilePath) { }

	// RVA: 0x5914928 Offset: 0x5914928 VA: 0x5914928
	public UGCResourcePackage LoadResourcePackage(JMJLPHIHEOL packageData, string localFilePath) { }

	[IteratorStateMachine]
	// RVA: 0x5919928 Offset: 0x5919928 VA: 0x5919928
	private IEnumerator CorLoadPackageFromWeb(UGCResourcePackage package, bool isReload = false) { }

	// RVA: 0x5919A0C Offset: 0x5919A0C VA: 0x5919A0C
	public void ReloadPackageResourceIfLoaded(UGCResourcePackage package) { }

	[IDTag(1)]
	// RVA: 0x5919D90 Offset: 0x5919D90 VA: 0x5919D90
	public void MarkResourceChanged(object target, string subLabel, string resNameOrUUID) { }

	[IDTag(0)]
	// RVA: 0x591A074 Offset: 0x591A074 VA: 0x591A074
	public void MarkResourceChanged(object target, string subLabel, ResourceID resId) { }

	// RVA: 0x591A270 Offset: 0x591A270 VA: 0x591A270
	public bool IsResourceChanged(object target, string fieldLabel, string resNameOrUUID) { }

	// RVA: 0x5917E24 Offset: 0x5917E24 VA: 0x5917E24
	public void ClearCustomResourceUsingMap() { }

	// RVA: 0x5918028 Offset: 0x5918028 VA: 0x5918028
	public void loadPolicy(List<MFGBDNOGGJB> policyList) { }

	// RVA: 0x5917B1C Offset: 0x5917B1C VA: 0x5917B1C
	public void .ctor() { }

	// RVA: 0x591A5D4 Offset: 0x591A5D4 VA: 0x591A5D4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RegisterResource // TypeDefIndex: 33356
{

	// Fields
	public DDBPKDMLJAE item; // 0x10
	public UGCResourcePackage ownerPackage; // 0x18
	public bool isFreeMemory; // 0x20
	public int dataSize; // 0x24

	// Methods

	// RVA: 0x591A760 Offset: 0x591A760 VA: 0x591A760
	public int FreeMemory() { }

	// RVA: 0x591A8AC Offset: 0x591A8AC VA: 0x591A8AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MemProfileData // TypeDefIndex: 33357
{

	// Fields
	public float TotalPackageDataSize; // 0x10
	public float TotalUnzipPackageDataSize; // 0x14
	public int PackageCount; // 0x18
	public int CreateWidgetCount; // 0x1C
	public int CallParentEntityIDChangedCount; // 0x20
	private Dictionary<int, int> m_bytesByResType; // 0x28

	// Methods

	// RVA: 0x591A8B4 Offset: 0x591A8B4 VA: 0x591A8B4 Slot: 3
	public override string ToString() { }

	// RVA: 0x591A9BC Offset: 0x591A9BC VA: 0x591A9BC
	public void LogWidgetProfile() { }

	// RVA: 0x591AA18 Offset: 0x591AA18 VA: 0x591AA18
	public void Add(MFABJLNMPLP resType, int bytesLength) { }

	// RVA: 0x591ABAC Offset: 0x591ABAC VA: 0x591ABAC
	public void DumpBytesByResType() { }

	// RVA: 0x591AE10 Offset: 0x591AE10 VA: 0x591AE10
	public void .ctor() { }

	// RVA: 0x591AE18 Offset: 0x591AE18 VA: 0x591AE18
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33358
{

	// Fields
	public static readonly UGCResourceManager.<>c <>9; // 0x0
	public static Action<bool, UGCResource> <>9__39_0; // 0x8

	// Methods

	// RVA: 0x591AE20 Offset: 0x591AE20 VA: 0x591AE20
	private static void .cctor() { }

	// RVA: 0x591AE84 Offset: 0x591AE84 VA: 0x591AE84
	public void .ctor() { }

	// RVA: 0x591AE8C Offset: 0x591AE8C VA: 0x591AE8C
	internal void <RegisterPackageResource>b__39_0(bool succ, UGCResource resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c__47<T> // TypeDefIndex: 33359
{

	// Fields
	public static readonly UGCResourceManager.<>c__47<T> <>9; // 0x0
	public static Action<bool, UGCResource> <>9__47_1; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3227C Offset: 0x7B3227C VA: 0x7B3227C
	|-UGCResourceManager.<>c__47<object>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3244C Offset: 0x7B3244C VA: 0x7B3244C
	|-UGCResourceManager.<>c__47<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void GEDBOOPAGGD(bool EHMFCKGNCNB, UGCResource MPEGFHIFMDN) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32454 Offset: 0x7B32454 VA: 0x7B32454
	|-UGCResourceManager.<>c__47<object>.GEDBOOPAGGD
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class APGLNACKGHF<T> // TypeDefIndex: 33360
{

	// Fields
	public UGCResourceManager GNOIJAKDDPN; // 0x0
	public T GDKLINMFMEL; // 0x0
	public Action<bool> GCHMCODJFBE; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B653D0 Offset: 0x7B653D0 VA: 0x7B653D0
	|-UGCResourceManager.APGLNACKGHF<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void CBANNHKELIJ(bool MHCMPCOMGIJ) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B653D8 Offset: 0x7B653D8 VA: 0x7B653D8
	|-UGCResourceManager.APGLNACKGHF<object>.CBANNHKELIJ
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class AFNOBKHHEEF<T> // TypeDefIndex: 33361
{

	// Fields
	public UGCResourceManager GNOIJAKDDPN; // 0x0
	public T DHOAGPPIFPJ; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B6469C Offset: 0x7B6469C VA: 0x7B6469C
	|-UGCResourceManager.AFNOBKHHEEF<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void GNKMKNNDNAA(bool MHCMPCOMGIJ) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B646A4 Offset: 0x7B646A4 VA: 0x7B646A4
	|-UGCResourceManager.AFNOBKHHEEF<object>.GNKMKNNDNAA
	*/

	// RVA: -1 Offset: -1
	internal void BPCDKDNGLFD(uint EIECGJDANGA, bool OMONHFKDODH, Object PPJNEMJPAPP) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B64700 Offset: 0x7B64700 VA: 0x7B64700
	|-UGCResourceManager.AFNOBKHHEEF<object>.BPCDKDNGLFD
	*/

	// RVA: -1 Offset: -1
	internal void FJACNIDGOLF(DDBPKDMLJAE KILAOLDFHOH) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B64800 Offset: 0x7B64800 VA: 0x7B64800
	|-UGCResourceManager.AFNOBKHHEEF<object>.FJACNIDGOLF
	*/

	// RVA: -1 Offset: -1
	internal void PBOEAAEEIIN(byte[] CGMGMCKHBPP, Exception CDDJHMBFOPB) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B64898 Offset: 0x7B64898 VA: 0x7B64898
	|-UGCResourceManager.AFNOBKHHEEF<object>.PBOEAAEEIIN
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class EGEDLCLODFJ<T> // TypeDefIndex: 33362
{

	// Fields
	public bool GNOOFIENJEO; // 0x0
	public UGCResourceManager.AFNOBKHHEEF<T> NHCFPECGFJJ; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7E37D8C Offset: 0x7E37D8C VA: 0x7E37D8C
	|-UGCResourceManager.EGEDLCLODFJ<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void MPLCPALGOBO(uint MNNEJHNGGAH, bool NMIDIEOBGPJ, Object HPAGJJHIIPB) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7E37D94 Offset: 0x7E37D94 VA: 0x7E37D94
	|-UGCResourceManager.EGEDLCLODFJ<object>.MPLCPALGOBO
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class MAFEAJLHEMJ<T> // TypeDefIndex: 33363
{

	// Fields
	public string AIKMJBBAACM; // 0x0
	public UGCResourceManager.EGEDLCLODFJ<T> GAOJNAEGLMM; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841A8B8 Offset: 0x841A8B8 VA: 0x841A8B8
	|-UGCResourceManager.MAFEAJLHEMJ<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void MCGAHPNOLEI(uint MNNEJHNGGAH, bool NMIDIEOBGPJ, Object HPAGJJHIIPB) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841A8C0 Offset: 0x841A8C0 VA: 0x841A8C0
	|-UGCResourceManager.MAFEAJLHEMJ<object>.MCGAHPNOLEI
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class IDGFHOLAKFD // TypeDefIndex: 33364
{

	// Fields
	public UGCResource JKJJPJEDDAN; // 0x10

	// Methods

	// RVA: 0x591AE90 Offset: 0x591AE90 VA: 0x591AE90
	public void .ctor() { }

	// RVA: 0x591AE98 Offset: 0x591AE98 VA: 0x591AE98
	internal void KNPPHHBADIC(uint EIECGJDANGA, bool OMONHFKDODH, Object PPJNEMJPAPP) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class NPHHBBNPPGO : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33365
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public UGCResourcePackage BPPCPNFLNHK; // 0x20
	public bool BIJBEPIKKGA; // 0x28
	public UGCResourceManager GNOIJAKDDPN; // 0x30
	private UnityWebRequest CMHBPADJIJC; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x591AF80 Offset: 0x591AF80 VA: 0x591AF80
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x591AFAC Offset: 0x591AFAC VA: 0x591AFAC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x591B0A4 Offset: 0x591B0A4 VA: 0x591B0A4 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x591BD4C Offset: 0x591BD4C VA: 0x591BD4C
	private void DLGEIJCFELG() { }

	[DebuggerHidden]
	// RVA: 0x591BE60 Offset: 0x591BE60 VA: 0x591BE60 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x591BE68 Offset: 0x591BE68 VA: 0x591BE68 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x591BEA8 Offset: 0x591BEA8 VA: 0x591BEA8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
