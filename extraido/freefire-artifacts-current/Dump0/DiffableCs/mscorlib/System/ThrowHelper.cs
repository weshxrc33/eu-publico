// Dll : mscorlib.dll
// Namespace: System
[StackTraceHidden]
internal static class ThrowHelper // TypeDefIndex: 40111
{

	// Methods

	// RVA: 0x8B7AC68 Offset: 0x8B7AC68 VA: 0x8B7AC68
	internal static void ThrowArgumentNullException(ExceptionArgument argument) { }

	// RVA: 0x8B937DC Offset: 0x8B937DC VA: 0x8B937DC
	private static Exception CreateArgumentNullException(ExceptionArgument argument) { }

	// RVA: 0x8B93880 Offset: 0x8B93880 VA: 0x8B93880
	internal static void ThrowArrayTypeMismatchException() { }

	// RVA: 0x8B938AC Offset: 0x8B938AC VA: 0x8B938AC
	private static Exception CreateArrayTypeMismatchException() { }

	// RVA: 0x8B93904 Offset: 0x8B93904 VA: 0x8B93904
	internal static void ThrowArgumentException_DestinationTooShort() { }

	// RVA: 0x8B93930 Offset: 0x8B93930 VA: 0x8B93930
	private static Exception CreateArgumentException_DestinationTooShort() { }

	// RVA: 0x8B939A8 Offset: 0x8B939A8 VA: 0x8B939A8
	internal static void ThrowIndexOutOfRangeException() { }

	// RVA: 0x8B939D4 Offset: 0x8B939D4 VA: 0x8B939D4
	private static Exception CreateIndexOutOfRangeException() { }

	// RVA: 0x8B93A2C Offset: 0x8B93A2C VA: 0x8B93A2C
	internal static void ThrowArgumentOutOfRangeException() { }

	// RVA: 0x8B93A58 Offset: 0x8B93A58 VA: 0x8B93A58
	private static Exception CreateArgumentOutOfRangeException() { }

