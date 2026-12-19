// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ConfigDataManager : SingletonModule<ConfigDataManager> // TypeDefIndex: 38866
{

	// Fields
	private static Dictionary<Type, Func<CSVBaseData>> s_StartupCsvConstructors; // 0x0
	public bool UnLoadNoCacheConfigText; // 0x12
	public List<Exception> CSVExceptions; // 0x18
	private static readonly object m_CSVExceptionsSync; // 0x8
	private Dictionary<int, List<CSVBaseData>> m_ConfigDataLists; // 0x20
	private Dictionary<int, Dictionary<string, CSVBaseData>> m_ConfigDataItemss; // 0x28
	private Dictionary<int, Dictionary<string, CSVBaseData>> m_ConfigDataItemssOriginal; // 0x30
	private Dictionary<int, AnonymousCSVAsyncDataMap> m_AsyncConfigDataItemss; // 0x38
	private Dictionary<int, ResourceID> m_ConfigLoadResID; // 0x40
	private Dictionary<ResourceID, bool> m_ResMT; // 0x48
	private int m_NeedMTResCount; // 0x50
	private object m_ResourceIDTextDicSync; // 0x58
	private Dictionary<ResourceID, TextReader> m_ResourceIDTextDic; // 0x60
	public static int MainThreadId; // 0x10
	private int m_CompletedWorkItemCount; // 0x68
	private static int m_WorkItemCount; // 0x14
	private HashSet<ResourceID> m_ReadBinaryConfig; // 0x70
	private HashSet<ResourceID> m_EncyptionConfig; // 0x78
	private static Dictionary<uint, List<CSVBaseData>> m_MultiThreadConfig; // 0x18
	private bool MultiThreadContainerAlive; // 0x80
	public static bool MultiThreadLoadAlive; // 0x20
	private Queue<ThreadPrama> m_PreloadTaskQueue; // 0x88
	private bool m_AllTaskAllocated; // 0x90
	private object m_PreloadTaskLock; // 0x98
	private static readonly object[] EmptyObjectArray; // 0x28
	private List<TextReader> m_WaitDisposeReaders; // 0xA0
	public List<Object> m_WaitUnloadResources; // 0xA8
	private const int DecryptionBufferSize = 61440;
	private byte[] m_DecryptionBuffer; // 0xB0
	public int m_DecryptorBlockSize; // 0xB8
	public ICryptoTransform m_Decryptor; // 0xC0
	private Thread[] m_PreloadCSVThread; // 0xC8

	// Properties
	public bool IsMainThread { get; }

	// Methods

	// RVA: 0x7175368 Offset: 0x7175368 VA: 0x7175368
	public static void BeginStartupCsvConstructors(Dictionary<Type, Func<CSVBaseData>> constructors) { }

	// RVA: 0x7175490 Offset: 0x7175490 VA: 0x7175490
	private static Func<CSVBaseData> GetStartupCsvConstructor(Type dataType) { }

	// RVA: 0x7175578 Offset: 0x7175578 VA: 0x7175578
	private static CSVBaseData InvokeStartupCsvConstructor(Func<CSVBaseData> constructor) { }

	// RVA: 0x7175660 Offset: 0x7175660 VA: 0x7175660
	public static void CompleteStartupCsvConstructors() { }

	// RVA: 0x71756C4 Offset: 0x71756C4 VA: 0x71756C4
	public void AddWaitUnloadResource(Object resource) { }

	// RVA: 0x71757A0 Offset: 0x71757A0 VA: 0x71757A0
	public void IncrementCompletedWorkItem() { }

	// RVA: 0x71757AC Offset: 0x71757AC VA: 0x71757AC
	public void AddException(Exception e) { }

	// RVA: 0x71759B4 Offset: 0x71759B4 VA: 0x71759B4
	public void WaitAllCSVEvent(bool needWarmUp = true) { }

	// RVA: 0x717663C Offset: 0x717663C VA: 0x717663C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x71766C8 Offset: 0x71766C8 VA: 0x71766C8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x7176A40 Offset: 0x7176A40 VA: 0x7176A40
	public void InitCsvDecryptionCache() { }

	// RVA: 0x7176AB0 Offset: 0x7176AB0 VA: 0x7176AB0
	public void ReleaseCsvDecryptionCache() { }

	// RVA: 0x7176AE4 Offset: 0x7176AE4 VA: 0x7176AE4
	private byte[] AcquireSharedBuffer() { }

	// RVA: 0x7176C30 Offset: 0x7176C30 VA: 0x7176C30
	private void ReleaseSharedBuffer(byte[] buffer) { }

	// RVA: 0x7176CE8 Offset: 0x7176CE8 VA: 0x7176CE8
	public void AddReadBinrayConfigResID(ResourceID resID) { }

	// RVA: 0x7176D8C Offset: 0x7176D8C VA: 0x7176D8C
	public void AddEncryptionConfigResID(ResourceID resID) { }

	// RVA: 0x7176E30 Offset: 0x7176E30 VA: 0x7176E30
	public void Clear() { }

	// RVA: 0x7176E94 Offset: 0x7176E94 VA: 0x7176E94
	public TextReader LoadCsvText(ResourceID resID, ref byte[] sharedBuffer) { }

	// RVA: 0x717758C Offset: 0x717758C VA: 0x717758C
	public TextReader LauncherLoadCsvText(string path, ref byte[] sharedBuffer) { }

	[Obsolete("Please use non-generic method List<CSVBaseData> LoadCSVNoCache(Type dataType, ResourceID resID)")]
	// RVA: -1 Offset: -1
	public List<T> LoadCSVNoCache<T>(ResourceID resID, bool isDashboardCheck = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EF90C Offset: 0x78EF90C VA: 0x78EF90C
	|-ConfigDataManager.LoadCSVNoCache<object>
	*/

	// RVA: 0x717777C Offset: 0x717777C VA: 0x717777C
	public List<CSVBaseData> LauncherLoadCSVNoCache(Type dataType, string path) { }

	// RVA: 0x7177948 Offset: 0x7177948 VA: 0x7177948
	public List<CSVBaseData> LoadCSVNoCache(Type dataType, ResourceID resID) { }

	// RVA: -1 Offset: -1
	public List<T> LoadCSVNoCacheCapSize<T>(ResourceID resID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F0304 Offset: 0x78F0304 VA: 0x78F0304
	|-ConfigDataManager.LoadCSVNoCacheCapSize<object>
	*/

	// RVA: -1 Offset: -1
	public List<T> LoadCSVDataByStream<T>(StreamReader stream) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EF7D0 Offset: 0x78EF7D0 VA: 0x78EF7D0
	|-ConfigDataManager.LoadCSVDataByStream<object>
	*/

	[Obsolete("Please use non-generic method void LoadCSVNoCache(Type dataType, ResourceID resID, ICollection<CSVBaseData> result)")]
	// RVA: -1 Offset: -1
	public void LoadCSVNoCache<T>(ResourceID resID, ref List<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EFFE0 Offset: 0x78EFFE0 VA: 0x78EFFE0
	|-ConfigDataManager.LoadCSVNoCache<object>
	*/

	// RVA: 0x71780A8 Offset: 0x71780A8 VA: 0x71780A8
	public void LoadCSVNoCache(Type dataType, ResourceID resID, List<CSVBaseData> result) { }

	// RVA: -1 Offset: -1
	public void LoadCSVNoCache<T>(ResourceID resID, Dictionary<uint, T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EFCD4 Offset: 0x78EFCD4 VA: 0x78EFCD4
	|-ConfigDataManager.LoadCSVNoCache<object>
	*/

	// RVA: -1 Offset: -1
	public void LoadCSVNoCacheCapSize<T>(ResourceID resID, out List<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F0750 Offset: 0x78F0750 VA: 0x78F0750
	|-ConfigDataManager.LoadCSVNoCacheCapSize<object>
	*/

	// RVA: -1 Offset: -1
	public void LoadCSVNoCacheCapSize<T>(ResourceID resID, out Dictionary<uint, T> result, int capsize = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F0BB0 Offset: 0x78F0BB0 VA: 0x78F0BB0
	|-ConfigDataManager.LoadCSVNoCacheCapSize<object>
	*/

	// RVA: -1 Offset: -1
	public void LoadCSVNoCacheCapSize<T>(ResourceID resID, out IntervalTreeDic<T> result, bool sorted, int capsize = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F1028 Offset: 0x78F1028 VA: 0x78F1028
	|-ConfigDataManager.LoadCSVNoCacheCapSize<object>
	*/

	// RVA: 0x7179048 Offset: 0x7179048 VA: 0x7179048
	public void LoadCSV(Type dataType, ResourceID resID) { }

	// RVA: -1 Offset: -1
	public List<CSVBaseData> GetDataList<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EF64C Offset: 0x78EF64C VA: 0x78EF64C
	|-ConfigDataManager.GetDataList<object>
	*/

	// RVA: 0x7179550 Offset: 0x7179550 VA: 0x7179550
	public List<CSVBaseData> GetDataList(Type dataType) { }

	// RVA: -1 Offset: -1
	public Dictionary<string, CSVBaseData> GetDataDictionary<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EF3DC Offset: 0x78EF3DC VA: 0x78EF3DC
	|-ConfigDataManager.GetDataDictionary<object>
	*/

	// RVA: 0x717965C Offset: 0x717965C VA: 0x717965C
	public Dictionary<string, CSVBaseData> GetDataDictionary(Type dataType) { }

	// RVA: -1 Offset: -1
	public T GetData<T>(string key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EF09C Offset: 0x78EF09C VA: 0x78EF09C
	|-ConfigDataManager.GetData<object>
	*/

	// RVA: 0x7179764 Offset: 0x7179764 VA: 0x7179764
	private static string GetDataListsKey(Type dataType) { }

	// RVA: -1 Offset: -1
	public void OverwriteData<T>(string key, T data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F1C9C Offset: 0x78F1C9C VA: 0x78F1C9C
	|-ConfigDataManager.OverwriteData<object>
	*/

	// RVA: 0x71797A0 Offset: 0x71797A0 VA: 0x71797A0
	public void CleanOverwriteData() { }

	// RVA: -1 Offset: -1
	private string GetDataItemKey<T>(string pKey) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EF55C Offset: 0x78EF55C VA: 0x78EF55C
	|-ConfigDataManager.GetDataItemKey<object>
	*/

	// RVA: -1 Offset: -1
	public static List<T> ParseCSV<T>(string csvText) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F20DC Offset: 0x78F20DC VA: 0x78F20DC
	|-ConfigDataManager.ParseCSV<object>
	*/

	// RVA: 0x7179BF4 Offset: 0x7179BF4 VA: 0x7179BF4
	public static List<CSVBaseData> ParseCSV(Type dataType, string csvText) { }

	// RVA: -1 Offset: -1
	public static List<T> ParseCSV<T>(TextReader csvText) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F21A8 Offset: 0x78F21A8 VA: 0x78F21A8
	|-ConfigDataManager.ParseCSV<object>
	*/

	// RVA: 0x7177890 Offset: 0x7177890 VA: 0x7177890
	public static List<CSVBaseData> ParseCSV(Type dataType, TextReader csvText) { }

	// RVA: -1 Offset: -1
	public static List<T> ParseCSVCapSize<T>(TextReader csvText) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F3CBC Offset: 0x78F3CBC VA: 0x78F3CBC
	|-ConfigDataManager.ParseCSVCapSize<object>
	*/

	// RVA: 0x7179C90 Offset: 0x7179C90 VA: 0x7179C90
	private static int LineCount(string str) { }

	// RVA: -1 Offset: -1
	public static void ParseCSV<T>(TextReader csvText, out List<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F3A14 Offset: 0x78F3A14 VA: 0x78F3A14
	|-ConfigDataManager.ParseCSV<object>
	*/

	// RVA: -1 Offset: -1
	public static void ParseCSV<T>(TextReader reader, ICollection<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F22C4 Offset: 0x78F22C4 VA: 0x78F22C4
	|-ConfigDataManager.ParseCSV<object>
	*/

	// RVA: 0x7178364 Offset: 0x7178364 VA: 0x7178364
	public static void ParseCSV(Type dataType, TextReader reader, ICollection<CSVBaseData> result) { }

	// RVA: -1 Offset: -1
	public static void ParseCSV<T>(TextReader csvText, out Dictionary<uint, T> result, int capSize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F3B68 Offset: 0x78F3B68 VA: 0x78F3B68
	|-ConfigDataManager.ParseCSV<object>
	*/

	// RVA: -1 Offset: -1
	public static void ParseCSV<T>(TextReader reader, IDictionary<uint, T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F2E68 Offset: 0x78F2E68 VA: 0x78F2E68
	|-ConfigDataManager.ParseCSV<object>
	*/

	// RVA: -1 Offset: -1
	public static void SerializeBinary<T>(StreamReader reader, IDictionary<uint, T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F3F30 Offset: 0x78F3F30 VA: 0x78F3F30
	|-ConfigDataManager.SerializeBinary<object>
	*/

	// RVA: -1 Offset: -1
	public static void SerializeBinary<T>(StreamReader reader, out Dictionary<uint, T> result, int capSize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F444C Offset: 0x78F444C VA: 0x78F444C
	|-ConfigDataManager.SerializeBinary<object>
	*/

	// RVA: 0x7179D54 Offset: 0x7179D54 VA: 0x7179D54
	private static void SerializeBinary(Type dataType, StreamReader reader, ConfigDataManager.AddInstanceToICollection addToCollectionFunc) { }

	// RVA: 0x717A344 Offset: 0x717A344 VA: 0x717A344
	private static string DeserializeExceptionMessage(Type dataType, Exception e) { }

	// RVA: -1 Offset: -1
	public static void SerializeBinary<T>(StreamReader reader, ICollection<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F3D74 Offset: 0x78F3D74 VA: 0x78F3D74
	|-ConfigDataManager.SerializeBinary<object>
	*/

	// RVA: 0x7177FA8 Offset: 0x7177FA8 VA: 0x7177FA8
	public static void SerializeBinary(Type dataType, StreamReader reader, ICollection<CSVBaseData> result) { }

	// RVA: -1 Offset: -1
	public T LoadScriptObject<T>(ResourceID resID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F14BC Offset: 0x78F14BC VA: 0x78F14BC
	|-ConfigDataManager.LoadScriptObject<object>
	*/

	// RVA: 0x717A4D0 Offset: 0x717A4D0 VA: 0x717A4D0
	private void UnLoadCachedConfigByDataType(Type _type) { }

	// RVA: 0x717A608 Offset: 0x717A608 VA: 0x717A608
	public void UnloadCachedConfigs(List<Type> typeList) { }

	// RVA: -1 Offset: -1
	public void UnLoadCSVManually<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F45A0 Offset: 0x78F45A0 VA: 0x78F45A0
	|-ConfigDataManager.UnLoadCSVManually<object>
	|
	|-RVA: 0x78F46BC Offset: 0x78F46BC VA: 0x78F46BC
	|-ConfigDataManager.UnLoadCSVManually<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x717A6A8 Offset: 0x717A6A8 VA: 0x717A6A8
	public void ReloadCachedConfigs(List<Type> typeList) { }

	// RVA: 0x71793E0 Offset: 0x71793E0 VA: 0x71793E0
	private void AsyncLoadAnnoymousCSV(ResourceID resID, Type type) { }

	// RVA: 0x717A7FC Offset: 0x717A7FC VA: 0x717A7FC
	public void AddCSVText(ResourceID resID, TextReader reader) { }

	// RVA: 0x717A920 Offset: 0x717A920 VA: 0x717A920
	public void RemoveCSVText(ResourceID resID) { }

	// RVA: 0x7176BB0 Offset: 0x7176BB0 VA: 0x7176BB0
	public bool get_IsMainThread() { }

	// RVA: 0x717931C Offset: 0x717931C VA: 0x717931C
	private bool IsCSVLoaded(Type _type) { }

	// RVA: 0x717AA80 Offset: 0x717AA80 VA: 0x717AA80
	private void AddLoadedCSV(Type _type, ResourceID resID, ref List<CSVBaseData> result) { }

	// RVA: 0x717ACF8 Offset: 0x717ACF8 VA: 0x717ACF8
	private void AddItemss(Type _type, out Dictionary<string, CSVBaseData> tmpDic) { }

	// RVA: 0x717AED8 Offset: 0x717AED8 VA: 0x717AED8
	public void MultiThreadPreloadCSVData(List<KeyValuePair<ResourceID, Type>> preloadCSVInfo, Action mainThreadWork, bool Wait = true) { }

	// RVA: 0x717B108 Offset: 0x717B108 VA: 0x717B108
	public void ReleaseMultiThreadConfigMemory() { }

	// RVA: 0x717B230 Offset: 0x717B230 VA: 0x717B230
	private void InitPreloadWork(int configCount) { }

	// RVA: 0x71764B4 Offset: 0x71764B4 VA: 0x71764B4
	private void EndPreloadWork() { }

	// RVA: 0x717B568 Offset: 0x717B568 VA: 0x717B568
	private void AllocateWork(List<KeyValuePair<ResourceID, Type>> preloadCSVInfo) { }

	// RVA: 0x717B434 Offset: 0x717B434 VA: 0x717B434
	private void PrepareThread() { }

	// RVA: 0x717642C Offset: 0x717642C VA: 0x717642C
	private void ReleaseThread(Thread[] threadContainer) { }

	// RVA: 0x7175F54 Offset: 0x7175F54 VA: 0x7175F54
	private void PreloadCSVDataWork() { }

	// RVA: 0x717B9F4 Offset: 0x717B9F4 VA: 0x717B9F4
	private void EnqueuePreloadTaskQueue(ThreadPrama param) { }

	// RVA: 0x717BB10 Offset: 0x717BB10 VA: 0x717BB10
	private ThreadPrama DequeuePreloadTaskQueue() { }

	// RVA: -1 Offset: -1
	private static List<T> GetCSVListFromMultiThreadLoad<T>(uint resourceID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EE804 Offset: 0x78EE804 VA: 0x78EE804
	|-ConfigDataManager.GetCSVListFromMultiThreadLoad<object>
	*/

	// RVA: 0x7177C08 Offset: 0x7177C08 VA: 0x7177C08
	private static List<CSVBaseData> GetCSVListFromMultiThreadLoad(uint resourceID) { }

	// RVA: -1 Offset: -1
	private bool GetCSVDictFromMultiThreadLoad<T>(uint resourceID, IDictionary<uint, T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EDE1C Offset: 0x78EDE1C VA: 0x78EDE1C
	|-ConfigDataManager.GetCSVDictFromMultiThreadLoad<object>
	*/

	// RVA: -1 Offset: -1
	private static Dictionary<uint, T> GetCSVDictFromMultiThreadLoad<T>(uint resourceID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78ED588 Offset: 0x78ED588 VA: 0x78ED588
	|-ConfigDataManager.GetCSVDictFromMultiThreadLoad<object>
	*/

	// RVA: 0x7179178 Offset: 0x7179178 VA: 0x7179178
	private void AddPreloadCSVToLoadedContainer(Type dataType, List<CSVBaseData> preloadResult, uint resID) { }

	// RVA: -1 Offset: -1
	private void LoopCallAfterParseData<T>(List<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F1B3C Offset: 0x78F1B3C VA: 0x78F1B3C
	|-ConfigDataManager.LoopCallAfterParseData<object>
	*/

	// RVA: -1 Offset: -1
	private void LoopCallAfterParseData<T>(ICollection<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F165C Offset: 0x78F165C VA: 0x78F165C
	|-ConfigDataManager.LoopCallAfterParseData<object>
	*/

	// RVA: 0x717BCD0 Offset: 0x717BCD0 VA: 0x717BCD0
	private static bool CallAfterParseData(CSVBaseData data, int lineIndex) { }

	// RVA: 0x7177EF0 Offset: 0x7177EF0 VA: 0x7177EF0
	public bool IsBinaryCSV(uint resID) { }

	// RVA: 0x717C004 Offset: 0x717C004 VA: 0x717C004
	public bool IsEncyptionCSV(uint resID) { }

	// RVA: 0x717C0BC Offset: 0x717C0BC VA: 0x717C0BC
	public void .ctor() { }

	// RVA: 0x717C478 Offset: 0x717C478 VA: 0x717C478
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class AddInstanceToICollection : MulticastDelegate // TypeDefIndex: 38863
{

	// Methods

	// RVA: 0x717A3AC Offset: 0x717A3AC VA: 0x717A3AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x717C808 Offset: 0x717C808 VA: 0x717C808 Slot: 13
	public virtual void Invoke(CSVBaseData o);

	// RVA: 0x717C81C Offset: 0x717C81C VA: 0x717C81C Slot: 14
	public virtual IAsyncResult BeginInvoke(CSVBaseData o, AsyncCallback callback, object object);

	// RVA: 0x717C86C Offset: 0x717C86C VA: 0x717C86C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass87_0<T> // TypeDefIndex: 38864
{

	// Fields
	public ICollection<T> result; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3D354 Offset: 0x7B3D354 VA: 0x7B3D354
	|-ConfigDataManager.<>c__DisplayClass87_0<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <SerializeBinary>b__0(CSVBaseData obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3D35C Offset: 0x7B3D35C VA: 0x7B3D35C
	|-ConfigDataManager.<>c__DisplayClass87_0<object>.<SerializeBinary>b__0
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass88_0 // TypeDefIndex: 38865
{

	// Fields
	public ICollection<CSVBaseData> result; // 0x10

	// Methods

	// RVA: 0x717A3A4 Offset: 0x717A3A4 VA: 0x717A3A4
	public void .ctor() { }

	// RVA: 0x717C878 Offset: 0x717C878 VA: 0x717C878
	internal void <SerializeBinary>b__0(CSVBaseData obj) { }
}
