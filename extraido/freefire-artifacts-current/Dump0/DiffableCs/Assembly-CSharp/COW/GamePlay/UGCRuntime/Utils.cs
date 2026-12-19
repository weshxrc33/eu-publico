// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public static class Utils // TypeDefIndex: 38296
{

	// Fields
	private const string LOC_STRING_V2 = "@LOC_STRING_V2";

	// Methods

	// RVA: 0x6F3F8BC Offset: 0x6F3F8BC VA: 0x6F3F8BC
	public static void PCall(StackContext stackContext) { }

	// RVA: 0x6F403C0 Offset: 0x6F403C0 VA: 0x6F403C0
	public static string GetCallStackToString(string runningCodeID, StackContext stackContext) { }

	// RVA: 0x6F402C4 Offset: 0x6F402C4 VA: 0x6F402C4
	public static void InvokeAPI(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F3FEC8 Offset: 0x6F3FEC8 VA: 0x6F3FEC8
	public static bool InvokeCmd(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F46510 Offset: 0x6F46510 VA: 0x6F46510
	public static UGCSimpleValue InvokeCmd_Variable(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F405FC Offset: 0x6F405FC VA: 0x6F405FC
	public static void InvokeCmd_WaitForNextFrame(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F406C8 Offset: 0x6F406C8 VA: 0x6F406C8
	public static void InvokeCmd_WaitForSeconds(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F46994 Offset: 0x6F46994 VA: 0x6F46994
	public static void InvokeCmd_WaitForCondition(WaitForConditionFunc conditionFunc, StackContext stackContext) { }

	// RVA: 0x6F407F4 Offset: 0x6F407F4 VA: 0x6F407F4
	public static void InvokeCmd_CodeBlock(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F40C78 Offset: 0x6F40C78 VA: 0x6F40C78
	public static void InvokeCmd_Branch(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F46B20 Offset: 0x6F46B20 VA: 0x6F46B20
	public static bool IsEmptyLoop(int start, int end, int step) { }

	// RVA: 0x6F40E2C Offset: 0x6F40E2C VA: 0x6F40E2C
	public static void InvokeCmd_ForIndex(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F410D8 Offset: 0x6F410D8 VA: 0x6F410D8
	public static void InvokeCmd_ForLoopRange(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F41754 Offset: 0x6F41754 VA: 0x6F41754
	public static void InvokeCmd_While(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F41BC0 Offset: 0x6F41BC0 VA: 0x6F41BC0
	public static void InvokeCmd_Return(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F418D8 Offset: 0x6F418D8 VA: 0x6F418D8
	public static void InvokeCmd_Break(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F41A48 Offset: 0x6F41A48 VA: 0x6F41A48
	public static void InvokeCmd_Continue(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F46F14 Offset: 0x6F46F14 VA: 0x6F46F14
	public static bool ValueEqual(object left, object right) { }

	// RVA: 0x6F44EA4 Offset: 0x6F44EA4 VA: 0x6F44EA4
	public static void InvokeCmd_CompareOp(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F45330 Offset: 0x6F45330 VA: 0x6F45330
	public static void InvokeCmd_ArithmeticOp(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F479A0 Offset: 0x6F479A0 VA: 0x6F479A0
	public static void ArithmeticOp(UGCSimpleValue leftCoreValue, UGCSimpleValue rightCoreValue, EDIHCMLODEI arithmeticType, StackContext stackContext) { }

	// RVA: 0x6F475A0 Offset: 0x6F475A0 VA: 0x6F475A0
	public static int ArithmeticOpInt(int leftInt, int rightInt, EDIHCMLODEI arithmeticType, StackContext stackContext) { }

	// RVA: 0x6F478C8 Offset: 0x6F478C8 VA: 0x6F478C8
	public static float ArithmeticOpFloat(float left, float right, EDIHCMLODEI arithmeticType, StackContext stackContext) { }

	// RVA: 0x6F47408 Offset: 0x6F47408 VA: 0x6F47408
	public static bool IsBigFloatValue(UGCSimpleValue value) { }

	// RVA: 0x6F47E14 Offset: 0x6F47E14 VA: 0x6F47E14
	public static bool TryCreateExactNumber(UGCSimpleValue value, out ExactNumber result) { }

	[IDTag(2)]
	// RVA: 0x6F47D2C Offset: 0x6F47D2C VA: 0x6F47D2C
	public static ExactNumber ArithmeticOpBigFloat(UGCSimpleValue leftValue, UGCSimpleValue rightValue, EDIHCMLODEI arithmeticType, StackContext stackContext) { }

	[IDTag(1)]
	// RVA: 0x6F474B8 Offset: 0x6F474B8 VA: 0x6F474B8
	private static ExactNumber ArithmeticOpBigFloat(object leftValue, object rightValue, EDIHCMLODEI arithmeticType, StackContext stackContext) { }

	[IDTag(0)]
	// RVA: 0x6F47FC0 Offset: 0x6F47FC0 VA: 0x6F47FC0
	private static ExactNumber ArithmeticOpBigFloat(ExactNumber left, ExactNumber right, EDIHCMLODEI arithmeticType, StackContext stackContext) { }

	// RVA: 0x6F48180 Offset: 0x6F48180 VA: 0x6F48180
	public static string UGCSafeValue2String(object value) { }

	// RVA: 0x6F482C4 Offset: 0x6F482C4 VA: 0x6F482C4
	public static string ValueToString(object value, bool dumpElement = false) { }

	// RVA: 0x6F45804 Offset: 0x6F45804 VA: 0x6F45804
	public static void InvokeCmd_StringConcat(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F45938 Offset: 0x6F45938 VA: 0x6F45938
	public static void InvokeCmd_StringFormat(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F45B6C Offset: 0x6F45B6C VA: 0x6F45B6C
	public static void InvokeCmd_FormatStr(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F48E00 Offset: 0x6F48E00 VA: 0x6F48E00
	public static string FormatUGCString(string formatString, List<object> paramArray) { }

	// RVA: 0x6F49604 Offset: 0x6F49604 VA: 0x6F49604
	private static int FindCompositeFormatItemEnd(string formatString, int startIndex) { }

	// RVA: 0x6F49810 Offset: 0x6F49810 VA: 0x6F49810
	private static bool IsLegacyClientFormatVerb(char verb) { }

	// RVA: 0x6F49880 Offset: 0x6F49880 VA: 0x6F49880
	private static bool IsLegacyClientFormatSpec(string spec) { }

	// RVA: 0x6F49A44 Offset: 0x6F49A44 VA: 0x6F49A44
	private static string ConvertLegacyGoFormatToComposite(string spec, char verb, int argIndex) { }

	// RVA: 0x6F49D24 Offset: 0x6F49D24 VA: 0x6F49D24
	private static void AppendPendingGoFormat(StringBuilder builder, List<Utils.PendingGoFormat> pendingFormats, string tokenPrefix, string spec, char verb, object param) { }

	// RVA: 0x6F49EE4 Offset: 0x6F49EE4 VA: 0x6F49EE4
	private static string ApplyPendingGoFormats(string result, List<Utils.PendingGoFormat> pendingFormats, string tokenPrefix) { }

	// RVA: 0x6F4A100 Offset: 0x6F4A100 VA: 0x6F4A100
	private static string FormatGoValue(string spec, char verb, object param) { }

	// RVA: 0x6F4A040 Offset: 0x6F4A040 VA: 0x6F4A040
	private static string GetGoFormatToken(string tokenPrefix, int index) { }

	// RVA: 0x6F4A1F0 Offset: 0x6F4A1F0 VA: 0x6F4A1F0
	private static string FormatBigFloat(string spec, char verb, ExactNumber value) { }

	// RVA: 0x6F4A5B4 Offset: 0x6F4A5B4 VA: 0x6F4A5B4
	private static string FormatNonBigFloat(string spec, char verb, object value) { }

	// RVA: 0x6F4AA38 Offset: 0x6F4AA38 VA: 0x6F4AA38
	private static string FormatInteger(string spec, int value, int radix, bool upper) { }

	// RVA: 0x6F4AC00 Offset: 0x6F4AC00 VA: 0x6F4AC00
	private static string FormatFloat(string spec, char verb, double value) { }

	// RVA: 0x6F4AE4C Offset: 0x6F4AE4C VA: 0x6F4AE4C
	private static string ApplyStringFormat(string spec, string value) { }

	// RVA: 0x6F4AF4C Offset: 0x6F4AF4C VA: 0x6F4AF4C
	private static int ParseWidth(string spec) { }

	// RVA: 0x6F4B1D8 Offset: 0x6F4B1D8 VA: 0x6F4B1D8
	private static int ParsePrecision(string spec) { }

	// RVA: 0x6F4B0EC Offset: 0x6F4B0EC VA: 0x6F4B0EC
	private static bool HasZeroPadding(string spec) { }

	// RVA: 0x6F45C9C Offset: 0x6F45C9C VA: 0x6F45C9C
	public static void InvokeCmd_BitwiseCommon(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F45E44 Offset: 0x6F45E44 VA: 0x6F45E44
	public static void InvokeCmd_BitwiseIntToList(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F46030 Offset: 0x6F46030 VA: 0x6F46030
	public static void InvokeCmd_BitwiseListToInt(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F461F8 Offset: 0x6F461F8 VA: 0x6F461F8
	public static void InvokeCmd_BitwiseNot(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F462FC Offset: 0x6F462FC VA: 0x6F462FC
	public static void InvokeCmd_Not(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F42E94 Offset: 0x6F42E94 VA: 0x6F42E94
	public static void InvokeCmd_CallSelfFunc(bool isSyncCall, HJOMBGEIKCP target, StackContext upStack) { }

	// RVA: 0x6F432AC Offset: 0x6F432AC VA: 0x6F432AC
	public static void InvokeCmd_CallCustomFunc(bool isSyncCall, HJOMBGEIKCP target, StackContext upStack) { }

	// RVA: 0x6F437CC Offset: 0x6F437CC VA: 0x6F437CC
	public static void InvokeCmd_CallGlobalCustomFunc(bool isSyncCall, HJOMBGEIKCP target, StackContext upStack) { }

	// RVA: 0x6F43CDC Offset: 0x6F43CDC VA: 0x6F43CDC
	public static void InvokeCmd_FuncPointInvoke(bool isSyncCall, HJOMBGEIKCP target, StackContext upStack) { }

	// RVA: 0x6F4B698 Offset: 0x6F4B698 VA: 0x6F4B698
	public static object GetConstValueFromData(UGCVarValueDataV2 varValueData, UGCRuntime runtime) { }

	// RVA: 0x6F4C740 Offset: 0x6F4C740 VA: 0x6F4C740
	public static UGCSimpleValue GetConstCoreValue(UGCVarValueDataV2 varValueData, UGCSimpleValue refCoreValue, UGCRuntime runtime) { }

	// RVA: 0x6F4C0CC Offset: 0x6F4C0CC VA: 0x6F4C0CC
	public static List<object> GetConstListValueFromData(UGCVarValueDataV2 varValueData, UGCRuntime runtime) { }

	// RVA: 0x6F4C370 Offset: 0x6F4C370 VA: 0x6F4C370
	public static SimpleMap GetConstMapValueFromData(UGCVarValueDataV2 varValueData, UGCRuntime runtime) { }

	// RVA: 0x6F4BCF0 Offset: 0x6F4BCF0 VA: 0x6F4BCF0
	public static LocString GetConstLocStringValueFromData(UGCVarValueDataV2 varValueData, UGCRuntime runtime) { }

	// RVA: 0x6F4C54C Offset: 0x6F4C54C VA: 0x6F4C54C
	public static object GetConstFuncPointValueFromData(UGCVarValueDataV2 varValueData) { }

	// RVA: 0x6F4BBD8 Offset: 0x6F4BBD8 VA: 0x6F4BBD8
	public static Quaternion GetConstQuaValueFromData(UGCVarValueDataV2 varValueData) { }

	// RVA: 0x6F4BADC Offset: 0x6F4BADC VA: 0x6F4BADC
	public static Vector3 GetConstVec3ValueFromData(UGCVarValueDataV2 varValueData) { }

	// RVA: 0x6F4B9F8 Offset: 0x6F4B9F8 VA: 0x6F4B9F8
	public static Vector2 GetConstVec2ValueFromData(UGCVarValueDataV2 varValueData) { }

	// RVA: 0x6F4C6C4 Offset: 0x6F4C6C4 VA: 0x6F4C6C4
	public static object GetConstEntityRefValueFromData(UGCVarValueDataV2 varValueData, UGCRuntime runtime) { }

	// RVA: 0x6F46D00 Offset: 0x6F46D00 VA: 0x6F46D00
	public static object GetVarInterfaceValueFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F4CBE4 Offset: 0x6F4CBE4 VA: 0x6F4CBE4
	public static LocString GetLocStringFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F46E88 Offset: 0x6F46E88 VA: 0x6F46E88
	public static UGCSimpleValue GetVarCoreValueFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F48B3C Offset: 0x6F48B3C VA: 0x6F48B3C
	public static List<object> GetListValueFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F4D4D4 Offset: 0x6F4D4D4 VA: 0x6F4D4D4
	public static int ConvertListToLayerMask(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F4D04C Offset: 0x6F4D04C VA: 0x6F4D04C
	public static List<object> ConvertListByInterface(object listInterface) { }

	// RVA: 0x6F4C98C Offset: 0x6F4C98C VA: 0x6F4C98C
	public static SimpleMap GetMapValueFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F46A68 Offset: 0x6F46A68 VA: 0x6F46A68
	public static bool GetBoolValueFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F468DC Offset: 0x6F468DC VA: 0x6F468DC
	public static int GetIntValueFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F4DA10 Offset: 0x6F4DA10 VA: 0x6F4DA10
	public static long GetInt64ValueFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F4DAF0 Offset: 0x6F4DAF0 VA: 0x6F4DAF0
	public static float GetFloatValueFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F46BB0 Offset: 0x6F46BB0 VA: 0x6F46BB0
	public static string GetStringValueFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F4B328 Offset: 0x6F4B328 VA: 0x6F4B328
	public static UGCLogicEntity GetEntityValueFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F4B47C Offset: 0x6F4B47C VA: 0x6F4B47C
	public static FuncPoint GetFuncPointFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F4DC14 Offset: 0x6F4DC14 VA: 0x6F4DC14
	public static Quaternion GetQuaternionFromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F4DDCC Offset: 0x6F4DDCC VA: 0x6F4DDCC
	public static Vector3 GetVec3FromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F4DF58 Offset: 0x6F4DF58 VA: 0x6F4DF58
	public static Vector2 GetVec2FromData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6F41D58 Offset: 0x6F41D58 VA: 0x6F41D58
	public static void InvokeCmd_DefStackVar(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F44658 Offset: 0x6F44658 VA: 0x6F44658
	public static void InvokeCmd_GetStackVar(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F448B4 Offset: 0x6F448B4 VA: 0x6F448B4
	public static void InvokeCmd_GetStackVarByIndex(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F41F10 Offset: 0x6F41F10 VA: 0x6F41F10
	public static void InvokeCmd_SetStackVar(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F422F0 Offset: 0x6F422F0 VA: 0x6F422F0
	public static void InvokeCmd_SetStackVarByIndex(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F44B2C Offset: 0x6F44B2C VA: 0x6F44B2C
	public static void InvokeCmd_GetScriptVar(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F44D7C Offset: 0x6F44D7C VA: 0x6F44D7C
	public static void InvokeCmd_GetSelfScriptVar(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F42710 Offset: 0x6F42710 VA: 0x6F42710
	public static void InvokeCmd_SetScriptVar(HJOMBGEIKCP target, StackContext stackContext) { }

	// RVA: 0x6F42BB0 Offset: 0x6F42BB0 VA: 0x6F42BB0
	public static void InvokeCmd_SetSelfScriptVar(HJOMBGEIKCP target, StackContext stackContext) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[IsReadOnly]
private struct CompareOperand // TypeDefIndex: 38294
{

	// Fields
	private readonly DCJIINBALOC type; // 0x0
	private readonly long integer; // 0x8
	private readonly bool isNumber; // 0x10
	private readonly Vector4 components; // 0x14
	public readonly double Number; // 0x28
	public readonly object Raw; // 0x30

	// Methods

	// RVA: 0x6F4E298 Offset: 0x6F4E298 VA: 0x6F4E298
	public void .ctor(UGCSimpleValue value, bool equality) { }

	// RVA: 0x6F4E5EC Offset: 0x6F4E5EC VA: 0x6F4E5EC
	public bool TryGetExact(out ExactNumber result) { }

	// RVA: 0x6F4E6E0 Offset: 0x6F4E6E0 VA: 0x6F4E6E0
	public bool IsEqualTo(Utils.CompareOperand other) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class PendingGoFormat // TypeDefIndex: 38295
{

	// Fields
	public string Spec; // 0x10
	public char Verb; // 0x18
	public object Param; // 0x20

	// Methods

	// RVA: 0x6F4E9FC Offset: 0x6F4E9FC VA: 0x6F4E9FC
	public void .ctor() { }
}
