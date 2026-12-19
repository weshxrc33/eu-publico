// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public static class UGCBytecodeExecutor // TypeDefIndex: 38292
{

	// Fields
	private const int MaxPooledFrameCount = 1024;
	private const int MaxPooledExecutionStateCount = 256;
	private const int MaxPooledFrameStateCount = 1024;
	private const int StringTransformUpper = 0;
	private const int StringTransformLower = 1;
	private const int StringTransformStrip = 2;
	[ThreadStatic]
	private static Stack<UGCFrame> pooledFrames; // 0x0
	[ThreadStatic]
	private static Stack<UGCBytecodeExecutor.ExecutionState> pooledExecutionStates; // 0x8
	[ThreadStatic]
	private static Stack<UGCBytecodeExecutor.FrameState> pooledFrameStates; // 0x10
	private static readonly Random random; // 0x0
	private static readonly object randomLock; // 0x8

	// Methods

	// RVA: 0x6F134BC Offset: 0x6F134BC VA: 0x6F134BC
	public static UGCBytecodeExecutor.ExecutionState CreateState(UGCCompiledFunc compiledFunc, StackContext stackContext) { }

	// RVA: 0x6F13B74 Offset: 0x6F13B74 VA: 0x6F13B74
	public static void DisposeState(UGCBytecodeExecutor.ExecutionState state) { }

	// RVA: 0x6F13FFC Offset: 0x6F13FFC VA: 0x6F13FFC
	private static void ResetLoopCountersInOneFrame(UGCBytecodeExecutor.ExecutionState state) { }

	// RVA: 0x6F1421C Offset: 0x6F1421C VA: 0x6F1421C
	public static bool Resume(UGCBytecodeExecutor.ExecutionState state) { }

	// RVA: 0x6F16874 Offset: 0x6F16874 VA: 0x6F16874
	private static bool ResumeWaitIfNeeded(UGCBytecodeExecutor.ExecutionState state, StackContext stackContext) { }

	// RVA: 0x6F26EA0 Offset: 0x6F26EA0 VA: 0x6F26EA0
	private static void CompletePendingLegacyCall(UGCBytecodeExecutor.ExecutionState state, StackContext stackContext) { }

	// RVA: 0x6F16B58 Offset: 0x6F16B58 VA: 0x6F16B58
	private static void CompleteCurrentFrame(UGCBytecodeExecutor.ExecutionState state, bool hasReturnValue, int returnSlot) { }

	// RVA: 0x6F25848 Offset: 0x6F25848 VA: 0x6F25848
	private static void FailState(UGCBytecodeExecutor.ExecutionState state) { }

	// RVA: 0x6F13710 Offset: 0x6F13710 VA: 0x6F13710
	private static UGCBytecodeExecutor.ExecutionState RentExecutionState(StackContext stackContext) { }

	// RVA: 0x6F13E2C Offset: 0x6F13E2C VA: 0x6F13E2C
	private static void ReturnExecutionState(UGCBytecodeExecutor.ExecutionState state) { }

	// RVA: 0x6F139F4 Offset: 0x6F139F4 VA: 0x6F139F4
	private static UGCBytecodeExecutor.FrameState RentFrameState(UGCFrame frame, int pc, UGCBytecodeCallSite callerCallSite) { }

	// RVA: 0x6F279EC Offset: 0x6F279EC VA: 0x6F279EC
	private static void ReturnFrameState(UGCBytecodeExecutor.FrameState state) { }

	// RVA: 0x6F13C30 Offset: 0x6F13C30 VA: 0x6F13C30
	private static void ReleaseStateFrames(UGCBytecodeExecutor.ExecutionState state) { }

	// RVA: 0x6F13880 Offset: 0x6F13880 VA: 0x6F13880
	private static UGCFrame RentFrame(UGCCompiledFunc compiledFunc, QuickObjectPoolMap objectPool) { }

	// RVA: 0x6F2781C Offset: 0x6F2781C VA: 0x6F2781C
	private static void ReturnFrame(UGCFrame frame) { }

	// RVA: 0x6F26D5C Offset: 0x6F26D5C VA: 0x6F26D5C
	private static bool ExecuteNativeApi(UGCFrame frame, StackContext stackContext, int siteIndex) { }

	// RVA: 0x6F27FD8 Offset: 0x6F27FD8 VA: 0x6F27FD8
	private static bool ExecuteNativeApiCore(UGCFrame frame, StackContext stackContext, int siteIndex) { }

	// RVA: 0x6F2DA7C Offset: 0x6F2DA7C VA: 0x6F2DA7C
	private static void AssignNativeInvokeResult(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site) { }

	// RVA: 0x6F29C00 Offset: 0x6F29C00 VA: 0x6F29C00
	private static void SetNativeObjectResult(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site, object value) { }

	// RVA: 0x6F29F10 Offset: 0x6F29F10 VA: 0x6F29F10
	private static void SetNativeIntResult(UGCFrame frame, UGCBytecodeNativeApiSite site, int value) { }

	// RVA: 0x6F2D78C Offset: 0x6F2D78C VA: 0x6F2D78C
	private static void SetNativeInt64Result(UGCFrame frame, UGCBytecodeNativeApiSite site, long value) { }

	// RVA: 0x6F2C9F0 Offset: 0x6F2C9F0 VA: 0x6F2C9F0
	private static void SetNativeBoolResult(UGCFrame frame, UGCBytecodeNativeApiSite site, bool value) { }

	// RVA: 0x6F2E9D8 Offset: 0x6F2E9D8 VA: 0x6F2E9D8
	private static int NativeArgSlot(UGCBytecodeNativeApiSite site, int argIndex) { }

	// RVA: 0x6F2B0F4 Offset: 0x6F2B0F4 VA: 0x6F2B0F4
	private static object NativeObject(UGCFrame frame, UGCBytecodeNativeApiSite site, int argIndex) { }

	// RVA: 0x6F29E10 Offset: 0x6F29E10 VA: 0x6F29E10
	private static string NativeString(UGCFrame frame, UGCBytecodeNativeApiSite site, int argIndex) { }

	// RVA: 0x6F29FCC Offset: 0x6F29FCC VA: 0x6F29FCC
	private static int NativeInt(UGCFrame frame, UGCBytecodeNativeApiSite site, int argIndex) { }

	// RVA: 0x6F2B498 Offset: 0x6F2B498 VA: 0x6F2B498
	private static long NativeLong(UGCFrame frame, UGCBytecodeNativeApiSite site, int argIndex) { }

	// RVA: 0x6F2DF6C Offset: 0x6F2DF6C VA: 0x6F2DF6C
	private static float NativeFloat(UGCFrame frame, UGCBytecodeNativeApiSite site, int argIndex) { }

	// RVA: 0x6F2DB64 Offset: 0x6F2DB64 VA: 0x6F2DB64
	private static bool NativeBool(UGCFrame frame, UGCBytecodeNativeApiSite site, int argIndex) { }

	// RVA: 0x6F2DDDC Offset: 0x6F2DDDC VA: 0x6F2DDDC
	private static Vector3 NativeVector3(UGCFrame frame, UGCBytecodeNativeApiSite site, int argIndex) { }

	// RVA: 0x6F2A6A0 Offset: 0x6F2A6A0 VA: 0x6F2A6A0
	private static IList NativeList(UGCFrame frame, UGCBytecodeNativeApiSite site, int argIndex) { }

	// RVA: 0x6F2D91C Offset: 0x6F2D91C VA: 0x6F2D91C
	private static UGCLogicEntity NativeEntity(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site, int argIndex) { }

	// RVA: 0x6F2EC94 Offset: 0x6F2EC94 VA: 0x6F2EC94
	private static IBridgingEntity NativeBridgingEntity(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site, int argIndex) { }

	// RVA: 0x6F2ED98 Offset: 0x6F2ED98 VA: 0x6F2ED98
	private static void SetOutObject(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site, int outIndex, object value) { }

	// RVA: 0x6F2EEA8 Offset: 0x6F2EEA8 VA: 0x6F2EEA8
	private static void SetOutUGCValue(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site, int outIndex, IUGCValue value) { }

	// RVA: 0x6F2F060 Offset: 0x6F2F060 VA: 0x6F2F060
	private static void SetOutRawValue(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site, int outIndex, object value) { }

	// RVA: 0x6F2F1F8 Offset: 0x6F2F1F8 VA: 0x6F2F1F8
	private static void SetOutInt(UGCFrame frame, UGCBytecodeNativeApiSite site, int outIndex, int value) { }

	// RVA: 0x6F2F2D8 Offset: 0x6F2F2D8 VA: 0x6F2F2D8
	private static void SetOutFloat(UGCFrame frame, UGCBytecodeNativeApiSite site, int outIndex, float value) { }

	// RVA: 0x6F2F3C8 Offset: 0x6F2F3C8 VA: 0x6F2F3C8
	private static void SetOutBool(UGCFrame frame, UGCBytecodeNativeApiSite site, int outIndex, bool value) { }

	// RVA: 0x6F29964 Offset: 0x6F29964 VA: 0x6F29964
	private static string FormatStringNative(UGCFrame frame, UGCBytecodeNativeApiSite site) { }

	// RVA: 0x6F29CEC Offset: 0x6F29CEC VA: 0x6F29CEC
	private static string FormatGoStringNative(UGCFrame frame, UGCBytecodeNativeApiSite site) { }

	// RVA: 0x6F2F4A8 Offset: 0x6F2F4A8 VA: 0x6F2F4A8
	private static object NormalizeFormatArgument(object value) { }

	// RVA: 0x6F2F86C Offset: 0x6F2F86C VA: 0x6F2F86C
	private static string ConvertGoFormatToCSharp(string goFormat) { }

	// RVA: 0x6F2A120 Offset: 0x6F2A120 VA: 0x6F2A120
	private static int StrFindNative(string srcValue, string findValue, int startIndex) { }

	// RVA: 0x6F2A204 Offset: 0x6F2A204 VA: 0x6F2A204
	private static string StrSubNative(string srcValue, int startIndex, int length) { }

	// RVA: 0x6F2A344 Offset: 0x6F2A344 VA: 0x6F2A344
	private static List<object> SplitStringNative(string srcValue, string sepStr) { }

	// RVA: 0x6F2A800 Offset: 0x6F2A800 VA: 0x6F2A800
	private static string StringFindAtNative(string srcValue, IList indexList) { }

	// RVA: 0x6F2AACC Offset: 0x6F2AACC VA: 0x6F2AACC
	private static string StringJoinNative(IList list, string sep) { }

	// RVA: 0x6F2AE80 Offset: 0x6F2AE80 VA: 0x6F2AE80
	private static void String2IntNative(UGCFrame frame, UGCBytecodeNativeApiSite site) { }

	// RVA: 0x6F2AFB4 Offset: 0x6F2AFB4 VA: 0x6F2AFB4
	private static void String2FloatNative(UGCFrame frame, UGCBytecodeNativeApiSite site) { }

	// RVA: 0x6F2B248 Offset: 0x6F2B248 VA: 0x6F2B248
	private static string NumToStringNative(object value, string format) { }

	// RVA: 0x6F2B63C Offset: 0x6F2B63C VA: 0x6F2B63C
	private static bool ListAppendRangeNative(IList list, IList content) { }

	// RVA: 0x6F2B9B0 Offset: 0x6F2B9B0 VA: 0x6F2B9B0
	private static bool ListClearNative(IList list) { }

	// RVA: 0x6F2BB58 Offset: 0x6F2BB58 VA: 0x6F2BB58
	private static List<object> ListCloneNative(IList list) { }

	// RVA: 0x6F2BE58 Offset: 0x6F2BE58 VA: 0x6F2BE58
	private static void ListFindExtremeNative(UGCFrame frame, UGCBytecodeNativeApiSite site, bool findMax) { }

	// RVA: 0x6F2C2A4 Offset: 0x6F2C2A4 VA: 0x6F2C2A4
	private static int ListIndexOfNative(IList list, object value, bool last) { }

	// RVA: 0x6F2C4E0 Offset: 0x6F2C4E0 VA: 0x6F2C4E0
	private static bool ListInsertNative(IList list, int index, object value) { }

	// RVA: 0x6F2C6AC Offset: 0x6F2C6AC VA: 0x6F2C6AC
	private static bool ListIsEqualNative(IList left, IList right) { }

	// RVA: 0x6F2CAAC Offset: 0x6F2CAAC VA: 0x6F2CAAC
	private static bool ListRemoveNative(IList list, object value) { }

	// RVA: 0x6F2CC58 Offset: 0x6F2CC58 VA: 0x6F2CC58
	private static bool ListReverseNative(IList list) { }

	// RVA: 0x6F2D010 Offset: 0x6F2D010 VA: 0x6F2D010
	private static bool ListShuffleNative(IList list) { }

	// RVA: 0x6F2D40C Offset: 0x6F2D40C VA: 0x6F2D40C
	private static void AddComponentNative(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site) { }

	// RVA: 0x6F2D5E4 Offset: 0x6F2D5E4 VA: 0x6F2D5E4
	private static void RemoveComponentNative(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site) { }

	// RVA: 0x6F2D848 Offset: 0x6F2D848 VA: 0x6F2D848
	private static bool IsNilNative(object value) { }

	// RVA: 0x6F2E0C0 Offset: 0x6F2E0C0 VA: 0x6F2E0C0
	private static void SetBlackBoardNative(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site) { }

	// RVA: 0x6F2E2DC Offset: 0x6F2E2DC VA: 0x6F2E2DC
	private static void GetBlackBoardNative(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site) { }

	// RVA: 0x6F2E574 Offset: 0x6F2E574 VA: 0x6F2E574
	private static void GetBTreeNodeParamNative(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site) { }

	// RVA: 0x6F2DCB8 Offset: 0x6F2DCB8 VA: 0x6F2DCB8
	private static void AssignTempOutNativeResult(UGCFrame frame, StackContext stackContext, UGCBytecodeNativeApiSite site, string tempName) { }

	// RVA: 0x6F2E750 Offset: 0x6F2E750 VA: 0x6F2E750
	private static int ColorGetNative(int r, int g, int b, int a) { }

	// RVA: 0x6F2E824 Offset: 0x6F2E824 VA: 0x6F2E824
	private static void ColorGetChannelNative(UGCFrame frame, UGCBytecodeNativeApiSite site) { }

	// RVA: 0x6F2E924 Offset: 0x6F2E924 VA: 0x6F2E924
	private static int BitwiseCommonNative(int left, int right, int operation) { }

	// RVA: 0x6F25018 Offset: 0x6F25018 VA: 0x6F25018
	private static List<int> BitwiseIntToListNative(int value) { }

	// RVA: 0x6F25418 Offset: 0x6F25418 VA: 0x6F25418
	private static int BitwiseListToIntNative(IList list) { }

	// RVA: 0x6F2F588 Offset: 0x6F2F588 VA: 0x6F2F588
	private static object[] ListToObjectArray(IList list) { }

	// RVA: 0x6F26C90 Offset: 0x6F26C90 VA: 0x6F26C90
	private static bool ExecuteCallForStateProfiled(UGCBytecodeExecutor.ExecutionState state, UGCBytecodeExecutor.FrameState callerState, int callSiteIndex, bool isSyncCall) { }

	// RVA: 0x6F2F9C4 Offset: 0x6F2F9C4 VA: 0x6F2F9C4
	private static bool ExecuteCallForState(UGCBytecodeExecutor.ExecutionState state, UGCBytecodeExecutor.FrameState callerState, int callSiteIndex, bool isSyncCall) { }

	// RVA: 0x6F2FF9C Offset: 0x6F2FF9C VA: 0x6F2FF9C
	private static bool StartAsyncCall(UGCFrame callerFrame, StackContext stackContext, UGCBytecodeCallSite callSite, HJOMBGEIKCP target, ScriptScope targetScope) { }

	// RVA: 0x6F30118 Offset: 0x6F30118 VA: 0x6F30118
	private static bool StartLegacyCall(UGCFrame callerFrame, StackContext stackContext, UGCBytecodeCallSite callSite, HJOMBGEIKCP target, ScriptScope targetScope, out IIterator iter, bool ownedByBytecode = false) { }

	// RVA: 0x6F30C48 Offset: 0x6F30C48 VA: 0x6F30C48
	private static bool PrepareLegacyOutArgStackVar(UGCFrame callerFrame, StackContext stackContext, int sourceSlot, string outArgName) { }

	// RVA: 0x6F26FF0 Offset: 0x6F26FF0 VA: 0x6F26FF0
	private static void StoreLegacyOutArgsToCaller(UGCFrame callerFrame, StackContext stackContext, UGCBytecodeCallSite callSite) { }

	// RVA: 0x6F309B0 Offset: 0x6F309B0 VA: 0x6F309B0
	private static bool IsCallSiteOutArg(UGCBytecodeCallSite callSite, int argIndex) { }

	// RVA: 0x6F30A4C Offset: 0x6F30A4C VA: 0x6F30A4C
	private static string GetCallSiteOutArgName(UGCFrame frame, UGCBytecodeCallSite callSite, int argIndex) { }

	// RVA: 0x6F2FD4C Offset: 0x6F2FD4C VA: 0x6F2FD4C
	private static bool ResolveCallTarget(UGCBytecodeCallSite callSite, UGCFrame callerFrame, StackContext stackContext, out HJOMBGEIKCP target, out ScriptScope targetScope) { }

	// RVA: 0x6F256BC Offset: 0x6F256BC VA: 0x6F256BC
	private static bool GetProperty(UGCFrame frame, StackContext stackContext, int propertySiteIndex) { }

	// RVA: 0x6F25924 Offset: 0x6F25924 VA: 0x6F25924
	private static bool SetProperty(UGCFrame frame, StackContext stackContext, int propertySiteIndex) { }

	// RVA: 0x6F31750 Offset: 0x6F31750 VA: 0x6F31750
	private static ScriptScope ResolvePropertyScope(UGCFrame frame, StackContext stackContext, UGCBytecodePropertySite site) { }

	// RVA: 0x6F2EB08 Offset: 0x6F2EB08 VA: 0x6F2EB08
	private static UGCLogicEntity GetEntityFromSlot(UGCFrame frame, int slot, StackContext stackContext) { }

	// RVA: 0x6F18ED8 Offset: 0x6F18ED8 VA: 0x6F18ED8
	private static bool JumpForNext(UGCFrame frame, StackContext stackContext, UGCBytecodeInstruction instruction) { }

	// RVA: 0x6F19138 Offset: 0x6F19138 VA: 0x6F19138
	private static bool InitForEach(UGCFrame frame, UGCBytecodeInstruction instruction) { }

	// RVA: 0x6F1949C Offset: 0x6F1949C VA: 0x6F1949C
	private static bool JumpForEachNext(UGCFrame frame, StackContext stackContext, UGCBytecodeInstruction instruction) { }

	// RVA: 0x6F31894 Offset: 0x6F31894 VA: 0x6F31894
	private static bool IsInLoop(int start, int end, int step) { }

	// RVA: 0x6F175C8 Offset: 0x6F175C8 VA: 0x6F175C8
	private static void LoadConst(UGCFrame frame, int slot, int constIndex) { }

	// RVA: 0x6F179B4 Offset: 0x6F179B4 VA: 0x6F179B4
	private static void LoadThisEntity(UGCFrame frame, StackContext stackContext, int slot) { }

	// RVA: 0x6F17A9C Offset: 0x6F17A9C VA: 0x6F17A9C
	private static void LoadGlobalEntity(UGCFrame frame, StackContext stackContext, int slot) { }

	// RVA: 0x6F17B8C Offset: 0x6F17B8C VA: 0x6F17B8C
	private static void LoadLocalPlayer(UGCFrame frame, StackContext stackContext, int slot) { }

	// RVA: 0x6F17D40 Offset: 0x6F17D40 VA: 0x6F17D40
	private static void LoadAllPlayers(UGCFrame frame, StackContext stackContext, int slot) { }

	// RVA: 0x6F17724 Offset: 0x6F17724 VA: 0x6F17724
	private static void LoadArg(UGCFrame frame, StackContext stackContext, int slot, int argIndex) { }

	// RVA: 0x6F32250 Offset: 0x6F32250 VA: 0x6F32250
	private static void LoadOutArg(UGCFrame frame, StackContext stackContext, int slot, int argIndex) { }

	// RVA: 0x6F27574 Offset: 0x6F27574 VA: 0x6F27574
	private static void StoreOutArgs(UGCFrame frame, StackContext stackContext) { }

	// RVA: 0x6F27BC0 Offset: 0x6F27BC0 VA: 0x6F27BC0
	private static void StoreOutArgsToCaller(UGCFrame calleeFrame, UGCFrame callerFrame, StackContext stackContext) { }

	// RVA: 0x6F321B4 Offset: 0x6F321B4 VA: 0x6F321B4
	private static bool IsOutArg(UGCCompiledFunc compiledFunc, int argIndex) { }

	// RVA: 0x6F323F4 Offset: 0x6F323F4 VA: 0x6F323F4
	private static string GetOutArgName(StackContext stackContext, int argIndex) { }

	// RVA: 0x6F308C4 Offset: 0x6F308C4 VA: 0x6F308C4
	private static int GetCodeBlockArgCount(HJOMBGEIKCP target) { }

	// RVA: 0x6F32530 Offset: 0x6F32530 VA: 0x6F32530
	private static bool TryGetConstString(UGCVarValueDataV2 data, out string value) { }

	// RVA: 0x6F30EF0 Offset: 0x6F30EF0 VA: 0x6F30EF0
	private static long GetSlotType(UGCFrame frame, int slot) { }

	// RVA: 0x6F32620 Offset: 0x6F32620 VA: 0x6F32620
	private static bool IsEntitySlotType(StackContext stackContext, long typeID) { }

	// RVA: 0x6F32770 Offset: 0x6F32770 VA: 0x6F32770
	private static bool IsListSlotType(StackContext stackContext, long typeID) { }

	// RVA: 0x6F32A64 Offset: 0x6F32A64 VA: 0x6F32A64
	private static bool IsMapSlotType(StackContext stackContext, long typeID) { }

	// RVA: 0x6F32944 Offset: 0x6F32944 VA: 0x6F32944
	private static bool IsListTypeName(string typeName) { }

	// RVA: 0x6F32C18 Offset: 0x6F32C18 VA: 0x6F32C18
	private static bool IsMapTypeName(string typeName) { }

	// RVA: 0x6F1790C Offset: 0x6F1790C VA: 0x6F1790C
	private static void CopySlot(UGCFrame frame, int sourceSlot, int targetSlot) { }

	// RVA: 0x6F1804C Offset: 0x6F1804C VA: 0x6F1804C
	private static void AssignSlot(UGCFrame frame, StackContext stackContext, int targetSlot, int sourceSlot) { }

	// RVA: 0x6F27214 Offset: 0x6F27214 VA: 0x6F27214
	private static void AssignValueToSlot(UGCFrame frame, StackContext stackContext, int targetSlot, UGCSimpleValue sourceValue) { }

	// RVA: 0x6F30F8C Offset: 0x6F30F8C VA: 0x6F30F8C
	private static void AssignValueToCoreValue(UGCSimpleValue targetValue, UGCSimpleValue sourceValue, StackContext stackContext, string slotName) { }

	// RVA: 0x6F18140 Offset: 0x6F18140 VA: 0x6F18140
	private static void Arithmetic(UGCFrame frame, StackContext stackContext, int targetSlot, int leftSlot, int rightSlot, EDIHCMLODEI arithmeticType) { }

	// RVA: 0x6F18470 Offset: 0x6F18470 VA: 0x6F18470
	private static void StringConcat(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F18598 Offset: 0x6F18598 VA: 0x6F18598
	private static void StringConcatMany(UGCFrame frame, int targetSlot, int siteIndex) { }

	// RVA: 0x6F24118 Offset: 0x6F24118 VA: 0x6F24118
	private static void StringLength(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F24204 Offset: 0x6F24204 VA: 0x6F24204
	private static void StringFind(UGCFrame frame, int targetSlot, int srcSlot, int findSlot, int startSlot) { }

	// RVA: 0x6F24354 Offset: 0x6F24354 VA: 0x6F24354
	private static void StringSub(UGCFrame frame, StackContext stackContext, int targetSlot, int srcSlot, int startSlot, int lengthSlot) { }

	// RVA: 0x6F244B8 Offset: 0x6F244B8 VA: 0x6F244B8
	private static void StringTransform(UGCFrame frame, StackContext stackContext, int targetSlot, int valueSlot, int transformMode) { }

	// RVA: 0x6F19CC4 Offset: 0x6F19CC4 VA: 0x6F19CC4
	private static void NewList(UGCFrame frame, StackContext stackContext, int targetSlot, DCJIINBALOC elementType, int capacity) { }

	// RVA: 0x6F19DD4 Offset: 0x6F19DD4 VA: 0x6F19DD4
	private static void NewMap(UGCFrame frame, int targetSlot) { }

	// RVA: 0x6F19EBC Offset: 0x6F19EBC VA: 0x6F19EBC
	private static void ListLength(UGCFrame frame, int targetSlot, int listSlot, DCJIINBALOC elementType) { }

	// RVA: 0x6F2B90C Offset: 0x6F2B90C VA: 0x6F2B90C
	private static void NotifyListChanged(IList listValue, StackContext stackContext) { }

	// RVA: 0x6F2463C Offset: 0x6F2463C VA: 0x6F2463C
	private static void ListClear(UGCFrame frame, StackContext stackContext, int listSlot) { }

	// RVA: 0x6F24864 Offset: 0x6F24864 VA: 0x6F24864
	private static void ListIndexOf(UGCFrame frame, int targetSlot, int listSlot, int valueSlot, bool last) { }

	// RVA: 0x6F19FC0 Offset: 0x6F19FC0 VA: 0x6F19FC0
	private static void ListGet(UGCFrame frame, int targetSlot, int listSlot, int indexSlot, DCJIINBALOC elementType) { }

	// RVA: 0x6F1A54C Offset: 0x6F1A54C VA: 0x6F1A54C
	private static void ListSet(UGCFrame frame, StackContext stackContext, int listSlot, int indexSlot, int valueSlot, DCJIINBALOC elementType) { }

	// RVA: 0x6F1AE08 Offset: 0x6F1AE08 VA: 0x6F1AE08
	private static void ListAppend(UGCFrame frame, StackContext stackContext, int listSlot, int valueSlot, DCJIINBALOC elementType) { }

	// RVA: 0x6F1B3E4 Offset: 0x6F1B3E4 VA: 0x6F1B3E4
	private static void ListContains(UGCFrame frame, int targetSlot, int listSlot, int valueSlot, DCJIINBALOC elementType) { }

	// RVA: 0x6F1B918 Offset: 0x6F1B918 VA: 0x6F1B918
	private static void ListRemoveAt(UGCFrame frame, StackContext stackContext, int listSlot, int indexSlot, DCJIINBALOC elementType) { }

	// RVA: 0x6F24988 Offset: 0x6F24988 VA: 0x6F24988
	private static void ColorGet(UGCFrame frame, int targetSlot, int rSlot, int gSlot, int bSlot, int aSlot) { }

	// RVA: 0x6F24BDC Offset: 0x6F24BDC VA: 0x6F24BDC
	private static void ColorGetChannel(UGCFrame frame, int colorSlot, int rSlot, int gSlot, int bSlot, int aSlot) { }

	// RVA: 0x6F24D50 Offset: 0x6F24D50 VA: 0x6F24D50
	private static void BitwiseCommon(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot, int operationSlot) { }

	// RVA: 0x6F24F5C Offset: 0x6F24F5C VA: 0x6F24F5C
	private static void BitwiseNot(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1BB84 Offset: 0x6F1BB84 VA: 0x6F1BB84
	private static void MapGet(UGCFrame frame, StackContext stackContext, int targetSlot, int mapSlot, int keySlot) { }

	// RVA: 0x6F1BDC8 Offset: 0x6F1BDC8 VA: 0x6F1BDC8
	private static void MapSet(UGCFrame frame, StackContext stackContext, int mapSlot, int keySlot, int valueSlot) { }

	// RVA: 0x6F1BFC4 Offset: 0x6F1BFC4 VA: 0x6F1BFC4
	private static void MapContains(UGCFrame frame, int targetSlot, int mapSlot, int keySlot) { }

	// RVA: 0x6F1C114 Offset: 0x6F1C114 VA: 0x6F1C114
	private static void MapRemove(UGCFrame frame, int mapSlot, int keySlot) { }

	// RVA: 0x6F1C218 Offset: 0x6F1C218 VA: 0x6F1C218
	private static void MapClear(UGCFrame frame, int mapSlot) { }

	// RVA: 0x6F1C2EC Offset: 0x6F1C2EC VA: 0x6F1C2EC
	private static void MapLength(UGCFrame frame, int targetSlot, int mapSlot) { }

	// RVA: 0x6F1C3E8 Offset: 0x6F1C3E8 VA: 0x6F1C3E8
	private static void MapResetDirty(UGCFrame frame, int mapSlot) { }

	// RVA: 0x6F2EA5C Offset: 0x6F2EA5C VA: 0x6F2EA5C
	private static object GetListObject(UGCFrame frame, int listSlot) { }

	// RVA: 0x6F32040 Offset: 0x6F32040 VA: 0x6F32040
	private static SimpleMap GetMapObject(UGCFrame frame, int mapSlot) { }

	// RVA: 0x6F33468 Offset: 0x6F33468 VA: 0x6F33468
	private static object GetSlotObjectValue(UGCFrame frame, int slot) { }

	// RVA: 0x6F32E10 Offset: 0x6F32E10 VA: 0x6F32E10
	private static string GetSlotStringValue(UGCFrame frame, int slot) { }

	// RVA: 0x6F25354 Offset: 0x6F25354 VA: 0x6F25354
	private static IList GetSlotListValue(UGCFrame frame, int slot) { }

	// RVA: 0x6F33158 Offset: 0x6F33158 VA: 0x6F33158
	private static object CreateList(DCJIINBALOC elementType, int capacity) { }

	// RVA: 0x6F32EC4 Offset: 0x6F32EC4 VA: 0x6F32EC4
	private static int NormalizeListCapacity(StackContext stackContext, int capacity) { }

	[IDTag(0)]
	// RVA: 0x6F31924 Offset: 0x6F31924 VA: 0x6F31924
	private static int GetListCount(object list) { }

	[IDTag(1)]
	// RVA: 0x6F33218 Offset: 0x6F33218 VA: 0x6F33218
	private static int GetListCount(object list, DCJIINBALOC elementType) { }

	// RVA: 0x6F344F0 Offset: 0x6F344F0 VA: 0x6F344F0
	private static bool ListContainsObject(object list, object value) { }

	[IDTag(0)]
	// RVA: 0x6F31BDC Offset: 0x6F31BDC VA: 0x6F31BDC
	private static void LoadListElementToSlot(UGCSimpleValue target, object list, int index) { }

	[IDTag(1)]
	// RVA: 0x6F33500 Offset: 0x6F33500 VA: 0x6F33500
	private static void LoadListElementToSlot(UGCSimpleValue target, object list, int index, DCJIINBALOC elementType) { }

	[IDTag(0)]
	// RVA: 0x6F34A88 Offset: 0x6F34A88 VA: 0x6F34A88
	private static void StoreSlotToList(object list, int index, UGCSimpleValue value) { }

	[IDTag(1)]
	// RVA: 0x6F339A4 Offset: 0x6F339A4 VA: 0x6F339A4
	private static void StoreSlotToList(object list, int index, UGCSimpleValue value, DCJIINBALOC elementType) { }

	[IDTag(0)]
	// RVA: 0x6F3505C Offset: 0x6F3505C VA: 0x6F3505C
	private static void AppendSlotToList(object list, UGCSimpleValue value) { }

	[IDTag(1)]
	// RVA: 0x6F33F5C Offset: 0x6F33F5C VA: 0x6F33F5C
	private static void AppendSlotToList(object list, UGCSimpleValue value, DCJIINBALOC elementType) { }

	// RVA: 0x6F3460C Offset: 0x6F3460C VA: 0x6F3460C
	private static void RemoveListElementAt(object list, int index, DCJIINBALOC elementType) { }

	// RVA: 0x6F1C4BC Offset: 0x6F1C4BC VA: 0x6F1C4BC
	private static void RandomInt(UGCFrame frame, int targetSlot, int minSlot, int maxSlot) { }

	// RVA: 0x6F1C780 Offset: 0x6F1C780 VA: 0x6F1C780
	private static void RandomFloat(UGCFrame frame, int targetSlot, int minSlot, int maxSlot) { }

	// RVA: 0x6F18E1C Offset: 0x6F18E1C VA: 0x6F18E1C
	private static void Not(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1CA10 Offset: 0x6F1CA10 VA: 0x6F1CA10
	private static void MathAbs(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1CD74 Offset: 0x6F1CD74 VA: 0x6F1CD74
	private static void MathNegate(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1D01C Offset: 0x6F1D01C VA: 0x6F1D01C
	private static void MathCeil(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1D228 Offset: 0x6F1D228 VA: 0x6F1D228
	private static void MathRound(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1D488 Offset: 0x6F1D488 VA: 0x6F1D488
	private static void MathSin(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1D624 Offset: 0x6F1D624 VA: 0x6F1D624
	private static void MathCos(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1D7C0 Offset: 0x6F1D7C0 VA: 0x6F1D7C0
	private static void MathTan(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1D95C Offset: 0x6F1D95C VA: 0x6F1D95C
	private static void MathAsin(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1DAB0 Offset: 0x6F1DAB0 VA: 0x6F1DAB0
	private static void MathAcos(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1DC04 Offset: 0x6F1DC04 VA: 0x6F1DC04
	private static void MathAtan(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F1DD30 Offset: 0x6F1DD30 VA: 0x6F1DD30
	private static void MathAtan2(UGCFrame frame, int targetSlot, int ySlot, int xSlot) { }

	// RVA: 0x6F1DEA4 Offset: 0x6F1DEA4 VA: 0x6F1DEA4
	private static void MathMax(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F1E500 Offset: 0x6F1E500 VA: 0x6F1E500
	private static void MathMin(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F1EB5C Offset: 0x6F1EB5C VA: 0x6F1EB5C
	private static void MathLerp(UGCFrame frame, int targetSlot, int valueASlot, int valueBSlot, int valueTSlot) { }

	// RVA: 0x6F1ED08 Offset: 0x6F1ED08 VA: 0x6F1ED08
	private static void MathClamp(UGCFrame frame, int targetSlot, int valueSlot, int minSlot, int maxSlot) { }

	// RVA: 0x6F1F3C4 Offset: 0x6F1F3C4 VA: 0x6F1F3C4
	private static void MathPow(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F1F894 Offset: 0x6F1F894 VA: 0x6F1F894
	private static void MathLog(UGCFrame frame, int targetSlot, int baseSlot, int realNumberSlot) { }

	// RVA: 0x6F35A5C Offset: 0x6F35A5C VA: 0x6F35A5C
	private static float DegreesToRadians(float degree) { }

	// RVA: 0x6F35984 Offset: 0x6F35984 VA: 0x6F35984
	private static bool IsRuntimeIntValue(UGCSimpleValue value) { }

	// RVA: 0x6F358AC Offset: 0x6F358AC VA: 0x6F358AC
	private static bool IsRuntimeInt64Value(UGCSimpleValue value) { }

	// RVA: 0x6F32D38 Offset: 0x6F32D38 VA: 0x6F32D38
	private static bool IsRuntimeBigFloatValue(UGCSimpleValue value) { }

	// RVA: 0x6F35798 Offset: 0x6F35798 VA: 0x6F35798
	private static bool TryGetRuntimeExactNumber(UGCSimpleValue value, out ExactNumber exactValue) { }

	// RVA: 0x6F35AC4 Offset: 0x6F35AC4 VA: 0x6F35AC4
	private static bool TryCreateRuntimeExactNumber(UGCSimpleValue value, out ExactNumber exactValue) { }

	// RVA: 0x6F1FDA8 Offset: 0x6F1FDA8 VA: 0x6F1FDA8
	private static void NewVector2(UGCFrame frame, int targetSlot, int xSlot, int ySlot) { }

	// RVA: 0x6F20CB0 Offset: 0x6F20CB0 VA: 0x6F20CB0
	private static void NewVector3(UGCFrame frame, int targetSlot, int xSlot, int ySlot, int zSlot) { }

	// RVA: 0x6F20DF4 Offset: 0x6F20DF4 VA: 0x6F20DF4
	private static void Vector3Add(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F20F0C Offset: 0x6F20F0C VA: 0x6F20F0C
	private static void Vector3Sub(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F21024 Offset: 0x6F21024 VA: 0x6F21024
	private static void Vector3Mul(UGCFrame frame, int targetSlot, int vectorSlot, int scaleSlot) { }

	// RVA: 0x6F2113C Offset: 0x6F2113C VA: 0x6F2113C
	private static void Vector3Normalize(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F212C4 Offset: 0x6F212C4 VA: 0x6F212C4
	private static void Vector3Magnitude(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F21400 Offset: 0x6F21400 VA: 0x6F21400
	private static void Vector3GetField(UGCFrame frame, int targetSlot, int valueSlot, int fieldIndex) { }

	// RVA: 0x6F1FEA8 Offset: 0x6F1FEA8 VA: 0x6F1FEA8
	private static void Vector2Add(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F1FFAC Offset: 0x6F1FFAC VA: 0x6F1FFAC
	private static void Vector2Sub(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F200B0 Offset: 0x6F200B0 VA: 0x6F200B0
	private static void Vector2Scale(UGCFrame frame, int targetSlot, int vectorSlot, int scaleSlot) { }

	// RVA: 0x6F201B4 Offset: 0x6F201B4 VA: 0x6F201B4
	private static void Vector2Normalize(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F2031C Offset: 0x6F2031C VA: 0x6F2031C
	private static void Vector2Magnitude(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F20440 Offset: 0x6F20440 VA: 0x6F20440
	private static void Vector2GetField(UGCFrame frame, int targetSlot, int valueSlot, int fieldIndex) { }

	// RVA: 0x6F20514 Offset: 0x6F20514 VA: 0x6F20514
	private static void Vector2SetField(UGCFrame frame, int targetSlot, int vectorSlot, int valueSlot, int fieldIndex) { }

	// RVA: 0x6F20670 Offset: 0x6F20670 VA: 0x6F20670
	private static void Vector2Dot(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F20778 Offset: 0x6F20778 VA: 0x6F20778
	private static void Vector2Distance(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F208E8 Offset: 0x6F208E8 VA: 0x6F208E8
	private static void Vector2Angle(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F20AC8 Offset: 0x6F20AC8 VA: 0x6F20AC8
	private static void Vector2Reflect(UGCFrame frame, int targetSlot, int directionSlot, int normalSlot) { }

	// RVA: 0x6F20BE8 Offset: 0x6F20BE8 VA: 0x6F20BE8
	private static void Vector2ToVector3(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F21540 Offset: 0x6F21540 VA: 0x6F21540
	private static void Vector3SetField(UGCFrame frame, int targetSlot, int vectorSlot, int valueSlot, int fieldIndex) { }

	// RVA: 0x6F216E8 Offset: 0x6F216E8 VA: 0x6F216E8
	private static void Vector3Dot(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F21808 Offset: 0x6F21808 VA: 0x6F21808
	private static void Vector3Cross(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F21940 Offset: 0x6F21940 VA: 0x6F21940
	private static void Vector3Distance(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F21AD0 Offset: 0x6F21AD0 VA: 0x6F21AD0
	private static void Vector3Angle(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F21CDC Offset: 0x6F21CDC VA: 0x6F21CDC
	private static void Vector3Reflect(UGCFrame frame, int targetSlot, int directionSlot, int normalSlot) { }

	// RVA: 0x6F21E1C Offset: 0x6F21E1C VA: 0x6F21E1C
	private static void Vector3Project(UGCFrame frame, int targetSlot, int valueSlot, int onNormalSlot) { }

	// RVA: 0x6F21FF8 Offset: 0x6F21FF8 VA: 0x6F21FF8
	private static void Vector3Lerp(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot, int ratioSlot) { }

	// RVA: 0x6F22194 Offset: 0x6F22194 VA: 0x6F22194
	private static void Vector3Slerp(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot, int ratioSlot) { }

	// RVA: 0x6F22318 Offset: 0x6F22318 VA: 0x6F22318
	private static void Vector3ToVector2(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F223DC Offset: 0x6F223DC VA: 0x6F223DC
	private static void Vector3ToEuler(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F224C4 Offset: 0x6F224C4 VA: 0x6F224C4
	private static void EulerToVector3(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F22614 Offset: 0x6F22614 VA: 0x6F22614
	private static void MathSqrt(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F2271C Offset: 0x6F2271C VA: 0x6F2271C
	private static void MathFloor(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F22928 Offset: 0x6F22928 VA: 0x6F22928
	private static void IntToFloat(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F229E4 Offset: 0x6F229E4 VA: 0x6F229E4
	private static void LookRotation(UGCFrame frame, int targetSlot, int forwardSlot, int upwardSlot) { }

	// RVA: 0x6F22B10 Offset: 0x6F22B10 VA: 0x6F22B10
	private static void QuaternionToEulerAngle(UGCFrame frame, int targetSlot, int quaternionSlot) { }

	// RVA: 0x6F22BF0 Offset: 0x6F22BF0 VA: 0x6F22BF0
	private static void QuaternionToAxisAngle(UGCFrame frame, int quaternionSlot, int axisSlot, int angleSlot) { }

	// RVA: 0x6F22D34 Offset: 0x6F22D34 VA: 0x6F22D34
	private static void EulerToQuaternion(UGCFrame frame, int targetSlot, int vectorSlot) { }

	// RVA: 0x6F22E0C Offset: 0x6F22E0C VA: 0x6F22E0C
	private static void AxisAngleToQuaternion(UGCFrame frame, int targetSlot, int axisSlot, int angleSlot) { }

	// RVA: 0x6F22F28 Offset: 0x6F22F28 VA: 0x6F22F28
	private static void QuaternionMul(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F230B4 Offset: 0x6F230B4 VA: 0x6F230B4
	private static void QuaternionSlerp(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot, int ratioSlot) { }

	// RVA: 0x6F23260 Offset: 0x6F23260 VA: 0x6F23260
	private static void QuaternionAngle(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F233CC Offset: 0x6F233CC VA: 0x6F233CC
	private static void QuaternionDot(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot) { }

	// RVA: 0x6F234F8 Offset: 0x6F234F8 VA: 0x6F234F8
	private static void QuaternionInverse(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F235B8 Offset: 0x6F235B8 VA: 0x6F235B8
	private static void QuaternionFromTo(UGCFrame frame, int targetSlot, int fromSlot, int toSlot) { }

	// RVA: 0x6F236E4 Offset: 0x6F236E4 VA: 0x6F236E4
	private static void QuaternionRotateTowards(UGCFrame frame, int targetSlot, int fromSlot, int toSlot, int maxDegreesDeltaSlot) { }

	// RVA: 0x6F23924 Offset: 0x6F23924 VA: 0x6F23924
	private static void RotateVector(UGCFrame frame, int targetSlot, int vectorSlot, int quaternionSlot) { }

	// RVA: 0x6F23A58 Offset: 0x6F23A58 VA: 0x6F23A58
	private static void MovePosition(UGCFrame frame, StackContext stackContext, int entitySlot, int positionSlot) { }

	// RVA: 0x6F23B94 Offset: 0x6F23B94 VA: 0x6F23B94
	private static void CreateEntityFromPrefab(UGCFrame frame, StackContext stackContext, int targetSlot, int prefabSlot) { }

	// RVA: 0x6F23DD0 Offset: 0x6F23DD0 VA: 0x6F23DD0
	private static void RemoveEntity(UGCFrame frame, StackContext stackContext, int entitySlot) { }

	// RVA: 0x6F23F08 Offset: 0x6F23F08 VA: 0x6F23F08
	private static void ConvertToString(UGCFrame frame, int targetSlot, int valueSlot) { }

	// RVA: 0x6F26A58 Offset: 0x6F26A58 VA: 0x6F26A58
	private static void HasComponent(UGCFrame frame, StackContext stackContext, int targetSlot, int entitySlot, int typeSlot) { }

	// RVA: 0x6F25BA8 Offset: 0x6F25BA8 VA: 0x6F25BA8
	private static void GetReplicationData(UGCFrame frame, StackContext stackContext, int targetSlot, int entitySlot, int propertySlot) { }

	// RVA: 0x6F26258 Offset: 0x6F26258 VA: 0x6F26258
	private static void SetReplicationData(UGCFrame frame, StackContext stackContext, int entitySlot, int propertySlot, int valueSlot, int arithmeticType) { }

	// RVA: 0x6F25180 Offset: 0x6F25180 VA: 0x6F25180
	private static void SetSlotObjectValue(UGCFrame frame, StackContext stackContext, int targetSlot, object value) { }

	// RVA: 0x6F23FD0 Offset: 0x6F23FD0 VA: 0x6F23FD0
	private static void PrintString(UGCFrame frame, StackContext stackContext, int valueSlot) { }

	// RVA: 0x6F18D10 Offset: 0x6F18D10 VA: 0x6F18D10
	private static void Compare(UGCFrame frame, int targetSlot, int leftSlot, int rightSlot, KEJNANKADJG compareType) { }

	// RVA: 0x6F19864 Offset: 0x6F19864 VA: 0x6F19864
	private static bool CompareValues(UGCFrame frame, int leftSlot, int rightSlot, KEJNANKADJG compareType) { }

	// RVA: 0x6F35B80 Offset: 0x6F35B80 VA: 0x6F35B80
	private static bool Equal(UGCSimpleValue left, UGCSimpleValue right) { }

	// RVA: 0x6F16778 Offset: 0x6F16778 VA: 0x6F16778
	private static bool ResumeDebugWait(UGCBytecodeExecutor.ExecutionState state) { }

	// RVA: 0x6F16E8C Offset: 0x6F16E8C VA: 0x6F16E8C
	private static bool BeforeDebugInstruction(UGCBytecodeExecutor.ExecutionState state, UGCBytecodeExecutor.FrameState current) { }

	// RVA: 0x6F36138 Offset: 0x6F36138 VA: 0x6F36138
	private static void RefreshDebugVariables(UGCBytecodeExecutor.FrameState frame) { }

	// RVA: 0x6F16AC4 Offset: 0x6F16AC4 VA: 0x6F16AC4
	private static void EndDebugInstruction(UGCBytecodeExecutor.ExecutionState state) { }

	// RVA: 0x6F27E70 Offset: 0x6F27E70 VA: 0x6F27E70
	private static void ReleaseDebugState(UGCBytecodeExecutor.ExecutionState state) { }

	// RVA: 0x6F2736C Offset: 0x6F2736C VA: 0x6F2736C
	private static void ReleaseCurrentDebugFrame(UGCBytecodeExecutor.ExecutionState state) { }

	// RVA: 0x6F36294 Offset: 0x6F36294 VA: 0x6F36294
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ExecutionState // TypeDefIndex: 38286
{

	// Fields
	internal UGCBytecodeExecutor.BytecodeDebugState Debug; // 0x10
	internal readonly List<UGCBytecodeExecutor.FrameState> Frames; // 0x18
	internal StackContext StackContext; // 0x20
	internal UGCFrame PendingLegacyCallerFrame; // 0x28
	internal UGCBytecodeCallSite PendingLegacyCallSite; // 0x30
	public bool IsDone; // 0x38
	public bool Failed; // 0x39

	// Methods

	// RVA: 0x6F3EFA8 Offset: 0x6F3EFA8 VA: 0x6F3EFA8
	internal UGCBytecodeExecutor.ExecutionState Create(StackContext stackContext) { }

	// RVA: 0x6F3F03C Offset: 0x6F3F03C VA: 0x6F3F03C
	internal void Reset() { }

	// RVA: 0x6F3F118 Offset: 0x6F3F118 VA: 0x6F3F118
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class FrameState // TypeDefIndex: 38287
{

	// Fields
	public UGCFrame Frame; // 0x10
	internal UGCBytecodeExecutor.BytecodeDebugFrame Debug; // 0x18
	public int PC; // 0x20
	public UGCBytecodeCallSite CallerCallSite; // 0x28

	// Methods

	// RVA: 0x6F3F1A8 Offset: 0x6F3F1A8 VA: 0x6F3F1A8
	public UGCBytecodeExecutor.FrameState Create(UGCFrame frame, int pc, UGCBytecodeCallSite callerCallSite) { }

	// RVA: 0x6F3F248 Offset: 0x6F3F248 VA: 0x6F3F248
	public void Reset() { }

	// RVA: 0x6F3F2CC Offset: 0x6F3F2CC VA: 0x6F3F2CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class BytecodeDebugFrame // TypeDefIndex: 38288
{

	// Fields
	internal StackContext Stack; // 0x10
	internal UGCBytecodeDebugSite Site; // 0x18
	internal int LastPC; // 0x20

	// Methods

	// RVA: 0x6F3F2D4 Offset: 0x6F3F2D4 VA: 0x6F3F2D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class BytecodeDebugState // TypeDefIndex: 38289
{

	// Fields
	internal UGCVMDebugger Debugger; // 0x10
	internal readonly List<StackContext> Stacks; // 0x18
	internal UGCBreakPointWait Wait; // 0x20
	internal bool SkipBreakpoint; // 0x28
	internal StackContext ExecutingStack; // 0x30
	internal object Execution; // 0x38
	internal int BaseDepth; // 0x40

	// Methods

	// RVA: 0x6F3F2E4 Offset: 0x6F3F2E4 VA: 0x6F3F2E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class BytecodeLegacyWait : IIterator, IUGCObjectPoolItem // TypeDefIndex: 38290
{

	// Fields
	private UGCCoroutine coroutine; // 0x10
	private StackContext caller; // 0x18
	private readonly bool hasResult; // 0x20

	// Methods

	// RVA: 0x6F3F370 Offset: 0x6F3F370 VA: 0x6F3F370
	internal void .ctor(UGCCoroutine coroutine, StackContext caller, bool hasResult) { }

	// RVA: 0x6F3F3CC Offset: 0x6F3F3CC VA: 0x6F3F3CC Slot: 5
	public bool IsDone() { }

	// RVA: 0x6F3F434 Offset: 0x6F3F434 VA: 0x6F3F434 Slot: 4
	public bool Next() { }

	// RVA: 0x6F3F548 Offset: 0x6F3F548 VA: 0x6F3F548 Slot: 6
	public void Reset() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class AEMAJILHNNN // TypeDefIndex: 38291
{

	// Fields
	public int AKGFOALBHAJ; // 0x10

	// Methods

	// RVA: 0x6F3F670 Offset: 0x6F3F670 VA: 0x6F3F670
	public void .ctor() { }

	// RVA: 0x6F3F678 Offset: 0x6F3F678 VA: 0x6F3F678
	internal string NCPAPMJNHCH(Match LBIACHBMLAA) { }
}
