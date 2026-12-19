// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public static class UGCBytecodeCompiler // TypeDefIndex: 38285
{

	// Methods

	// RVA: 0x6F3EB98 Offset: 0x6F3EB98 VA: 0x6F3EB98
	public static UGCCompiledFunc Compile(HJOMBGEIKCP root, UGCRuntime runtime, ScriptScope compileScope) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class LoopPatch // TypeDefIndex: 38277
{

	// Fields
	public readonly List<int> BreakJumps; // 0x10
	public readonly List<int> ContinueJumps; // 0x18

	// Methods

	// RVA: 0x6F3EC5C Offset: 0x6F3EC5C VA: 0x6F3EC5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Builder // TypeDefIndex: 38284
{

	// Fields
	private readonly HJOMBGEIKCP root; // 0x10
	private readonly UGCRuntime runtime; // 0x18
	private readonly ScriptScope compileScope; // 0x20
	private readonly List<UGCBytecodeInstruction> instructions; // 0x28
	private readonly List<UGCBytecodeConstValue> constPool; // 0x30
	private readonly List<UGCBytecodeCallSite> callSites; // 0x38
	private readonly List<UGCBytecodeNativeApiSite> nativeApiSites; // 0x40
	private readonly List<UGCBytecodePropertySite> propertySites; // 0x48
	private readonly List<int[]> stringConcatSites; // 0x50
	private Dictionary<string, int> localSlots; // 0x58
	private readonly List<long> slotTypes; // 0x60
	private readonly List<string> slotNames; // 0x68
	private readonly List<bool> argIsOut; // 0x70
	private readonly List<int> argSlots; // 0x78
	private readonly Dictionary<int, int> listInitInstructionBySlot; // 0x80
	private readonly Dictionary<int, long> mapValueTypeBySlot; // 0x88
	private readonly Stack<UGCBytecodeCompiler.LoopPatch> loopPatches; // 0x90
	private UGCBytecodeDebugSite debugSite; // 0x98
	private readonly List<UGCBytecodeDebugSite> debugSites; // 0xA0
	private int argCount; // 0xA8
	private int loopCount; // 0xAC

	// Properties
	private int CurrentPC { get; }

	// Methods

	// RVA: 0x6EFCD64 Offset: 0x6EFCD64 VA: 0x6EFCD64
	public void .ctor(HJOMBGEIKCP root, UGCRuntime runtime, ScriptScope compileScope) { }

	// RVA: 0x6EFD290 Offset: 0x6EFD290 VA: 0x6EFD290
	public UGCCompiledFunc Compile() { }

	[Conditional("UNITY_EDITOR")]
	// RVA: 0x6EFDC4C Offset: 0x6EFDC4C VA: 0x6EFDC4C
	private void RecordFailure(HJOMBGEIKCP node, string stage) { }

	// RVA: 0x6EFD714 Offset: 0x6EFD714 VA: 0x6EFD714
	private static bool IsCodeBlock(int type) { }

	// RVA: 0x6EFD774 Offset: 0x6EFD774 VA: 0x6EFD774
	private bool CompileCodeBlockArgs(HJOMBGEIKCP target) { }

	// RVA: 0x6EFDA8C Offset: 0x6EFDA8C VA: 0x6EFDA8C
	private bool CompileBlock(List<HJOMBGEIKCP> targets, int depth) { }

	// RVA: 0x6EFE124 Offset: 0x6EFE124 VA: 0x6EFE124
	private bool CompileCommand(HJOMBGEIKCP target, int depth) { }

	// RVA: 0x6EFE504 Offset: 0x6EFE504 VA: 0x6EFE504
	private bool CompileCommandCore(HJOMBGEIKCP target, int depth) { }

	// RVA: 0x6EFEFA4 Offset: 0x6EFEFA4 VA: 0x6EFEFA4
	private bool CompileDefLocalVar(HJOMBGEIKCP target, int depth) { }

	// RVA: 0x6EFF1E4 Offset: 0x6EFF1E4 VA: 0x6EFF1E4
	private bool CompileSetLocalVar(HJOMBGEIKCP target, bool byIndex) { }

	// RVA: 0x6F01D90 Offset: 0x6F01D90 VA: 0x6F01D90
	private bool CompileIf(HJOMBGEIKCP target, int depth) { }

	// RVA: 0x6F0559C Offset: 0x6F0559C VA: 0x6F0559C
	private bool CompileForIndex(HJOMBGEIKCP target, int depth) { }

	// RVA: 0x6F05C8C Offset: 0x6F05C8C VA: 0x6F05C8C
	private bool CompileForLoopRange(HJOMBGEIKCP target, int depth) { }

	// RVA: 0x6F022A0 Offset: 0x6F022A0 VA: 0x6F022A0
	private bool CompileWhile(HJOMBGEIKCP target, int depth) { }

	// RVA: 0x6F06350 Offset: 0x6F06350 VA: 0x6F06350
	private bool TryCompileIntWhileCondition(UGCVarValueDataV2 data, out int conditionSlot, out int leftSlot, out int rightSlot, out int compareType) { }

	// RVA: 0x6F065C0 Offset: 0x6F065C0 VA: 0x6F065C0
	private bool TryGetIntWhileOperand(UGCVarValueDataV2 data, out int slot) { }

	// RVA: 0x6F02908 Offset: 0x6F02908 VA: 0x6F02908
	private bool CompileBreak() { }

	// RVA: 0x6F02AB8 Offset: 0x6F02AB8 VA: 0x6F02AB8
	private bool CompileContinue() { }

	// RVA: 0x6F02C68 Offset: 0x6F02C68 VA: 0x6F02C68
	private bool CompileReturn(HJOMBGEIKCP target) { }

	// RVA: 0x6F012EC Offset: 0x6F012EC VA: 0x6F012EC
	private bool CompileWaitNextFrame() { }

	// RVA: 0x6F01398 Offset: 0x6F01398 VA: 0x6F01398
	private bool CompileWaitSeconds(HJOMBGEIKCP target) { }

	// RVA: 0x6F06E5C Offset: 0x6F06E5C VA: 0x6F06E5C
	private bool CompileGetSelfGraphProperty(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F07274 Offset: 0x6F07274 VA: 0x6F07274
	private bool CompileGetGraphProperty(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6EFF518 Offset: 0x6EFF518 VA: 0x6EFF518
	private bool CompileSetSelfGraphProperty(HJOMBGEIKCP func) { }

	// RVA: 0x6EFF7A8 Offset: 0x6EFF7A8 VA: 0x6EFF7A8
	private bool CompileSetGraphProperty(HJOMBGEIKCP func) { }

	// RVA: 0x6F071B4 Offset: 0x6F071B4 VA: 0x6F071B4
	private int ResolvePropertyIndex(string graphID, string propertyID) { }

	// RVA: 0x6F04C20 Offset: 0x6F04C20 VA: 0x6F04C20
	private bool CompileExpression(UGCVarValueDataV2 valueData, out int resultSlot) { }

	// RVA: 0x6EFFA6C Offset: 0x6EFFA6C VA: 0x6EFFA6C
	private bool CompileFunctionExpression(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F044D4 Offset: 0x6F044D4 VA: 0x6F044D4
	private bool CompileNativeApi(HJOMBGEIKCP func, bool requireReturnValue, out int resultSlot) { }

	// RVA: 0x6F0EEE8 Offset: 0x6F0EEE8 VA: 0x6F0EEE8
	private int AllocateNativeResultSlot(HJOMBGEIKCP func, long defaultType) { }

	// RVA: 0x6F08B78 Offset: 0x6F08B78 VA: 0x6F08B78
	private bool CompileStringLength(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F08CE4 Offset: 0x6F08CE4 VA: 0x6F08CE4
	private bool CompileStringFind(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F08EA0 Offset: 0x6F08EA0 VA: 0x6F08EA0
	private bool CompileStringSub(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0905C Offset: 0x6F0905C VA: 0x6F0905C
	private bool CompileStringTransform(HJOMBGEIKCP func, int transformMode, out int resultSlot) { }

	// RVA: 0x6F03564 Offset: 0x6F03564 VA: 0x6F03564
	private bool CompileListClear(HJOMBGEIKCP func, bool requireReturnValue, out int resultSlot) { }

	// RVA: 0x6F097F0 Offset: 0x6F097F0 VA: 0x6F097F0
	private bool CompileListIndexOf(HJOMBGEIKCP func, bool last, out int resultSlot) { }

	// RVA: 0x6F0DA00 Offset: 0x6F0DA00 VA: 0x6F0DA00
	private bool CompileColorGet(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F036EC Offset: 0x6F036EC VA: 0x6F036EC
	private bool CompileColorGetChannel(HJOMBGEIKCP func, bool requireReturnValue, out int resultSlot) { }

	// RVA: 0x6F0DBE8 Offset: 0x6F0DBE8 VA: 0x6F0DBE8
	private bool CompileBitwiseCommon(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0DDA4 Offset: 0x6F0DDA4 VA: 0x6F0DDA4
	private bool CompileBitwiseNot(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0DF10 Offset: 0x6F0DF10 VA: 0x6F0DF10
	private bool CompileBitwiseIntToList(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0E084 Offset: 0x6F0E084 VA: 0x6F0E084
	private bool CompileBitwiseListToInt(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0E464 Offset: 0x6F0E464 VA: 0x6F0E464
	private bool CompileNativeApiSlots(HJOMBGEIKCP func, out int[] argSlots, out int[] outSlots) { }

	// RVA: 0x6F0F0BC Offset: 0x6F0F0BC VA: 0x6F0F0BC
	private bool CompileNativeFormatString(HJOMBGEIKCP func, out int[] argSlots, out int[] outSlots) { }

	// RVA: 0x6F0F38C Offset: 0x6F0F38C VA: 0x6F0F38C
	private bool CompileNativeArgsAndOuts(HJOMBGEIKCP func, int[] argParamIndexes, int[] outParamIndexes, long[] outTypes, out int[] argSlots, out int[] outSlots) { }

	// RVA: 0x6F0EF98 Offset: 0x6F0EF98 VA: 0x6F0EF98
	private bool GetOrAllocateOutputSlot(string varName, long typeID, out int slot) { }

	// RVA: 0x6F0EA88 Offset: 0x6F0EA88 VA: 0x6F0EA88
	private static bool NativeApiHasReturnValue(int apiID) { }

	// RVA: 0x6F0EC14 Offset: 0x6F0EC14 VA: 0x6F0EC14
	private static long GetNativeApiDefaultReturnType(int apiID) { }

	// RVA: 0x6F0E1F0 Offset: 0x6F0E1F0 VA: 0x6F0E1F0
	private static bool IsNativeApiSupported(int apiID) { }

	// RVA: 0x6F04014 Offset: 0x6F04014 VA: 0x6F04014
	private bool CompileSelfCall(HJOMBGEIKCP func, bool requireReturnValue, bool isSyncCall, out int resultSlot) { }

	// RVA: 0x6F04180 Offset: 0x6F04180 VA: 0x6F04180
	private bool CompileEntityCall(HJOMBGEIKCP func, bool requireReturnValue, bool isSyncCall, out int resultSlot) { }

	// RVA: 0x6F04348 Offset: 0x6F04348 VA: 0x6F04348
	private bool CompileGlobalCall(HJOMBGEIKCP func, bool requireReturnValue, bool isSyncCall, out int resultSlot) { }

	// RVA: 0x6F0FB10 Offset: 0x6F0FB10 VA: 0x6F0FB10
	private bool CompileResolvedCall(HJOMBGEIKCP func, UGCBytecodeCallKind kind, int entitySlot, string graphID, string funcID, List<UGCVarValueDataV2> callArgs, bool requireReturnValue, bool isSyncCall, out int resultSlot) { }

	// RVA: 0x6F07504 Offset: 0x6F07504 VA: 0x6F07504
	private bool CompileEntityExpression(UGCVarValueDataV2 valueData, out int resultSlot) { }

	// RVA: 0x6F07B6C Offset: 0x6F07B6C VA: 0x6F07B6C
	private bool CompileThisEntity(out int resultSlot) { }

	// RVA: 0x6F07C34 Offset: 0x6F07C34 VA: 0x6F07C34
	private bool CompileGlobalEntity(out int resultSlot) { }

	// RVA: 0x6F07CFC Offset: 0x6F07CFC VA: 0x6F07CFC
	private bool CompileLocalPlayer(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F07E20 Offset: 0x6F07E20 VA: 0x6F07E20
	private bool CompileAllPlayers(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F07F58 Offset: 0x6F07F58 VA: 0x6F07F58
	private bool CompileHasComponent(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F080F8 Offset: 0x6F080F8 VA: 0x6F080F8
	private bool CompileGetReplicationData(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F03E48 Offset: 0x6F03E48 VA: 0x6F03E48
	private bool CompileSetReplicationData(HJOMBGEIKCP func) { }

	// RVA: 0x6F10138 Offset: 0x6F10138 VA: 0x6F10138
	private bool CompileOutArgSlot(UGCVarValueDataV2 valueData, long paramType, out int slot, out string varName) { }

	// RVA: 0x6F0F7AC Offset: 0x6F0F7AC VA: 0x6F0F7AC
	private bool TryGetLocalVarName(UGCVarValueDataV2 valueData, out string varName) { }

	// RVA: 0x6F06768 Offset: 0x6F06768 VA: 0x6F06768
	private bool CompileGetLocalVar(HJOMBGEIKCP func, bool byIndex, out int resultSlot) { }

	// RVA: 0x6F095F0 Offset: 0x6F095F0 VA: 0x6F095F0
	private bool CompileNewList(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F076AC Offset: 0x6F076AC VA: 0x6F076AC
	private bool CompileListLiteral(UGCVarValueDataV2 valueData, out int resultSlot) { }

	// RVA: 0x6F091E0 Offset: 0x6F091E0 VA: 0x6F091E0
	private bool CompileListLength(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F093E0 Offset: 0x6F093E0 VA: 0x6F093E0
	private bool CompileListGet(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F02E08 Offset: 0x6F02E08 VA: 0x6F02E08
	private bool CompileListSet(HJOMBGEIKCP func) { }

	// RVA: 0x6F03020 Offset: 0x6F03020 VA: 0x6F03020
	private bool CompileListAppend(HJOMBGEIKCP func) { }

	// RVA: 0x6F031FC Offset: 0x6F031FC VA: 0x6F031FC
	private bool CompileListContains(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F033B8 Offset: 0x6F033B8 VA: 0x6F033B8
	private bool CompileListRemoveAt(HJOMBGEIKCP func) { }

	// RVA: 0x6F099A4 Offset: 0x6F099A4 VA: 0x6F099A4
	private bool CompileNewMap(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F07890 Offset: 0x6F07890 VA: 0x6F07890
	private bool CompileMapLiteral(UGCVarValueDataV2 valueData, out int resultSlot) { }

	// RVA: 0x6F09A80 Offset: 0x6F09A80 VA: 0x6F09A80
	private bool CompileMapGet(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F03958 Offset: 0x6F03958 VA: 0x6F03958
	private bool CompileMapSet(HJOMBGEIKCP func) { }

	// RVA: 0x6F09CA0 Offset: 0x6F09CA0 VA: 0x6F09CA0
	private bool CompileMapContains(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F03B10 Offset: 0x6F03B10 VA: 0x6F03B10
	private bool CompileMapRemove(HJOMBGEIKCP func) { }

	// RVA: 0x6F03C8C Offset: 0x6F03C8C VA: 0x6F03C8C
	private bool CompileMapClear(HJOMBGEIKCP func) { }

	// RVA: 0x6F09E40 Offset: 0x6F09E40 VA: 0x6F09E40
	private bool CompileMapLength(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0A020 Offset: 0x6F0A020 VA: 0x6F0A020
	private bool CompileRandomInt(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0A1D0 Offset: 0x6F0A1D0 VA: 0x6F0A1D0
	private bool CompileRandomFloat(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F087C8 Offset: 0x6F087C8 VA: 0x6F087C8
	private bool CompileNot(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0A380 Offset: 0x6F0A380 VA: 0x6F0A380
	private bool CompileMathUnary(HJOMBGEIKCP func, UGCBytecodeOp op, Func<int, long> resultTypeResolver, out int resultSlot) { }

	// RVA: 0x6F0A560 Offset: 0x6F0A560 VA: 0x6F0A560
	private bool CompileMathBinary(HJOMBGEIKCP func, UGCBytecodeOp op, Func<int, int, long> resultTypeResolver, out int resultSlot) { }

	// RVA: 0x6F0A770 Offset: 0x6F0A770 VA: 0x6F0A770
	private bool CompileMathTernary(HJOMBGEIKCP func, UGCBytecodeOp op, long resultType, out int resultSlot) { }

	// RVA: 0x6F0A97C Offset: 0x6F0A97C VA: 0x6F0A97C
	private bool CompileMathClamp(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F10BA0 Offset: 0x6F10BA0 VA: 0x6F10BA0
	private long GetUnaryNumericResultType(int slot) { }

	// RVA: 0x6F10C24 Offset: 0x6F10C24 VA: 0x6F10C24
	private long GetBinaryNumericResultType(int leftSlot, int rightSlot) { }

	// RVA: 0x6F10AD0 Offset: 0x6F10AD0 VA: 0x6F10AD0
	private long GetTernaryNumericResultType(int firstSlot, int secondSlot, int thirdSlot) { }

	// RVA: 0x6F0AFEC Offset: 0x6F0AFEC VA: 0x6F0AFEC
	private bool CompileNewVector2(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0B19C Offset: 0x6F0B19C VA: 0x6F0B19C
	private bool CompileNewVector3(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0BCD8 Offset: 0x6F0BCD8 VA: 0x6F0BCD8
	private bool CompileVector3Binary(HJOMBGEIKCP func, UGCBytecodeOp op, out int resultSlot) { }

	// RVA: 0x6F0BEA8 Offset: 0x6F0BEA8 VA: 0x6F0BEA8
	private bool CompileVector3Mul(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0C058 Offset: 0x6F0C058 VA: 0x6F0C058
	private bool CompileVector3Unary(HJOMBGEIKCP func, UGCBytecodeOp op, long resultType, out int resultSlot) { }

	// RVA: 0x6F0C250 Offset: 0x6F0C250 VA: 0x6F0C250
	private bool CompileVector3Field(HJOMBGEIKCP func, int fieldIndex, out int resultSlot) { }

	// RVA: 0x6F0B388 Offset: 0x6F0B388 VA: 0x6F0B388
	private bool CompileVector2Binary(HJOMBGEIKCP func, UGCBytecodeOp op, long resultType, out int resultSlot) { }

	// RVA: 0x6F0B560 Offset: 0x6F0B560 VA: 0x6F0B560
	private bool CompileVector2Scale(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0B710 Offset: 0x6F0B710 VA: 0x6F0B710
	private bool CompileVector2Unary(HJOMBGEIKCP func, UGCBytecodeOp op, long resultType, out int resultSlot) { }

	// RVA: 0x6F0B910 Offset: 0x6F0B910 VA: 0x6F0B910
	private bool CompileVector2Field(HJOMBGEIKCP func, int fieldIndex, out int resultSlot) { }

	// RVA: 0x6F0BB08 Offset: 0x6F0BB08 VA: 0x6F0BB08
	private bool CompileVector2SetField(HJOMBGEIKCP func, int fieldIndex, out int resultSlot) { }

	// RVA: 0x6F0C440 Offset: 0x6F0C440 VA: 0x6F0C440
	private bool CompileVector3SetField(HJOMBGEIKCP func, int fieldIndex, out int resultSlot) { }

	// RVA: 0x6F0C610 Offset: 0x6F0C610 VA: 0x6F0C610
	private bool CompileVector3BinaryResult(HJOMBGEIKCP func, UGCBytecodeOp op, long resultType, out int resultSlot) { }

	// RVA: 0x6F0C7E8 Offset: 0x6F0C7E8 VA: 0x6F0C7E8
	private bool CompileVector3Ternary(HJOMBGEIKCP func, UGCBytecodeOp op, out int resultSlot) { }

	// RVA: 0x6F0AB78 Offset: 0x6F0AB78 VA: 0x6F0AB78
	private bool CompileMathSqrt(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0ACF4 Offset: 0x6F0ACF4 VA: 0x6F0ACF4
	private bool CompileMathFloor(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0AE70 Offset: 0x6F0AE70 VA: 0x6F0AE70
	private bool CompileIntToFloat(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0C9EC Offset: 0x6F0C9EC VA: 0x6F0C9EC
	private bool CompileLookRotation(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0CB9C Offset: 0x6F0CB9C VA: 0x6F0CB9C
	private bool CompileQuaternionToEulerAngle(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F01ACC Offset: 0x6F01ACC VA: 0x6F01ACC
	private bool CompileQuaternionToAxisAngle(HJOMBGEIKCP func) { }

	// RVA: 0x6F0CD70 Offset: 0x6F0CD70 VA: 0x6F0CD70
	private bool CompileQuaternionFromVector3(HJOMBGEIKCP func, UGCBytecodeOp op, out int resultSlot) { }

	// RVA: 0x6F0CF60 Offset: 0x6F0CF60 VA: 0x6F0CF60
	private bool CompileAxisAngleToQuaternion(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F0D4EC Offset: 0x6F0D4EC VA: 0x6F0D4EC
	private bool CompileQuaternionUnary(HJOMBGEIKCP func, UGCBytecodeOp op, long resultType, out int resultSlot) { }

	// RVA: 0x6F0D110 Offset: 0x6F0D110 VA: 0x6F0D110
	private bool CompileQuaternionBinary(HJOMBGEIKCP func, UGCBytecodeOp op, long resultType, out int resultSlot) { }

	// RVA: 0x6F0D2E8 Offset: 0x6F0D2E8 VA: 0x6F0D2E8
	private bool CompileQuaternionTernary(HJOMBGEIKCP func, UGCBytecodeOp op, out int resultSlot) { }

	// RVA: 0x6F0D6E4 Offset: 0x6F0D6E4 VA: 0x6F0D6E4
	private bool CompileRotateVector(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F01638 Offset: 0x6F01638 VA: 0x6F01638
	private bool CompileMovePosition(HJOMBGEIKCP func) { }

	// RVA: 0x6F017B4 Offset: 0x6F017B4 VA: 0x6F017B4
	private bool CompileCreateEntityFromPrefab(HJOMBGEIKCP func) { }

	// RVA: 0x6F01984 Offset: 0x6F01984 VA: 0x6F01984
	private bool CompileRemoveEntity(HJOMBGEIKCP func) { }

	// RVA: 0x6F0D894 Offset: 0x6F0D894 VA: 0x6F0D894
	private bool CompileToString(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F014F0 Offset: 0x6F014F0 VA: 0x6F014F0
	private bool CompilePrintString(HJOMBGEIKCP func) { }

	// RVA: 0x6F08998 Offset: 0x6F08998 VA: 0x6F08998
	private bool CompileStrConcat(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F11228 Offset: 0x6F11228 VA: 0x6F11228
	private bool IsStringConcatNode(HJOMBGEIKCP func) { }

	// RVA: 0x6F113B8 Offset: 0x6F113B8 VA: 0x6F113B8
	private bool IsStringExpression(UGCVarValueDataV2 data) { }

	// RVA: 0x6F10F00 Offset: 0x6F10F00 VA: 0x6F10F00
	private bool HasStringConcatChild(HJOMBGEIKCP func) { }

	// RVA: 0x6F11014 Offset: 0x6F11014 VA: 0x6F11014
	private bool CompileStringConcatMany(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F11598 Offset: 0x6F11598 VA: 0x6F11598
	private bool CompileStringConcatParts(HJOMBGEIKCP func, List<int> parts) { }

	// RVA: 0x6F11854 Offset: 0x6F11854 VA: 0x6F11854
	private int CompileStringConcatSnapshot(int sourceSlot) { }

	// RVA: 0x6F082C0 Offset: 0x6F082C0 VA: 0x6F082C0
	private bool CompileArithmeticExpression(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F08570 Offset: 0x6F08570 VA: 0x6F08570
	private bool CompileCompareExpression(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F11A5C Offset: 0x6F11A5C VA: 0x6F11A5C
	private bool CompileShortCircuitOr(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F11D8C Offset: 0x6F11D8C VA: 0x6F11D8C
	private bool CompileShortCircuitAnd(HJOMBGEIKCP func, out int resultSlot) { }

	// RVA: 0x6F066B8 Offset: 0x6F066B8 VA: 0x6F066B8
	private bool CompileConstValue(UGCVarValueDataV2 valueData, out int resultSlot) { }

	// RVA: 0x6F123CC Offset: 0x6F123CC VA: 0x6F123CC
	private int AllocateConstSlot(UGCBytecodeConstValue constValue) { }

	// RVA: 0x6EFEE00 Offset: 0x6EFEE00 VA: 0x6EFEE00
	private bool WithLocalScope(Func<bool> compile) { }

	// RVA: 0x6EFDDC4 Offset: 0x6EFDDC4 VA: 0x6EFDDC4
	private bool AllocateLocal(string name, long typeID, out int slot) { }

	// RVA: 0x6F05294 Offset: 0x6F05294 VA: 0x6F05294
	private int AllocateSlot(long typeID, string name) { }

	// RVA: 0x6F05AEC Offset: 0x6F05AEC VA: 0x6F05AEC
	private int AllocateLoopCounter() { }

	// RVA: 0x6EFE484 Offset: 0x6EFE484 VA: 0x6EFE484
	private int get_CurrentPC() { }

	[IDTag(1)]
	// RVA: 0x6EFDB9C Offset: 0x6EFDB9C VA: 0x6EFDB9C
	private int Emit(UGCBytecodeOp code) { }

	// RVA: 0x6F04E78 Offset: 0x6F04E78 VA: 0x6F04E78
	private void EmitAssignSlot(int targetSlot, int sourceSlot) { }

	// RVA: 0x6F12B50 Offset: 0x6F12B50 VA: 0x6F12B50
	private static bool CanUseDirectMove(long targetTypeID, long sourceTypeID) { }

	// RVA: 0x6F05A44 Offset: 0x6F05A44 VA: 0x6F05A44
	private bool CompileExpressionForEffect(UGCVarValueDataV2 valueData) { }

	[IDTag(0)]
	// RVA: 0x6EFDF14 Offset: 0x6EFDF14 VA: 0x6EFDF14
	private int Emit(UGCBytecodeInstruction instruction) { }

	// RVA: 0x6F04B48 Offset: 0x6F04B48 VA: 0x6F04B48
	private int EmitNewList(int targetSlot, long listTypeID, int capacity = 0) { }

	// RVA: 0x6F05450 Offset: 0x6F05450 VA: 0x6F05450
	private void PatchJump(int instructionIndex, int targetPC) { }

	// RVA: 0x6F05B4C Offset: 0x6F05B4C VA: 0x6F05B4C
	private void PatchLoopJumps(UGCBytecodeCompiler.LoopPatch patch, int continuePC, int endPC) { }

	// RVA: 0x6F1254C Offset: 0x6F1254C VA: 0x6F1254C
	private bool TryCreateConst(UGCVarValueDataV2 data, out UGCBytecodeConstValue value) { }

	// RVA: 0x6F12BB8 Offset: 0x6F12BB8 VA: 0x6F12BB8
	private static bool IsConstLocStringArgs(List<UGCVarValueDataV2> values) { }

	// RVA: 0x6F068FC Offset: 0x6F068FC VA: 0x6F068FC
	private static bool IsNilLiteral(UGCVarValueDataV2 data) { }

	// RVA: 0x6EFDCC4 Offset: 0x6EFDCC4 VA: 0x6EFDCC4
	private bool IsSupportedSlotType(long typeID) { }

	// RVA: 0x6F05150 Offset: 0x6F05150 VA: 0x6F05150
	private static bool IsNumericSlotType(long typeID) { }

	// RVA: 0x6F06D98 Offset: 0x6F06D98 VA: 0x6F06D98
	private bool CanReadNumericSlot(int slot) { }

	// RVA: 0x6F120BC Offset: 0x6F120BC VA: 0x6F120BC
	private bool CanCompareNumericSlot(int slot) { }

	// RVA: 0x6F10A60 Offset: 0x6F10A60 VA: 0x6F10A60
	private bool CanReadBoolSlot(int slot) { }

	// RVA: 0x6F10D80 Offset: 0x6F10D80 VA: 0x6F10D80
	private bool CanReadVector2Slot(int slot) { }

	// RVA: 0x6F10D0C Offset: 0x6F10D0C VA: 0x6F10D0C
	private bool CanReadVector3Slot(int slot) { }

	// RVA: 0x6F10E00 Offset: 0x6F10E00 VA: 0x6F10E00
	private bool CanReadQuaternionSlot(int slot) { }

	// RVA: 0x6F10E74 Offset: 0x6F10E74 VA: 0x6F10E74
	private bool CanReadStringLikeSlot(int slot) { }

	// RVA: 0x6F119A0 Offset: 0x6F119A0 VA: 0x6F119A0
	private bool CanCompileStringConcatSlot(int slot) { }

	// RVA: 0x6F1050C Offset: 0x6F1050C VA: 0x6F1050C
	private bool CanReadListSlot(int slot) { }

	// RVA: 0x6F10874 Offset: 0x6F10874 VA: 0x6F10874
	private bool CanReadMapSlot(int slot) { }

	// RVA: 0x6F04DF0 Offset: 0x6F04DF0 VA: 0x6F04DF0
	private bool CanAssignSlotType(long targetTypeID, int sourceSlot) { }

	// RVA: 0x6F0F92C Offset: 0x6F0F92C VA: 0x6F0F92C
	private bool CanAssignType(long targetTypeID, long sourceTypeID) { }

	// RVA: 0x6F049C8 Offset: 0x6F049C8 VA: 0x6F049C8
	private bool IsListSlotType(long typeID) { }

	// RVA: 0x6F0614C Offset: 0x6F0614C VA: 0x6F0614C
	private bool IsMapSlotType(long typeID) { }

	// RVA: 0x6F0629C Offset: 0x6F0629C VA: 0x6F0629C
	private long GetListElementSlotType(long listTypeID) { }

	// RVA: 0x6F1058C Offset: 0x6F1058C VA: 0x6F1058C
	private DCJIINBALOC GetListElementTypeFromSlot(int slot) { }

	// RVA: 0x6F10644 Offset: 0x6F10644 VA: 0x6F10644
	private long GetListSlotTypeForElement(DCJIINBALOC elementType) { }

	// RVA: 0x6F06B34 Offset: 0x6F06B34 VA: 0x6F06B34
	private bool TrySpecializeListSlot(int slot, long targetListTypeID) { }

	// RVA: 0x6F04D54 Offset: 0x6F04D54 VA: 0x6F04D54
	private bool TrySpecializeListAssignment(int valueSlot, long targetTypeID) { }

	// RVA: 0x6F108F4 Offset: 0x6F108F4 VA: 0x6F108F4
	private void RememberMapSetValueType(int mapSlot, int valueSlot) { }

	// RVA: 0x6F106C8 Offset: 0x6F106C8 VA: 0x6F106C8
	private long MergeMapValueType(long currentType, long nextType) { }

	// RVA: 0x6F103A4 Offset: 0x6F103A4 VA: 0x6F103A4
	private DCJIINBALOC GetListElementType(long listTypeID) { }

	// RVA: 0x6F12F3C Offset: 0x6F12F3C VA: 0x6F12F3C
	private DCJIINBALOC GetListElementTypeFromName(string typeName) { }

	// RVA: 0x6F0490C Offset: 0x6F0490C VA: 0x6F0490C
	private static bool IsEmptyListLiteral(UGCVarValueDataV2 valueData) { }

	// RVA: 0x6F0EE30 Offset: 0x6F0EE30 VA: 0x6F0EE30
	private long NormalizeReturnSlotType(long typeID) { }

	// RVA: 0x6F070A4 Offset: 0x6F070A4 VA: 0x6F070A4
	private bool TryResolvePropertyReturnType(string graphID, string propertyID, long returnType, out long resultType) { }

	// RVA: 0x6F13458 Offset: 0x6F13458 VA: 0x6F13458
	private static bool IsGeneratedRuntimeTypeID(long typeID) { }

	// RVA: 0x6F12CFC Offset: 0x6F12CFC VA: 0x6F12CFC
	private static bool IsListTypeName(string typeName) { }

	// RVA: 0x6F12E1C Offset: 0x6F12E1C VA: 0x6F12E1C
	private static bool IsMapTypeName(string typeName) { }

	// RVA: 0x6F10284 Offset: 0x6F10284 VA: 0x6F10284
	private bool IsEntitySlotType(long typeID) { }

	// RVA: 0x6EFED14 Offset: 0x6EFED14 VA: 0x6EFED14
	private static int GetCodeBlockArgCount(HJOMBGEIKCP target) { }

	// RVA: 0x6F051C8 Offset: 0x6F051C8 VA: 0x6F051C8
	private long GetArithmeticResultType(int leftSlot, int rightSlot) { }

	// RVA: 0x6F05080 Offset: 0x6F05080 VA: 0x6F05080
	private long GetSlotType(int slot) { }

	// RVA: 0x6F12328 Offset: 0x6F12328 VA: 0x6F12328
	private static UGCBytecodeConstValue CreateBoolConst(bool value) { }

	// RVA: 0x6F04760 Offset: 0x6F04760 VA: 0x6F04760
	private static bool TryGetConstString(UGCVarValueDataV2 data, out string value) { }

	// RVA: 0x6F04FC0 Offset: 0x6F04FC0 VA: 0x6F04FC0
	private static bool TryGetConstInt(UGCVarValueDataV2 data, out int value) { }

	// RVA: 0x6F04848 Offset: 0x6F04848 VA: 0x6F04848
	private static bool TryGetConstInt64(UGCVarValueDataV2 data, out long value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 38278
{

	// Fields
	public static readonly UGCBytecodeCompiler.Builder.<>c <>9; // 0x0
	public static Func<int, long> <>9__48_0; // 0x8
	public static Func<int, long> <>9__48_1; // 0x10
	public static Func<int, long> <>9__48_2; // 0x18
	public static Func<int, long> <>9__48_3; // 0x20
	public static Func<int, long> <>9__48_4; // 0x28
	public static Func<int, long> <>9__48_5; // 0x30
	public static Func<int, long> <>9__48_6; // 0x38
	public static Func<int, long> <>9__48_7; // 0x40
	public static Func<int, int, long> <>9__48_8; // 0x48
	public static Func<int, int, long> <>9__48_9; // 0x50
	public static Func<int, int, long> <>9__48_10; // 0x58

	// Methods

	// RVA: 0x6F3ED0C Offset: 0x6F3ED0C VA: 0x6F3ED0C
	private static void .cctor() { }

	// RVA: 0x6F3ED70 Offset: 0x6F3ED70 VA: 0x6F3ED70
	public void .ctor() { }

	// RVA: 0x6F3ED78 Offset: 0x6F3ED78 VA: 0x6F3ED78
	internal long <CompileFunctionExpression>b__48_0(int slot) { }

	// RVA: 0x6F3ED80 Offset: 0x6F3ED80 VA: 0x6F3ED80
	internal long <CompileFunctionExpression>b__48_1(int slot) { }

	// RVA: 0x6F3ED88 Offset: 0x6F3ED88 VA: 0x6F3ED88
	internal long <CompileFunctionExpression>b__48_2(int slot) { }

	// RVA: 0x6F3ED90 Offset: 0x6F3ED90 VA: 0x6F3ED90
	internal long <CompileFunctionExpression>b__48_3(int slot) { }

	// RVA: 0x6F3ED98 Offset: 0x6F3ED98 VA: 0x6F3ED98
	internal long <CompileFunctionExpression>b__48_4(int slot) { }

	// RVA: 0x6F3EDA0 Offset: 0x6F3EDA0 VA: 0x6F3EDA0
	internal long <CompileFunctionExpression>b__48_5(int slot) { }

	// RVA: 0x6F3EDA8 Offset: 0x6F3EDA8 VA: 0x6F3EDA8
	internal long <CompileFunctionExpression>b__48_6(int slot) { }

	// RVA: 0x6F3EDB0 Offset: 0x6F3EDB0 VA: 0x6F3EDB0
	internal long <CompileFunctionExpression>b__48_7(int slot) { }

	// RVA: 0x6F3EDB8 Offset: 0x6F3EDB8 VA: 0x6F3EDB8
	internal long <CompileFunctionExpression>b__48_8(int left, int right) { }

	// RVA: 0x6F3EDC0 Offset: 0x6F3EDC0 VA: 0x6F3EDC0
	internal long <CompileFunctionExpression>b__48_9(int left, int right) { }

	// RVA: 0x6F3EDC8 Offset: 0x6F3EDC8 VA: 0x6F3EDC8
	internal long <CompileFunctionExpression>b__48_10(int left, int right) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class JANIKGBAEME // TypeDefIndex: 38279
{

	// Fields
	public UGCBytecodeCompiler.Builder GNOIJAKDDPN; // 0x10
	public HJOMBGEIKCP CCPIDIPIAJB; // 0x18
	public int LAPJCIPFDFI; // 0x20

	// Methods

	// RVA: 0x6F3EDD0 Offset: 0x6F3EDD0 VA: 0x6F3EDD0
	public void .ctor() { }

	// RVA: 0x6F3EDD8 Offset: 0x6F3EDD8 VA: 0x6F3EDD8
	internal bool BLCKGEAJHDE() { }

	// RVA: 0x6F3EE10 Offset: 0x6F3EE10 VA: 0x6F3EE10
	internal bool BNKKKPLJNLG() { }

	// RVA: 0x6F3EE38 Offset: 0x6F3EE38 VA: 0x6F3EE38
	internal bool LGPAMKKFJPD() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class AMGFACDOBOJ // TypeDefIndex: 38280
{

	// Fields
	public UGCBytecodeCompiler.Builder GNOIJAKDDPN; // 0x10
	public HJOMBGEIKCP CCPIDIPIAJB; // 0x18
	public int LAPJCIPFDFI; // 0x20
	public int CDMGFBPGJBE; // 0x24
	public Func<bool> GCHMCODJFBE; // 0x28

	// Methods

	// RVA: 0x6F3EE60 Offset: 0x6F3EE60 VA: 0x6F3EE60
	public void .ctor() { }

	// RVA: 0x6F3EE68 Offset: 0x6F3EE68 VA: 0x6F3EE68
	internal bool KFPDGAIALLF() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 38281
{

	// Fields
	public UGCBytecodeCompiler.Builder <>4__this; // 0x10
	public HJOMBGEIKCP target; // 0x18
	public int depth; // 0x20

	// Methods

	// RVA: 0x6F3EEE8 Offset: 0x6F3EEE8 VA: 0x6F3EEE8
	public void .ctor() { }

	// RVA: 0x6F3EEF0 Offset: 0x6F3EEF0 VA: 0x6F3EEF0
	internal bool <CompileForIndex>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class EHNMELMHFMN // TypeDefIndex: 38282
{

	// Fields
	public UGCBytecodeCompiler.Builder GNOIJAKDDPN; // 0x10
	public HJOMBGEIKCP CCPIDIPIAJB; // 0x18
	public int LAPJCIPFDFI; // 0x20

	// Methods

	// RVA: 0x6F3EF28 Offset: 0x6F3EF28 VA: 0x6F3EF28
	public void .ctor() { }

	// RVA: 0x6F3EF30 Offset: 0x6F3EF30 VA: 0x6F3EF30
	internal bool JJGFMFIIPJE() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class KILBGJNAAMM // TypeDefIndex: 38283
{

	// Fields
	public UGCBytecodeCompiler.Builder GNOIJAKDDPN; // 0x10
	public HJOMBGEIKCP CCPIDIPIAJB; // 0x18
	public int LAPJCIPFDFI; // 0x20

	// Methods

	// RVA: 0x6F3EF68 Offset: 0x6F3EF68 VA: 0x6F3EF68
	public void .ctor() { }

	// RVA: 0x6F3EF70 Offset: 0x6F3EF70 VA: 0x6F3EF70
	internal bool KFGIIIPEHDM() { }
}