	// RVA: 0x8B93AB0 Offset: 0x8B93AB0 VA: 0x8B93AB0
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument) { }

	// RVA: 0x8B93ADC Offset: 0x8B93ADC VA: 0x8B93ADC
	private static Exception CreateArgumentOutOfRangeException(ExceptionArgument argument) { }

	// RVA: 0x8B93B80 Offset: 0x8B93B80 VA: 0x8B93B80
	internal static void ThrowNotSupportedException() { }

	// RVA: 0x8B93BAC Offset: 0x8B93BAC VA: 0x8B93BAC
	private static Exception CreateThrowNotSupportedException() { }

	// RVA: 0x8B93C04 Offset: 0x8B93C04 VA: 0x8B93C04
	internal static void ThrowWrongKeyTypeArgumentException(object key, Type targetType) { }

	// RVA: 0x8B93CE0 Offset: 0x8B93CE0 VA: 0x8B93CE0
	internal static void ThrowWrongValueTypeArgumentException(object value, Type targetType) { }

	// RVA: 0x8B93DBC Offset: 0x8B93DBC VA: 0x8B93DBC
	internal static void ThrowArgumentException(ExceptionResource resource) { }

	// RVA: 0x8B940A8 Offset: 0x8B940A8 VA: 0x8B940A8
	internal static void ThrowArgumentException(ExceptionResource resource, ExceptionArgument argument) { }

	// RVA: 0x8B942A4 Offset: 0x8B942A4 VA: 0x8B942A4
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument, ExceptionResource resource) { }

	// RVA: 0x8B9434C Offset: 0x8B9434C VA: 0x8B9434C
	internal static void ThrowInvalidOperationException(ExceptionResource resource) { }

	// RVA: 0x8B943A0 Offset: 0x8B943A0 VA: 0x8B943A0
	internal static void ThrowSerializationException(ExceptionResource resource) { }

	// RVA: 0x8B943F4 Offset: 0x8B943F4 VA: 0x8B943F4
	internal static void ThrowNotSupportedException(ExceptionResource resource) { }

	// RVA: 0x8B94448 Offset: 0x8B94448 VA: 0x8B94448
	internal static void ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion() { }

	// RVA: 0x8B9449C Offset: 0x8B9449C VA: 0x8B9449C
	internal static void ThrowInvalidOperationException_InvalidOperation_EnumOpCantHappen() { }

	// RVA: 0x8B944F0 Offset: 0x8B944F0 VA: 0x8B944F0
	internal static void ThrowInvalidOperationException_InvalidOperation_EnumNotStarted() { }

	// RVA: 0x8B94544 Offset: 0x8B94544 VA: 0x8B94544
	internal static void ThrowInvalidOperationException_InvalidOperation_EnumEnded() { }

	// RVA: 0x8B94598 Offset: 0x8B94598 VA: 0x8B94598
	internal static void ThrowInvalidOperationException_InvalidOperation_NoValue() { }

	// RVA: 0x8B945EC Offset: 0x8B945EC VA: 0x8B945EC
	private static ArgumentOutOfRangeException GetArgumentOutOfRangeException(ExceptionArgument argument, string resource) { }

	// RVA: 0x8B9466C Offset: 0x8B9466C VA: 0x8B9466C
	internal static void ThrowArgumentOutOfRange_IndexException() { }

	// RVA: 0x8B946AC Offset: 0x8B946AC VA: 0x8B946AC
	internal static void ThrowIndexArgumentOutOfRange_NeedNonNegNumException() { }

	// RVA: 0x8B946EC Offset: 0x8B946EC VA: 0x8B946EC
	internal static void ThrowArgumentException_Argument_InvalidArrayType() { }

	// RVA: 0x8B94740 Offset: 0x8B94740 VA: 0x8B94740
	private static ArgumentException GetAddingDuplicateWithKeyArgumentException(object key) { }

	// RVA: 0x8B947D0 Offset: 0x8B947D0 VA: 0x8B947D0
	internal static void ThrowAddingDuplicateWithKeyArgumentException(object key) { }

	// RVA: 0x8B947FC Offset: 0x8B947FC VA: 0x8B947FC
	private static KeyNotFoundException GetKeyNotFoundException(object key) { }

	// RVA: 0x8B94874 Offset: 0x8B94874 VA: 0x8B94874
	internal static void ThrowKeyNotFoundException(object key) { }

	// RVA: 0x8B94880 Offset: 0x8B94880 VA: 0x8B94880
	internal static void ThrowInvalidTypeWithPointersNotSupported(Type targetType) { }

	// RVA: 0x8B948E4 Offset: 0x8B948E4 VA: 0x8B948E4
	internal static void ThrowInvalidOperationException_ConcurrentOperationsNotSupported() { }

	// RVA: 0x8B9491C Offset: 0x8B9491C VA: 0x8B9491C
	internal static InvalidOperationException GetInvalidOperationException(string str) { }

	// RVA: 0x8B94984 Offset: 0x8B94984 VA: 0x8B94984
	internal static void ThrowArraySegmentCtorValidationFailedExceptions(Array array, int offset, int count) { }

	// RVA: 0x8B949B0 Offset: 0x8B949B0 VA: 0x8B949B0
	private static Exception GetArraySegmentCtorValidationFailedException(Array array, int offset, int count) { }

	// RVA: 0x8B94D14 Offset: 0x8B94D14 VA: 0x8B94D14
	private static ArgumentException GetArgumentException(ExceptionResource resource) { }

	// RVA: 0x8B94BD8 Offset: 0x8B94BD8 VA: 0x8B94BD8
	private static ArgumentNullException GetArgumentNullException(ExceptionArgument argument) { }

	// RVA: -1 Offset: -1
	internal static void IfNullAndNullsAreIllegalThenThrow<T>(object value, ExceptionArgument argName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BB7BC Offset: 0x79BB7BC VA: 0x79BB7BC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ArraySegment<byte>>
	|
	|-RVA: 0x79BB7D0 Offset: 0x79BB7D0 VA: 0x79BB7D0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<IntervalTree.Entry<object>>
	|
	|-RVA: 0x79BB7E4 Offset: 0x79BB7E4 VA: 0x79BB7E4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<Bounds, object>>
	|
	|-RVA: 0x79BB7F8 Offset: 0x79BB7F8 VA: 0x79BB7F8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<byte, uint>>
	|
	|-RVA: 0x79BB80C Offset: 0x79BB80C VA: 0x79BB80C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<HMGPJFPFGNN, object>>
	|
	|-RVA: 0x79BB820 Offset: 0x79BB820 VA: 0x79BB820
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<int, bool>>
	|
	|-RVA: 0x79BB834 Offset: 0x79BB834 VA: 0x79BB834
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<int, short>>
	|
	|-RVA: 0x79BB848 Offset: 0x79BB848 VA: 0x79BB848
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<int, int>>
	|
	|-RVA: 0x79BB85C Offset: 0x79BB85C VA: 0x79BB85C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<int, object>>
	|
	|-RVA: 0x79BB870 Offset: 0x79BB870 VA: 0x79BB870
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<int, uint>>
	|
	|-RVA: 0x79BB884 Offset: 0x79BB884 VA: 0x79BB884
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<long, object>>
	|
	|-RVA: 0x79BB898 Offset: 0x79BB898 VA: 0x79BB898
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<object, bool>>
	|
	|-RVA: 0x79BB8AC Offset: 0x79BB8AC VA: 0x79BB8AC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<object, int>>
	|
	|-RVA: 0x79BB8C0 Offset: 0x79BB8C0 VA: 0x79BB8C0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<object, long>>
	|
	|-RVA: 0x79BB8D4 Offset: 0x79BB8D4 VA: 0x79BB8D4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<object, object>>
	|
	|-RVA: 0x79BB8E8 Offset: 0x79BB8E8 VA: 0x79BB8E8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<object, uint>>
	|
	|-RVA: 0x79BB8FC Offset: 0x79BB8FC VA: 0x79BB8FC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<ResourceID, object>>
	|
	|-RVA: 0x79BB910 Offset: 0x79BB910 VA: 0x79BB910
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<float, object>>
	|
	|-RVA: 0x79BB924 Offset: 0x79BB924 VA: 0x79BB924
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<uint, bool>>
	|
	|-RVA: 0x79BB938 Offset: 0x79BB938 VA: 0x79BB938
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<uint, int>>
	|
	|-RVA: 0x79BB94C Offset: 0x79BB94C VA: 0x79BB94C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<uint, object>>
	|
	|-RVA: 0x79BB960 Offset: 0x79BB960 VA: 0x79BB960
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<uint, uint>>
	|
	|-RVA: 0x79BB974 Offset: 0x79BB974 VA: 0x79BB974
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<Vector3, float>>
	|
	|-RVA: 0x79BB988 Offset: 0x79BB988 VA: 0x79BB988
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Nullable<bool>>
	|
	|-RVA: 0x79BB98C Offset: 0x79BB98C VA: 0x79BB98C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Nullable<Vector3>>
	|
	|-RVA: 0x79BB990 Offset: 0x79BB990 VA: 0x79BB990
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ValueTuple<object, object, float>>
	|
	|-RVA: 0x79BB9A4 Offset: 0x79BB9A4 VA: 0x79BB9A4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<AnimatorClipInfo>
	|
	|-RVA: 0x79BB9B8 Offset: 0x79BB9B8 VA: 0x79BB9B8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<AnimatorClipInfoEx>
	|
	|-RVA: 0x79BB9CC Offset: 0x79BB9CC VA: 0x79BB9CC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ArrayMetadata>
	|
	|-RVA: 0x79BB9E0 Offset: 0x79BB9E0 VA: 0x79BB9E0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ArrayMetadata>
	|
	|-RVA: 0x79BB9F4 Offset: 0x79BB9F4 VA: 0x79BB9F4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<BoneWeight>
	|
	|-RVA: 0x79BBA08 Offset: 0x79BBA08 VA: 0x79BBA08
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<bool>
	|
	|-RVA: 0x79BBA1C Offset: 0x79BBA1C VA: 0x79BBA1C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Bounds>
	|
	|-RVA: 0x79BBA30 Offset: 0x79BBA30 VA: 0x79BBA30
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<byte>
	|
	|-RVA: 0x79BBA44 Offset: 0x79BBA44 VA: 0x79BBA44
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<char>
	|
	|-RVA: 0x79BBA58 Offset: 0x79BBA58 VA: 0x79BBA58
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Color>
	|
	|-RVA: 0x79BBA6C Offset: 0x79BBA6C VA: 0x79BBA6C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Color32>
	|
	|-RVA: 0x79BBA80 Offset: 0x79BBA80 VA: 0x79BBA80
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<CombineInstance>
	|
	|-RVA: 0x79BBA94 Offset: 0x79BBA94 VA: 0x79BBA94
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ConstraintSource>
	|
	|-RVA: 0x79BBAA8 Offset: 0x79BBAA8 VA: 0x79BBAA8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<double>
	|
	|-RVA: 0x79BBABC Offset: 0x79BBABC VA: 0x79BBABC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<EntityInfo>
	|
	|-RVA: 0x79BBAD0 Offset: 0x79BBAD0 VA: 0x79BBAD0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<FCoroutine>
	|
	|-RVA: 0x79BBAE4 Offset: 0x79BBAE4 VA: 0x79BBAE4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Frame>
	|
	|-RVA: 0x79BBAF8 Offset: 0x79BBAF8 VA: 0x79BBAF8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<GCHandle>
	|
	|-RVA: 0x79BBB0C Offset: 0x79BBB0C VA: 0x79BBB0C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<HMGPJFPFGNN>
	|
	|-RVA: 0x79BBB20 Offset: 0x79BBB20 VA: 0x79BBB20
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<short>
	|
	|-RVA: 0x79BBB34 Offset: 0x79BBB34 VA: 0x79BBB34
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<int>
	|
	|-RVA: 0x79BBB48 Offset: 0x79BBB48 VA: 0x79BBB48
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Int32Enum>
	|
	|-RVA: 0x79BBB5C Offset: 0x79BBB5C VA: 0x79BBB5C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<long>
	|
	|-RVA: 0x79BBB70 Offset: 0x79BBB70 VA: 0x79BBB70
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<IntPtr>
	|
	|-RVA: 0x79BBB84 Offset: 0x79BBB84 VA: 0x79BBB84
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<IntervalNode>
	|
	|-RVA: 0x79BBB98 Offset: 0x79BBB98 VA: 0x79BBB98
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<IntervalTreeNode>
	|
	|-RVA: 0x79BBBAC Offset: 0x79BBBAC VA: 0x79BBBAC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Matrix4x4>
	|
	|-RVA: 0x79BBBC0 Offset: 0x79BBBC0 VA: 0x79BBBC0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<object>
	|
	|-RVA: 0x79BBBC4 Offset: 0x79BBBC4 VA: 0x79BBBC4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ObjectMetadata>
	|
	|-RVA: 0x79BBBD8 Offset: 0x79BBBD8 VA: 0x79BBBD8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ObjectMetadata>
	|
	|-RVA: 0x79BBBEC Offset: 0x79BBBEC VA: 0x79BBBEC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Playable>
	|
	|-RVA: 0x79BBC00 Offset: 0x79BBC00 VA: 0x79BBC00
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<PlayableBinding>
	|
	|-RVA: 0x79BBC14 Offset: 0x79BBC14 VA: 0x79BBC14
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<PropertyMetadata>
	|
	|-RVA: 0x79BBC28 Offset: 0x79BBC28 VA: 0x79BBC28
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<PropertyMetadata>
	|
	|-RVA: 0x79BBC3C Offset: 0x79BBC3C VA: 0x79BBC3C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Quaternion>
	|
	|-RVA: 0x79BBC50 Offset: 0x79BBC50 VA: 0x79BBC50
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<RaycastHit>
	|
	|-RVA: 0x79BBC64 Offset: 0x79BBC64 VA: 0x79BBC64
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<RaycastHit2D>
	|
	|-RVA: 0x79BBC78 Offset: 0x79BBC78 VA: 0x79BBC78
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Rect>
	|
	|-RVA: 0x79BBC8C Offset: 0x79BBC8C VA: 0x79BBC8C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<RenderInstancedDataLayout>
	|
	|-RVA: 0x79BBCA0 Offset: 0x79BBCA0 VA: 0x79BBCA0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ResourceID>
	|
	|-RVA: 0x79BBCB4 Offset: 0x79BBCB4 VA: 0x79BBCB4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ResourceLocator>
	|
	|-RVA: 0x79BBCC8 Offset: 0x79BBCC8 VA: 0x79BBCC8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<sbyte>
	|
	|-RVA: 0x79BBCDC Offset: 0x79BBCDC VA: 0x79BBCDC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Scene>
	|
	|-RVA: 0x79BBCF0 Offset: 0x79BBCF0 VA: 0x79BBCF0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<float>
	|
	|-RVA: 0x79BBD04 Offset: 0x79BBD04 VA: 0x79BBD04
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<SphericalHarmonicsL2>
	|
	|-RVA: 0x79BBD18 Offset: 0x79BBD18 VA: 0x79BBD18
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<SubMeshDescriptor>
	|
	|-RVA: 0x79BBD2C Offset: 0x79BBD2C VA: 0x79BBD2C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UGCBytecodeInstruction>
	|
	|-RVA: 0x79BBD40 Offset: 0x79BBD40 VA: 0x79BBD40
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UIVertex>
	|
	|-RVA: 0x79BBD54 Offset: 0x79BBD54 VA: 0x79BBD54
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UInt128>
	|
	|-RVA: 0x79BBD68 Offset: 0x79BBD68 VA: 0x79BBD68
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ushort>
	|
	|-RVA: 0x79BBD7C Offset: 0x79BBD7C VA: 0x79BBD7C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<uint>
	|
	|-RVA: 0x79BBD90 Offset: 0x79BBD90 VA: 0x79BBD90
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UInt32Enum>
	|
	|-RVA: 0x79BBDA4 Offset: 0x79BBDA4 VA: 0x79BBDA4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ulong>
	|
	|-RVA: 0x79BBDB8 Offset: 0x79BBDB8 VA: 0x79BBDB8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Vector2>
	|
	|-RVA: 0x79BBDCC Offset: 0x79BBDCC VA: 0x79BBDCC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Vector2Int>
	|
	|-RVA: 0x79BBDE0 Offset: 0x79BBDE0 VA: 0x79BBDE0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Vector3>
	|
	|-RVA: 0x79BBDF4 Offset: 0x79BBDF4 VA: 0x79BBDF4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Vector4>
	|
	|-RVA: 0x79BBE08 Offset: 0x79BBE08 VA: 0x79BBE08
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<VertexAttributeDescriptor>
	|
	|-RVA: 0x79BBE1C Offset: 0x79BBE1C VA: 0x79BBE1C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<__Il2CppFullySharedGenericType>
	|
	|-RVA: 0x79BBF0C Offset: 0x79BBF0C VA: 0x79BBF0C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<AFDNBPBJHOH.GEIKFMLBKKG>
	|
	|-RVA: 0x79BBF20 Offset: 0x79BBF20 VA: 0x79BBF20
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<AdminAbuseChatHistoryFeed.RenderedRow>
	|
	|-RVA: 0x79BBF34 Offset: 0x79BBF34 VA: 0x79BBF34
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<AdminAbuseChatHistoryFeed.StableKey>
	|
	|-RVA: 0x79BBF48 Offset: 0x79BBF48 VA: 0x79BBF48
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<AnimationOutputWeightProcessor.WeightInfo>
	|
	|-RVA: 0x79BBF5C Offset: 0x79BBF5C VA: 0x79BBF5C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<BeforeRenderHelper.OrderBlock>
	|
	|-RVA: 0x79BBF70 Offset: 0x79BBF70 VA: 0x79BBF70
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<EIMAALJNGEE.OGFAFDHKNNM>
	|
	|-RVA: 0x79BBF84 Offset: 0x79BBF84 VA: 0x79BBF84
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<GrassSystem.GrassBufferInfo>
	|
	|-RVA: 0x79BBF98 Offset: 0x79BBF98 VA: 0x79BBF98
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<GrassSystem.GrassInstSimInfo>
	|
	|-RVA: 0x79BBFAC Offset: 0x79BBFAC VA: 0x79BBFAC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<HGLGCJPLLHH.MJDOPGJPFFE>
	|
	|-RVA: 0x79BBFC0 Offset: 0x79BBFC0 VA: 0x79BBFC0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<IngameQuickChatV2Manager.PendingMarkVoiceData>
	|
	|-RVA: 0x79BBFD4 Offset: 0x79BBFD4 VA: 0x79BBFD4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<LightmapStorage.RendererInfo>
	|
	|-RVA: 0x79BBFE8 Offset: 0x79BBFE8 VA: 0x79BBFE8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ParticleSystem.MinMaxCurve>
	|
	|-RVA: 0x79BBFFC Offset: 0x79BBFFC VA: 0x79BBFFC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ParticleSystem.Particle>
	|
	|-RVA: 0x79BC010 Offset: 0x79BC010 VA: 0x79BC010
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Player.MHCOMBHKKMK>
	|
	|-RVA: 0x79BC024 Offset: 0x79BC024 VA: 0x79BC024
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<PlayerAudioComponent.LACMABJNPLK>
	|
	|-RVA: 0x79BC038 Offset: 0x79BC038 VA: 0x79BC038
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<RegexCharClass.SingleRange>
	|
	|-RVA: 0x79BC04C Offset: 0x79BC04C VA: 0x79BC04C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<TimeNotificationBehaviour.NotificationEntry>
	|
	|-RVA: 0x79BC060 Offset: 0x79BC060 VA: 0x79BC060
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UGCAssetProviderStore.IndexFileCandidate>
	|
	|-RVA: 0x79BC074 Offset: 0x79BC074 VA: 0x79BC074
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>
	|
	|-RVA: 0x79BC088 Offset: 0x79BC088 VA: 0x79BC088
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UIAnniversary10CollectionRingProgressHelper.MaskWindow>
	|
	|-RVA: 0x79BC09C Offset: 0x79BC09C VA: 0x79BC09C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UIInGameScene.ItemMarkOverlapEntry>
	|
	|-RVA: 0x79BC0B0 Offset: 0x79BC0B0 VA: 0x79BC0B0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UIModelAdminAbuse.PlayerStateBuff>
	|
	|-RVA: 0x79BC0C4 Offset: 0x79BC0C4 VA: 0x79BC0C4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UINIP26SYSStarBoardController.BoardSound>
	|
	|-RVA: 0x79BC0D8 Offset: 0x79BC0D8 VA: 0x79BC0D8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UIPanel.NativeDrawCallRange>
	|
	|-RVA: 0x79BC0EC Offset: 0x79BC0EC VA: 0x79BC0EC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UnitySynchronizationContext.WorkRequest>
	*/

	// RVA: 0x8B94114 Offset: 0x8B94114 VA: 0x8B94114
	internal static string GetArgumentName(ExceptionArgument argument) { }

	// RVA: 0x8B94C50 Offset: 0x8B94C50 VA: 0x8B94C50
	private static ArgumentOutOfRangeException GetArgumentOutOfRangeException(ExceptionArgument argument, ExceptionResource resource) { }

	// RVA: 0x8B94DB8 Offset: 0x8B94DB8 VA: 0x8B94DB8
	internal static void ThrowStartIndexArgumentOutOfRange_ArgumentOutOfRange_Index() { }

	// RVA: 0x8B94DEC Offset: 0x8B94DEC VA: 0x8B94DEC
	internal static void ThrowCountArgumentOutOfRange_ArgumentOutOfRange_Count() { }

	// RVA: 0x8B93E10 Offset: 0x8B93E10 VA: 0x8B93E10
	internal static string GetResourceName(ExceptionResource resource) { }
}
