// Dll : Assembly-CSharp.dll
// Namespace: 
public class UnityMobileInfoViewer // TypeDefIndex: 261
{

	// Fields
	private static readonly byte[] s_EmptyResponse; // 0x0
	private static readonly UnityMobileInfoViewer s_Instance; // 0x8
	private readonly Dictionary<string, Action<byte[], Action<byte[], Exception>>> m_UrlHandlers; // 0x10
	private static readonly Dictionary<string, Type> m_TypeCache; // 0x10
	private static readonly Dictionary<Type, UnityMobileInfoViewer.ValueConverter> s_ValueConverters; // 0x18

	// Properties
	public static UnityMobileInfoViewer Instance { get; }

	// Methods

	// RVA: 0x1567AD8 Offset: 0x1567AD8 VA: 0x1567AD8
	public static UnityMobileInfoViewer get_Instance() { }

	// RVA: 0x1567B54 Offset: 0x1567B54 VA: 0x1567B54
	private void .ctor() { }

	// RVA: 0x1568558 Offset: 0x1568558 VA: 0x1568558
	public void StartServer() { }

	// RVA: 0x156855C Offset: 0x156855C VA: 0x156855C
	public void HandleRequestAsync(string path, byte[] requestData, Action<byte[], Exception> onComplete) { }

	// RVA: -1 Offset: -1
	private static T GetRequest<T>(byte[] request) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EC984 Offset: 0x79EC984 VA: 0x79EC984
	|-UnityMobileInfoViewer.GetRequest<object>
	*/

	// RVA: 0x1568708 Offset: 0x1568708 VA: 0x1568708
	private static byte[] SerializeToBytes(object obj) { }

	// RVA: 0x15688F0 Offset: 0x15688F0 VA: 0x15688F0
	private static void CompleteWithResponse(object responseObj, Action<byte[], Exception> onComplete) { }

	// RVA: 0x1568498 Offset: 0x1568498 VA: 0x1568498
	private static Action<byte[], Action<byte[], Exception>> WrapSync(Func<byte[], object> handler) { }

	// RVA: 0x1568A50 Offset: 0x1568A50 VA: 0x1568A50
	private object OnConnect(byte[] request) { }

	// RVA: 0x1568AD4 Offset: 0x1568AD4 VA: 0x1568AD4
	private void OnHierarchy(byte[] request, Action<byte[], Exception> onComplete) { }

	// RVA: 0x1569A54 Offset: 0x1569A54 VA: 0x1569A54
	private object OnStopGame(byte[] request) { }

	// RVA: 0x1569234 Offset: 0x1569234 VA: 0x1569234
	private void StopGame(bool state) { }

	// RVA: 0x156924C Offset: 0x156924C VA: 0x156924C
	private Scene GetDontDestroyOnLoadScene() { }

	[IteratorStateMachine]
	// RVA: 0x15699C0 Offset: 0x15699C0 VA: 0x15699C0
	private IEnumerator CaptureHierarchyScreenCoroutine(Hierarchy hierarchy, Action<byte[], Exception> onComplete) { }

	// RVA: 0x1569CAC Offset: 0x1569CAC VA: 0x1569CAC
	private static byte[] CaptureScreenJpg() { }

	// RVA: 0x15694D0 Offset: 0x15694D0 VA: 0x15694D0
	private void TraverseHierarchyNode(GameObject gameObject, HierarchyNode parentNode) { }

	// RVA: 0x156A26C Offset: 0x156A26C VA: 0x156A26C
	private object OnCommandSetActive(byte[] request) { }

	// RVA: 0x156A5B4 Offset: 0x156A5B4 VA: 0x156A5B4
	private object OnCommandSetComponentEnable(byte[] request) { }

	// RVA: 0x156A974 Offset: 0x156A974 VA: 0x156A974
	private object OnGetFieldInfo(byte[] request) { }

	// RVA: 0x156AE4C Offset: 0x156AE4C VA: 0x156AE4C
	private object OnGetPropertyInfo(byte[] request) { }

	// RVA: 0x156B324 Offset: 0x156B324 VA: 0x156B324
	private object OnChangeValue(byte[] request) { }

	// RVA: 0x156A3C8 Offset: 0x156A3C8 VA: 0x156A3C8
	private GameObject GetGameObject(int instanceID) { }

