// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourcePackage // TypeDefIndex: 33368
{

	// Fields
	private JMJLPHIHEOL m_data; // 0x10
	private bool m_isLoading; // 0x18
	private string m_baseAbUrl; // 0x20
	private string m_packageUrl; // 0x28
	private string m_localFilePath; // 0x30
	private bool m_isCanFreeMemory; // 0x38
	private static byte[] m_zipMagicNumber; // 0x0
	public UGCVFSBase VFS; // 0x40

	// Properties
	public bool IsCanFreeMemory { get; set; }
	public bool IsLoading { get; set; }
	public string BaseAbUrl { get; set; }
	public string PackageUrl { get; set; }
	public string LocalFilePath { get; set; }
	public JMJLPHIHEOL PackageData { get; set; }
	public string UUID { get; }
	public bool IsUnityAssetBundle { get; }
	public bool IsFFBuildinResource { get; }
	public bool IsVFSPackage { get; }

	// Methods

	// RVA: 0x591A84C Offset: 0x591A84C VA: 0x591A84C
	public bool get_IsCanFreeMemory() { }

	// RVA: 0x591BEB0 Offset: 0x591BEB0 VA: 0x591BEB0
	public void set_IsCanFreeMemory(bool value) { }

	// RVA: 0x591BF10 Offset: 0x591BF10 VA: 0x591BF10
	public bool get_IsLoading() { }

	// RVA: 0x591B7FC Offset: 0x591B7FC VA: 0x591B7FC
	public void set_IsLoading(bool value) { }

	// RVA: 0x591BF70 Offset: 0x591BF70 VA: 0x591BF70
	public string get_BaseAbUrl() { }

	// RVA: 0x591BFD0 Offset: 0x591BFD0 VA: 0x591BFD0
	public void set_BaseAbUrl(string value) { }

	// RVA: 0x591B864 Offset: 0x591B864 VA: 0x591B864
	public string get_PackageUrl() { }

	// RVA: 0x591C040 Offset: 0x591C040 VA: 0x591C040
	public void set_PackageUrl(string value) { }

	// RVA: 0x591C0B0 Offset: 0x591C0B0 VA: 0x591C0B0
	public string get_LocalFilePath() { }

	// RVA: 0x591C110 Offset: 0x591C110 VA: 0x591C110
	public void set_LocalFilePath(string value) { }

	// RVA: 0x591C178 Offset: 0x591C178 VA: 0x591C178
	public JMJLPHIHEOL get_PackageData() { }

	// RVA: 0x591C1D0 Offset: 0x591C1D0 VA: 0x591C1D0
	public void set_PackageData(JMJLPHIHEOL value) { }

	// RVA: 0x591BCB4 Offset: 0x591BCB4 VA: 0x591BCB4
	public string get_UUID() { }

	// RVA: 0x591C238 Offset: 0x591C238 VA: 0x591C238
	public bool get_IsUnityAssetBundle() { }

	// RVA: 0x591C2B8 Offset: 0x591C2B8 VA: 0x591C2B8
	public bool get_IsFFBuildinResource() { }

	// RVA: 0x591C338 Offset: 0x591C338 VA: 0x591C338
	public void RemapItemData(JMJLPHIHEOL data) { }

	// RVA: 0x591C468 Offset: 0x591C468 VA: 0x591C468
	public void ReleaseMemoryAndResource() { }

	// RVA: 0x591C5B4 Offset: 0x591C5B4 VA: 0x591C5B4
	public static bool FastCheckIsZipedPackageData(byte[] rawData) { }

	// RVA: 0x591C764 Offset: 0x591C764 VA: 0x591C764
	public static JMJLPHIHEOL DecodeData(byte[] rawData) { }

	// RVA: 0x591BBD0 Offset: 0x591BBD0 VA: 0x591BBD0
	public void LoadFromData(byte[] dataArray, bool registerToManager) { }

	// RVA: 0x591D2E8 Offset: 0x591D2E8 VA: 0x591D2E8
	public bool get_IsVFSPackage() { }

	// RVA: 0x591D350 Offset: 0x591D350 VA: 0x591D350
	public void LoadFromVFSPackage(string localFilePath, bool registerToManager) { }

	// RVA: 0x591DD08 Offset: 0x591DD08 VA: 0x591DD08
	public void LoadFromVFSPackageMemory(byte[] vfsData, bool registerToManager) { }

	// RVA: 0x591D054 Offset: 0x591D054 VA: 0x591D054
	public void LoadFromPackage(JMJLPHIHEOL data, bool registerToManager) { }

	// RVA: 0x591B8C4 Offset: 0x591B8C4 VA: 0x591B8C4
	public void ReloadFromData(byte[] dataArray, bool registerToManager) { }

	// RVA: 0x591E258 Offset: 0x591E258 VA: 0x591E258
	public void AutoMappingABUrl(string abBaseUrl) { }

	// RVA: 0x591E3DC Offset: 0x591E3DC VA: 0x591E3DC
	public DDBPKDMLJAE GetResourceItemData(string uuid) { }

	[IteratorStateMachine]
	// RVA: 0x591E4E8 Offset: 0x591E4E8 VA: 0x591E4E8
	public IEnumerator CorLoadWebResData(string resUUID, Action<DDBPKDMLJAE> callback) { }

	// RVA: -1 Offset: -1
	public static bool FromProbufBytes<T>(byte[] dataBytes, out T data, int dataStartIndex = 0, int useDataLength = -1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C5610 Offset: 0x79C5610 VA: 0x79C5610
	|-UGCResourcePackage.FromProbufBytes<object>
	|
	|-RVA: 0x79C5A18 Offset: 0x79C5A18 VA: 0x79C5A18
	|-UGCResourcePackage.FromProbufBytes<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool ToProtoBufBytes<T>(T data, out byte[] dataBytes) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C5E6C Offset: 0x79C5E6C VA: 0x79C5E6C
	|-UGCResourcePackage.ToProtoBufBytes<object>
	|
	|-RVA: 0x79C61A0 Offset: 0x79C61A0 VA: 0x79C61A0
	|-UGCResourcePackage.ToProtoBufBytes<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x591E600 Offset: 0x591E600 VA: 0x591E600
	public void .ctor() { }

	// RVA: 0x591E610 Offset: 0x591E610 VA: 0x591E610
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CorLoadWebResData>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33367
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UGCResourcePackage <>4__this; // 0x20
	public string resUUID; // 0x28
	public Action<DDBPKDMLJAE> callback; // 0x30
	private DDBPKDMLJAE <resItem>5__2; // 0x38
	private UnityWebRequest <request>5__3; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x591E5D4 Offset: 0x591E5D4 VA: 0x591E5D4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x591E6AC Offset: 0x591E6AC VA: 0x591E6AC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x591E7A4 Offset: 0x591E7A4 VA: 0x591E7A4 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x591EBD8 Offset: 0x591EBD8 VA: 0x591EBD8
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x591ECEC Offset: 0x591ECEC VA: 0x591ECEC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x591ECF4 Offset: 0x591ECF4 VA: 0x591ECF4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x591ED34 Offset: 0x591ED34 VA: 0x591ED34 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
