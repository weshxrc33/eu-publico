// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public static class UGCCoreFunc // TypeDefIndex: 38328
{

	// Fields
	public const uint TypeCheckLegalityLevel_None = 0;
	public const uint TypeCheckLegalityLevel_AntiHack = 1;
	public const uint TypeCheckLegalityLevel_ValueTypeProtect = 2;
	public const uint TypeCheckLegalityLevel_TypeMatch = 4;

	// Methods

	// RVA: 0x6F729C8 Offset: 0x6F729C8 VA: 0x6F729C8
	public static Tuple2<bool, bool> UGCTryConvertBoolByInterface(UGCRuntime ugcRuntime, object boolInterface) { }

	// RVA: 0x6F72AB8 Offset: 0x6F72AB8 VA: 0x6F72AB8
	public static Tuple2<int, bool> UGCTryConvertIntByInterface(UGCRuntime ugcRuntime, object numInterface) { }

	// RVA: 0x6F72CF8 Offset: 0x6F72CF8 VA: 0x6F72CF8
	public static Tuple2<long, bool> UGCTryConvertInt64ByInterface(UGCRuntime ugcRuntime, object numInterface) { }

	// RVA: 0x6F72F50 Offset: 0x6F72F50 VA: 0x6F72F50
	public static int UGCConvertIntByInterface(UGCRuntime ugcRuntime, object numInterface) { }

	// RVA: 0x6F730E4 Offset: 0x6F730E4 VA: 0x6F730E4
	public static long UGCConvertInt64ByInterface(UGCRuntime ugcRuntime, object numInterface) { }

	// RVA: 0x6F73278 Offset: 0x6F73278 VA: 0x6F73278
	public static Tuple2<float, bool> UGCTryConvertFloatByInterface(UGCRuntime ugcRuntime, object numInterface) { }

	// RVA: 0x6F73398 Offset: 0x6F73398 VA: 0x6F73398
	public static float UGCConvertFloatByInterface(UGCRuntime ugcRuntime, object numInterface) { }

	// RVA: 0x6F73438 Offset: 0x6F73438 VA: 0x6F73438
	public static Tuple2<string, bool> UGCTryConvertStringByInterface(UGCRuntime ugcRuntime, object strInterface) { }

	// RVA: 0x6F734E0 Offset: 0x6F734E0 VA: 0x6F734E0
	public static string UGCConvertStringByInterface(UGCRuntime ugcRuntime, object strInterface) { }

	// RVA: 0x6F73578 Offset: 0x6F73578 VA: 0x6F73578
	public static Tuple2<Vector3, bool> UGCTryConvertVector3ByInterface(UGCRuntime ugcRuntime, object vector3Interface) { }

	// RVA: 0x6F7368C Offset: 0x6F7368C VA: 0x6F7368C
	public static Tuple2<Vector2, bool> UGCTryConvertVector2ByInterface(UGCRuntime ugcRuntime, object vector2Interface) { }

	// RVA: 0x6F737EC Offset: 0x6F737EC VA: 0x6F737EC
	public static Tuple2<Quaternion, bool> UGCTryConvertQuaternionByInterface(UGCRuntime ugcRuntime, object quaternionInterface) { }

	// RVA: 0x6F7390C Offset: 0x6F7390C VA: 0x6F7390C
	public static List<object> UGCConvertListByInterface(UGCRuntime ugcRuntime, object listInterface) { }

	// RVA: 0x6F73E2C Offset: 0x6F73E2C VA: 0x6F73E2C
	public static Tuple2<UGCLogicEntity, bool> UGCTryConvertEntityByInterface(UGCRuntime ugcRuntime, object entityInterface) { }

	// RVA: 0x6F73FA0 Offset: 0x6F73FA0 VA: 0x6F73FA0
	public static UGCLogicEntity UGCConvertEntityByInterface(UGCRuntime ugcRuntime, object entityInterface) { }

	// RVA: 0x6F74038 Offset: 0x6F74038 VA: 0x6F74038
	public static Dictionary<object, object> UGCGetConstMapValue(OOAEJJAGBLC mapValue, UGCRuntime runtime) { }

	// RVA: 0x6F74C58 Offset: 0x6F74C58 VA: 0x6F74C58
	public static bool TryReadBigFloatConstant(PEMBJICGCGE data, out ExactNumber value) { }

	// RVA: 0x6F74CDC Offset: 0x6F74CDC VA: 0x6F74CDC
	public static object ReadBigFloatConstant(PEMBJICGCGE data) { }

	// RVA: 0x6F74258 Offset: 0x6F74258 VA: 0x6F74258
	public static object UGCGetConstValueByVarValueData(UGCVarValueDataV2 varValueData, UGCRuntime ugcRuntime, bool fromRuntime = true) { }

	// RVA: 0x6F713B8 Offset: 0x6F713B8 VA: 0x6F713B8
	public static bool UGCGetConstValueByVarValueDataNoGC(UGCVarValueDataV2 varValueData, UGCRuntime ugcRuntime, ref IUGCValue outValue) { }

	// RVA: 0x6F74E2C Offset: 0x6F74E2C VA: 0x6F74E2C
	public static bool UGCValueEqual(object left, object right) { }

	// RVA: 0x6F754F8 Offset: 0x6F754F8 VA: 0x6F754F8
	public static bool CanAssignByBool(UGCRuntime runtime, DCJIINBALOC expectType, string varName = "") { }

	// RVA: 0x6F75890 Offset: 0x6F75890 VA: 0x6F75890
	public static bool CanAssignByInt(UGCRuntime runtime, DCJIINBALOC expectType, string varName = "") { }

	// RVA: 0x6F75C5C Offset: 0x6F75C5C VA: 0x6F75C5C
	public static bool CanAssignByInt64(UGCRuntime runtime, DCJIINBALOC expectType, string varNameOrType = "") { }

	// RVA: 0x6F76024 Offset: 0x6F76024 VA: 0x6F76024
	public static bool CanAssignByFloat(UGCRuntime runtime, DCJIINBALOC expectType, string varNameOrType = "") { }

	// RVA: 0x6F763E8 Offset: 0x6F763E8 VA: 0x6F763E8
	public static bool CanAssignByVec3(UGCRuntime runtime, DCJIINBALOC expectType, string varNameOrType = "") { }

	// RVA: 0x6F7674C Offset: 0x6F7674C VA: 0x6F7674C
	public static bool CanAssignByVec2(UGCRuntime runtime, DCJIINBALOC expectType, string varNameOrType = "") { }

	// RVA: 0x6F76AA8 Offset: 0x6F76AA8 VA: 0x6F76AA8
	public static bool CanAssignByQaternion(UGCRuntime runtime, DCJIINBALOC expectType, string varNameOrType = "") { }

	// RVA: 0x6F76E04 Offset: 0x6F76E04 VA: 0x6F76E04
	private static object ValueTypeLegalityProtection(UGCRuntime ugcRuntime, DCJIINBALOC expectType, object targetValue) { }

	// RVA: 0x6F771D0 Offset: 0x6F771D0 VA: 0x6F771D0
	public static Tuple2<object, bool> UGCAssignmentOperatorCheck(UGCRuntime ugcRuntime, long tempType, object targetValue, uint options) { }

	// RVA: 0x6F75004 Offset: 0x6F75004 VA: 0x6F75004
	public static DCJIINBALOC UGCGetValueReflectType(object value) { }

	// RVA: 0x6F7790C Offset: 0x6F7790C VA: 0x6F7790C
	public static string UGCGetStringByDataOrigin(object value, PropValueChangeOriginType orginType) { }

	// RVA: 0x6F77B88 Offset: 0x6F77B88 VA: 0x6F77B88
	public static int UGCGetIntByDataOrigin(object value, PropValueChangeOriginType orginType) { }

	// RVA: 0x6F77DEC Offset: 0x6F77DEC VA: 0x6F77DEC
	public static IEnumerable UGCGetListByDataOrigin(object value, PropValueChangeOriginType orginType) { }
}