	// RVA: 0x156A82C Offset: 0x156A82C VA: 0x156A82C
	private Component GetComponent(int instanceID, GameObject gameObject) { }

	// RVA: 0x156A11C Offset: 0x156A11C VA: 0x156A11C
	private static void GetComponentEnabled(Component component, out bool canEnabled, out bool enable) { }

	// RVA: 0x156B9FC Offset: 0x156B9FC VA: 0x156B9FC
	private object OnGetResourceInfo(byte[] request) { }

	// RVA: 0x156C600 Offset: 0x156C600 VA: 0x156C600
	private object OnGetLocInfo(byte[] request) { }

	// RVA: 0x156B59C Offset: 0x156B59C VA: 0x156B59C
	public static void ChangeValue(object object, string url, string value) { }

	// RVA: 0x156C988 Offset: 0x156C988 VA: 0x156C988
	private static void ChangeMemberValueByUrl(Type type, object memberValue, string url, string value, Action<object> setValue) { }

	// RVA: 0x156D1E8 Offset: 0x156D1E8 VA: 0x156D1E8
	private static void ChangeDictionaryValueByUrl(IDictionary dictionary, string url, string value) { }

	// RVA: 0x156C8C0 Offset: 0x156C8C0 VA: 0x156C8C0
	private static string GetFirstObjectNameByUrl(ref string url) { }

	// RVA: 0x156AB80 Offset: 0x156AB80 VA: 0x156AB80
	private static List<UnityMobileInfoViewerValue> GetFieldByObject(object object, string aqn, int depth = 3) { }

	// RVA: 0x156B058 Offset: 0x156B058 VA: 0x156B058
	private static List<UnityMobileInfoViewerValue> GetPropertyByObject(object object, string aqn, int depth = 3) { }

	// RVA: 0x156DE14 Offset: 0x156DE14 VA: 0x156DE14
	private static List<UnityMobileInfoViewerValue> GetPropertyAndFieldByObject(object object, string aqn, int depth = 3) { }

	// RVA: 0x156DA80 Offset: 0x156DA80 VA: 0x156DA80
	private static Type GetTypeWithAqn(string aqn) { }

	// RVA: 0x156DBFC Offset: 0x156DBFC VA: 0x156DBFC
	private static UnityMobileInfoViewerValue CreateUnityMobileInfoViewerValueWithFieldInfo(FieldInfo fieldInfo, object obj, int depth) { }

	// RVA: 0x156DCFC Offset: 0x156DCFC VA: 0x156DCFC
	private static UnityMobileInfoViewerValue CreateUnityMobileInfoViewerValueWithPropertyInfo(PropertyInfo propertyInfo, object obj, int depth) { }

	// RVA: 0x156DF24 Offset: 0x156DF24 VA: 0x156DF24
	private static UnityMobileInfoViewerValue CreateUnityMobileInfoViewerInternal(string name, Type type, object valueObj, int depth, bool isField) { }

	// RVA: 0x156F4A8 Offset: 0x156F4A8 VA: 0x156F4A8
	private static UnityMobileInfoViewerBounds CreateUnityMobileInfoViewerBounds(Bounds bounds) { }

	// RVA: 0x156F778 Offset: 0x156F778 VA: 0x156F778
	private static UnityMobileInfoViewerVector2 CreateUnityMobileInfoViewerVector2(Vector2 vector) { }

	// RVA: 0x156F6F4 Offset: 0x156F6F4 VA: 0x156F6F4
	private static UnityMobileInfoViewerVector3 CreateUnityMobileInfoViewerVector3(Vector3 vector) { }

	// RVA: 0x156F7EC Offset: 0x156F7EC VA: 0x156F7EC
	private static UnityMobileInfoViewerVector4 CreateUnityMobileInfoViewerVector4(Vector4 vector) { }

	// RVA: 0x156F874 Offset: 0x156F874 VA: 0x156F874
	private static UnityMobileInfoViewerColor CreateUnityMobileInfoViewerColor(Color color) { }

	// RVA: 0x156F8FC Offset: 0x156F8FC VA: 0x156F8FC
	private static UnityMobileInfoViewerRect CreateUnityMobileInfoViewerRect(Rect rect) { }

	// RVA: 0x156FB98 Offset: 0x156FB98 VA: 0x156FB98
	private static UnityMobileInfoViewerBoundsInt CreateUnityMobileInfoViewerBoundsInt(BoundsInt boundsInt) { }

	// RVA: 0x15703B8 Offset: 0x15703B8 VA: 0x15703B8
	private static UnityMobileInfoViewerRectInt CreateUnityMobileInfoViewerRectInt(RectInt rectInt) { }

	// RVA: 0x1570878 Offset: 0x1570878 VA: 0x1570878
	private static UnityMobileInfoViewerVector2Int CreateUnityMobileInfoViewerVector2Int(Vector2Int vector) { }

	// RVA: 0x1570218 Offset: 0x1570218 VA: 0x1570218
	private static UnityMobileInfoViewerVector3Int CreateUnityMobileInfoViewerVector3Int(Vector3Int vector) { }

	// RVA: 0x15708E8 Offset: 0x15708E8 VA: 0x15708E8
	private static UnityMobileInfoViewerQuaternion CreateQuaternion(Quaternion quat) { }

	// RVA: 0x156E4D0 Offset: 0x156E4D0 VA: 0x156E4D0
	private static UnityMobileInfoViewerDictionary CreateDictionary(IDictionary iDictionary, int depth, bool isField) { }

	// RVA: 0x156EF4C Offset: 0x156EF4C VA: 0x156EF4C
	private static UnityMobileInfoViewerList CreateList(IList iList, int depth, bool isField) { }

	// RVA: 0x1570A78 Offset: 0x1570A78 VA: 0x1570A78
	private object OnHotUpdateFileInfo(byte[] request) { }

	// RVA: 0x157112C Offset: 0x157112C VA: 0x157112C
	private object OnOptionalFileInfo(byte[] request) { }

	// RVA: 0x1571564 Offset: 0x1571564 VA: 0x1571564
	private object OnLoadedAssetBundles(byte[] request) { }

	// RVA: 0x1570FA8 Offset: 0x1570FA8 VA: 0x1570FA8
	private ABFileInfo FileInfo2ABFileInfo(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x1571A04 Offset: 0x1571A04 VA: 0x1571A04
	private object OnAssetbundleDependencies(byte[] request) { }

	// RVA: 0x1571BB0 Offset: 0x1571BB0 VA: 0x1571BB0
	private void GetDependencies(string ab, List<AbDependencyInfo> depInfos) { }

	// RVA: 0x1571F08 Offset: 0x1571F08 VA: 0x1571F08
	private object OnGetDirectory(byte[] request) { }

	// RVA: 0x15728B0 Offset: 0x15728B0 VA: 0x15728B0
	private object OnGetFileContent(byte[] request) { }

	// RVA: 0x1572BA4 Offset: 0x1572BA4 VA: 0x1572BA4
	private object OnDeleteFile(byte[] request) { }

	// RVA: 0x1572E58 Offset: 0x1572E58 VA: 0x1572E58
	private object OnRenameFile(byte[] request) { }

	// RVA: 0x15736D0 Offset: 0x15736D0 VA: 0x15736D0
	private object OnUploadFile(byte[] request) { }

	// RVA: 0x1572160 Offset: 0x1572160 VA: 0x1572160
	private static string ResolveSafeAbsolutePath(string relativePath, string rootType, out string rootPath, out string error) { }

	// RVA: 0x15732FC Offset: 0x15732FC VA: 0x15732FC
	private static bool IsPathSafe(string path, string rootPath) { }

	// RVA: 0x1572288 Offset: 0x1572288 VA: 0x1572288
	private void GetDirectoryEntries(string path, List<FileSystemEntry> entries, bool recursive, int maxDepth, int currentDepth, string rootPath) { }

	// RVA: 0x1573B14 Offset: 0x1573B14 VA: 0x1573B14
	private static string GetRootPath(string rootType) { }

	// RVA: 0x1573BEC Offset: 0x1573BEC VA: 0x1573BEC
	private static string GetAbsolutePathFromRelative(string relativePath, string rootPath) { }

	// RVA: 0x157342C Offset: 0x157342C VA: 0x157342C
	private static string GetRelativePathFromAbsolute(string absolutePath, string rootPath) { }

	// RVA: 0x1573CF8 Offset: 0x1573CF8 VA: 0x1573CF8
	private object OnGetUIModelList(byte[] request) { }

	// RVA: 0x1574318 Offset: 0x1574318 VA: 0x1574318
	private object OnGetUIModelData(byte[] request) { }

	// RVA: 0x15740D0 Offset: 0x15740D0 VA: 0x15740D0
	private List<UIBaseModel> GetUIModelsFromManager() { }

	// RVA: 0x15745A4 Offset: 0x15745A4 VA: 0x15745A4
	private UIBaseModel FindUIModelByName(string modelName) { }

	// RVA: 0x1574748 Offset: 0x1574748 VA: 0x1574748
	private List<UIModelFieldInfo> GetUIModelFieldInfos(UIBaseModel model) { }

	// RVA: 0x1574E84 Offset: 0x1574E84 VA: 0x1574E84
	private UIModelFieldInfo CreateUIModelFieldInfo(string name, Type type, object value, int fieldType, int depth, HashSet<object> visitedObjects) { }

	// RVA: 0x1576088 Offset: 0x1576088 VA: 0x1576088
	private object OnSendUDPPacket(byte[] request) { }

	// RVA: 0x1576A88 Offset: 0x1576A88 VA: 0x1576A88
	private Type FindTypeInLoadedAssemblies(string typeName) { }

	// RVA: 0x1576DC8 Offset: 0x1576DC8 VA: 0x1576DC8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class Url // TypeDefIndex: 255
{

	// Fields
	public const string Connect = "connect";
	public const string Hierarchy = "hierarchy";
	public const string CommandSetActive = "commandsetactive";
	public const string GetResourceInfo = "getresourceindo";
	public const string GetLocInfo = "getlocinfo";
	public const string CommandSetComponentEnable = "commandsetcomponentenable";
	public const string GetFieldInfo = "getfieldinfo";
	public const string GetPropertyInfo = "getpropertyinfo";
	public const string ChangeValue = "changevalue";
	public const string StopGame = "stopgame";
	public const string HotUpdateFileInfo = "hotupdatefileinfo";
	public const string AssetBundleDependencies = "assetbundledependencies";
	public const string OptionalFileInfo = "optionalfileinfo";
	public const string LoadedAssetBundles = "loadedassetbundles";
	public const string GetDirectory = "getdirectory";
	public const string GetFileContent = "getfilecontent";
	public const string DeleteFile = "deletefile";
	public const string RenameFile = "renamefile";
	public const string UploadFile = "uploadfile";
	public const string GetUIModelList = "getuimodellist";
	public const string GetUIModelData = "getuimodeldata";
	public const string SendUDPPacket = "sendudppacket";
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class ValueConverter // TypeDefIndex: 256
{

	// Fields
	public readonly UnityMobileInfoViewerValueType.ValueType TypeValue; // 0x10
	public readonly Func<object, byte[]> ToBytes; // 0x18

	// Methods

	// RVA: 0x1FD321C Offset: 0x1FD321C VA: 0x1FD321C
	public void .ctor(UnityMobileInfoViewerValueType.ValueType typeValue, Func<object, byte[]> toBytes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 257
{

	// Fields
	public static readonly UnityMobileInfoViewer.<>c <>9; // 0x0

	// Methods

	// RVA: 0x1FD3260 Offset: 0x1FD3260 VA: 0x1FD3260
	private static void .cctor() { }

	// RVA: 0x1FD32C4 Offset: 0x1FD32C4 VA: 0x1FD32C4
	public void .ctor() { }

	// RVA: 0x1FD32CC Offset: 0x1FD32CC VA: 0x1FD32CC
	internal byte[] <.cctor>b__83_0(object v) { }

	// RVA: 0x1FD33A4 Offset: 0x1FD33A4 VA: 0x1FD33A4
	internal byte[] <.cctor>b__83_1(object v) { }

	// RVA: 0x1FD3460 Offset: 0x1FD3460 VA: 0x1FD3460
	internal byte[] <.cctor>b__83_2(object v) { }

	// RVA: 0x1FD3520 Offset: 0x1FD3520 VA: 0x1FD3520
	internal byte[] <.cctor>b__83_3(object v) { }

	// RVA: 0x1FD35E0 Offset: 0x1FD35E0 VA: 0x1FD35E0
	internal byte[] <.cctor>b__83_4(object v) { }

	// RVA: 0x1FD36A0 Offset: 0x1FD36A0 VA: 0x1FD36A0
	internal byte[] <.cctor>b__83_5(object v) { }

	// RVA: 0x1FD3780 Offset: 0x1FD3780 VA: 0x1FD3780
	internal byte[] <.cctor>b__83_6(object v) { }

	// RVA: 0x1FD3840 Offset: 0x1FD3840 VA: 0x1FD3840
	internal byte[] <.cctor>b__83_7(object v) { }

	// RVA: 0x1FD3918 Offset: 0x1FD3918 VA: 0x1FD3918
	internal byte[] <.cctor>b__83_8(object v) { }

	// RVA: 0x1FD39D8 Offset: 0x1FD39D8 VA: 0x1FD39D8
	internal byte[] <.cctor>b__83_9(object v) { }

	// RVA: 0x1FD3A94 Offset: 0x1FD3A94 VA: 0x1FD3A94
	internal byte[] <.cctor>b__83_10(object v) { }

	// RVA: 0x1FD3B58 Offset: 0x1FD3B58 VA: 0x1FD3B58
	internal byte[] <.cctor>b__83_11(object v) { }

	// RVA: 0x1FD3C18 Offset: 0x1FD3C18 VA: 0x1FD3C18
	internal byte[] <.cctor>b__83_12(object v) { }

	// RVA: 0x1FD3C90 Offset: 0x1FD3C90 VA: 0x1FD3C90
	internal byte[] <.cctor>b__83_13(object v) { }

	// RVA: 0x1FD3D08 Offset: 0x1FD3D08 VA: 0x1FD3D08
	internal byte[] <.cctor>b__83_14(object v) { }

	// RVA: 0x1FD3D80 Offset: 0x1FD3D80 VA: 0x1FD3D80
	internal byte[] <.cctor>b__83_15(object v) { }

	// RVA: 0x1FD3DF8 Offset: 0x1FD3DF8 VA: 0x1FD3DF8
	internal byte[] <.cctor>b__83_16(object v) { }

	// RVA: 0x1FD3E70 Offset: 0x1FD3E70 VA: 0x1FD3E70
	internal byte[] <.cctor>b__83_17(object v) { }

	// RVA: 0x1FD3EE8 Offset: 0x1FD3EE8 VA: 0x1FD3EE8
	internal byte[] <.cctor>b__83_18(object v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 258
{

	// Fields
	public Func<byte[], object> handler; // 0x10

	// Methods

	// RVA: 0x1FD3F60 Offset: 0x1FD3F60 VA: 0x1FD3F60
	public void .ctor() { }

	// RVA: 0x1FD3F68 Offset: 0x1FD3F68 VA: 0x1FD3F68
	internal void <WrapSync>b__0(byte[] request, Action<byte[], Exception> onComplete) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 259
{

	// Fields
	public object object; // 0x10
	public FieldInfo field; // 0x18
	public object fieldTarget; // 0x20
	public PropertyInfo property; // 0x28

	// Methods

	// RVA: 0x1FD40AC Offset: 0x1FD40AC VA: 0x1FD40AC
	public void .ctor() { }

	// RVA: 0x1FD40B4 Offset: 0x1FD40B4 VA: 0x1FD40B4
	internal void <ChangeValue>b__0(object v) { }

	// RVA: 0x1FD40DC Offset: 0x1FD40DC VA: 0x1FD40DC
	internal void <ChangeValue>b__1(object v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CaptureHierarchyScreenCoroutine>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 260
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Hierarchy hierarchy; // 0x20
	public Action<byte[], Exception> onComplete; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1FD4134 Offset: 0x1FD4134 VA: 0x1FD4134
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1FD4160 Offset: 0x1FD4160 VA: 0x1FD4160 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1FD4164 Offset: 0x1FD4164 VA: 0x1FD4164 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1FD4350 Offset: 0x1FD4350 VA: 0x1FD4350 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1FD4358 Offset: 0x1FD4358 VA: 0x1FD4358 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1FD4398 Offset: 0x1FD4398 VA: 0x1FD4398 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
