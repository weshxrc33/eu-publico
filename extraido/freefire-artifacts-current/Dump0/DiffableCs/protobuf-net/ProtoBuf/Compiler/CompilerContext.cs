// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Compiler
internal sealed class CompilerContext // TypeDefIndex: 43565
{

	// Fields
	private readonly DynamicMethod method; // 0x10
	private static int next; // 0x0
	private readonly bool isStatic; // 0x18
	private readonly RuntimeTypeModel.SerializerPair[] methodPairs; // 0x20
	private readonly bool isWriter; // 0x28
	private readonly bool nonPublic; // 0x29
	private readonly Local inputValue; // 0x30
	private readonly string assemblyName; // 0x38
	private readonly ILGenerator il; // 0x40
	private MutableList locals; // 0x48
	private int nextLabel; // 0x50
	private BasicList knownTrustedAssemblies; // 0x58
	private BasicList knownUntrustedAssemblies; // 0x60
	private readonly TypeModel model; // 0x68
	private readonly CompilerContext.ILVersion metadataVersion; // 0x70

	// Properties
	public TypeModel Model { get; }
	internal bool NonPublic { get; }
	public Local InputValue { get; }
	public CompilerContext.ILVersion MetadataVersion { get; }

	// Methods

	// RVA: 0x8C5DD8C Offset: 0x8C5DD8C VA: 0x8C5DD8C
	public TypeModel get_Model() { }

	// RVA: 0x8C5DD94 Offset: 0x8C5DD94 VA: 0x8C5DD94
	internal CodeLabel DefineLabel() { }

	// RVA: 0x8C5DDE8 Offset: 0x8C5DDE8 VA: 0x8C5DDE8
	internal void MarkLabel(CodeLabel label) { }

	// RVA: 0x8C5DE2C Offset: 0x8C5DE2C VA: 0x8C5DE2C
	public static ProtoSerializer BuildSerializer(IProtoSerializer head, TypeModel model) { }

	// RVA: 0x8C5F36C Offset: 0x8C5F36C VA: 0x8C5F36C
	public static ProtoDeserializer BuildDeserializer(IProtoSerializer head, TypeModel model) { }

	// RVA: 0x8C604BC Offset: 0x8C604BC VA: 0x8C604BC
	private static bool IsObject(Type type) { }

	// RVA: 0x8C60264 Offset: 0x8C60264 VA: 0x8C60264
	internal void CastToObject(Type type) { }

	// RVA: 0x8C5E8C0 Offset: 0x8C5E8C0 VA: 0x8C5E8C0
	internal void CastFromObject(Type type) { }

	// RVA: 0x8C60590 Offset: 0x8C60590 VA: 0x8C60590
	internal MethodBuilder GetDedicatedMethod(int metaKey, bool read) { }

	// RVA: 0x8C60664 Offset: 0x8C60664 VA: 0x8C60664
	internal int MapMetaKeyToCompiledKey(int metaKey) { }

	// RVA: 0x8C6074C Offset: 0x8C6074C VA: 0x8C6074C
	internal bool get_NonPublic() { }

	// RVA: 0x8C5E63C Offset: 0x8C5E63C VA: 0x8C5E63C
	public Local get_InputValue() { }

	// RVA: 0x8C5E1C0 Offset: 0x8C5E1C0 VA: 0x8C5E1C0
	private void .ctor(Type associatedType, bool isWriter, bool isStatic, TypeModel model, Type inputType) { }

	// RVA: 0x8C5F32C Offset: 0x8C5F32C VA: 0x8C5F32C
	private void Emit(OpCode opcode) { }

	// RVA: 0x8C60754 Offset: 0x8C60754 VA: 0x8C60754
	public void LoadValue(string value) { }

	// RVA: 0x8C60910 Offset: 0x8C60910 VA: 0x8C60910
	public void LoadValue(float value) { }

	// RVA: 0x8C609C4 Offset: 0x8C609C4 VA: 0x8C609C4
	public void LoadValue(double value) { }

	// RVA: 0x8C60A74 Offset: 0x8C60A74 VA: 0x8C60A74
	public void LoadValue(long value) { }

	// RVA: 0x8C60B1C Offset: 0x8C60B1C VA: 0x8C60B1C
	public void LoadValue(int value) { }

	// RVA: 0x8C60E54 Offset: 0x8C60E54 VA: 0x8C60E54
	internal LocalBuilder GetFromPool(Type type) { }

	// RVA: 0x8C60F80 Offset: 0x8C60F80 VA: 0x8C60F80
	internal void ReleaseToPool(LocalBuilder value) { }

	// RVA: 0x8C61024 Offset: 0x8C61024 VA: 0x8C61024
	public void LoadReaderWriter() { }

	// RVA: 0x8C5FBBC Offset: 0x8C5FBBC VA: 0x8C5FBBC
	public void StoreValue(Local local) { }

	// RVA: 0x8C5E644 Offset: 0x8C5E644 VA: 0x8C5E644
	public void LoadValue(Local local) { }

	// RVA: 0x8C611A4 Offset: 0x8C611A4 VA: 0x8C611A4
	public Local GetLocalWithValue(Type type, Local fromValue) { }

	// RVA: 0x8C61544 Offset: 0x8C61544 VA: 0x8C61544
	internal void EmitBasicRead(string methodName, Type expectedType) { }

	// RVA: 0x8C61784 Offset: 0x8C61784 VA: 0x8C61784
	internal void EmitBasicRead(Type helperType, string methodName, Type expectedType) { }

	// RVA: 0x8C61908 Offset: 0x8C61908 VA: 0x8C61908
	internal void EmitBasicWrite(string methodName, Local fromValue) { }

	// RVA: 0x8C61AA4 Offset: 0x8C61AA4 VA: 0x8C61AA4
	private MethodInfo GetWriterMethod(string methodName) { }

	// RVA: 0x8C61CE0 Offset: 0x8C61CE0 VA: 0x8C61CE0
	internal void EmitWrite(Type helperType, string methodName, Local valueFrom) { }

	// RVA: 0x8C6177C Offset: 0x8C6177C VA: 0x8C6177C
	public void EmitCall(MethodInfo method) { }

	// RVA: 0x8C61F80 Offset: 0x8C61F80 VA: 0x8C61F80
	public void EmitCall(MethodInfo method, Type targetType) { }

	// RVA: 0x8C60870 Offset: 0x8C60870 VA: 0x8C60870
	public void LoadNullRef() { }

	// RVA: 0x8C5EAC0 Offset: 0x8C5EAC0 VA: 0x8C5EAC0
	internal void WriteNullCheckedTail(Type type, IProtoSerializer tail, Local valueFrom) { }

	// RVA: 0x8C62D6C Offset: 0x8C62D6C VA: 0x8C62D6C
	internal void ReadNullCheckedTail(Type type, IProtoSerializer tail, Local valueFrom) { }

	// RVA: 0x8C60124 Offset: 0x8C60124 VA: 0x8C60124
	public void EmitCtor(Type type) { }

	// RVA: 0x8C6344C Offset: 0x8C6344C VA: 0x8C6344C
	public void EmitCtor(ConstructorInfo ctor) { }

	// RVA: 0x8C6354C Offset: 0x8C6354C VA: 0x8C6354C
	public void InitLocal(Type type, Local target) { }

	// RVA: 0x8C63298 Offset: 0x8C63298 VA: 0x8C63298
	public void EmitCtor(Type type, Type[] parameterTypes) { }

	// RVA: 0x8C63604 Offset: 0x8C63604 VA: 0x8C63604
	private bool InternalsVisible(Assembly assembly) { }

	// RVA: 0x8C621E0 Offset: 0x8C621E0 VA: 0x8C621E0
	internal void CheckAccessibility(ref MemberInfo member) { }

	// RVA: 0x8C638F8 Offset: 0x8C638F8 VA: 0x8C638F8
	public void LoadValue(FieldInfo field) { }

	// RVA: 0x8C63A98 Offset: 0x8C63A98 VA: 0x8C63A98
	public void StoreValue(FieldInfo field) { }

	// RVA: 0x8C62AC4 Offset: 0x8C62AC4 VA: 0x8C62AC4
	public void LoadValue(PropertyInfo property) { }

	// RVA: 0x8C63C38 Offset: 0x8C63C38 VA: 0x8C63C38
	public void StoreValue(PropertyInfo property) { }

	// RVA: 0x8C61150 Offset: 0x8C61150 VA: 0x8C61150
	private bool UseShortForm(Local local) { }

	// RVA: 0x8C5FF10 Offset: 0x8C5FF10 VA: 0x8C5FF10
	internal void LoadAddress(Local local, Type type, bool evenIfClass = false) { }

	// RVA: 0x8C60198 Offset: 0x8C60198 VA: 0x8C60198
	internal void Branch(CodeLabel label, bool short) { }

	// RVA: 0x8C62B60 Offset: 0x8C62B60 VA: 0x8C62B60
	internal void BranchIfFalse(CodeLabel label, bool short) { }

	// RVA: 0x8C5FE44 Offset: 0x8C5FE44 VA: 0x8C5FE44
	internal void BranchIfTrue(CodeLabel label, bool short) { }

	// RVA: 0x8C63CD4 Offset: 0x8C63CD4 VA: 0x8C63CD4
	internal void BranchIfEqual(CodeLabel label, bool short) { }

	// RVA: 0x8C62C2C Offset: 0x8C62C2C VA: 0x8C62C2C
	internal void CopyValue() { }

	// RVA: 0x8C63DA0 Offset: 0x8C63DA0 VA: 0x8C63DA0
	internal void BranchIfGreater(CodeLabel label, bool short) { }

	// RVA: 0x8C63E6C Offset: 0x8C63E6C VA: 0x8C63E6C
	internal void BranchIfLess(CodeLabel label, bool short) { }

	// RVA: 0x8C62CCC Offset: 0x8C62CCC VA: 0x8C62CCC
	internal void DiscardValue() { }

	// RVA: 0x8C63F38 Offset: 0x8C63F38 VA: 0x8C63F38
	public void Subtract() { }

	// RVA: 0x8C63FD8 Offset: 0x8C63FD8 VA: 0x8C63FD8
	public void Switch(CodeLabel[] jumpTable) { }

	// RVA: 0x8C64944 Offset: 0x8C64944 VA: 0x8C64944
	internal void EndFinally() { }

	// RVA: 0x8C64980 Offset: 0x8C64980 VA: 0x8C64980
	internal void BeginFinally() { }

	// RVA: 0x8C649B8 Offset: 0x8C649B8 VA: 0x8C649B8
	internal void EndTry(CodeLabel label, bool short) { }

	// RVA: 0x8C64A84 Offset: 0x8C64A84 VA: 0x8C64A84
	internal CodeLabel BeginTry() { }

	// RVA: 0x8C62A18 Offset: 0x8C62A18 VA: 0x8C62A18
	internal void Constrain(Type type) { }

	// RVA: 0x8C64AD8 Offset: 0x8C64AD8 VA: 0x8C64AD8
	internal void TryCast(Type type) { }

	// RVA: 0x8C61498 Offset: 0x8C61498 VA: 0x8C61498
	internal void Cast(Type type) { }

	// RVA: 0x8C64B84 Offset: 0x8C64B84 VA: 0x8C64B84
	public IDisposable Using(Local local) { }

	// RVA: 0x8C64E34 Offset: 0x8C64E34 VA: 0x8C64E34
	internal void Add() { }

	// RVA: 0x8C64ED4 Offset: 0x8C64ED4 VA: 0x8C64ED4
	internal void LoadLength(Local arr, bool zeroIfNull) { }

	// RVA: 0x8C653DC Offset: 0x8C653DC VA: 0x8C653DC
	internal void CreateArray(Type elementType, Local length) { }

	// RVA: 0x8C6548C Offset: 0x8C6548C VA: 0x8C6548C
	internal void LoadArrayValue(Local arr, Local i) { }

	// RVA: 0x8C65934 Offset: 0x8C65934 VA: 0x8C65934
	internal void LoadValue(Type type) { }

	// RVA: 0x8C65A94 Offset: 0x8C65A94 VA: 0x8C65A94
	internal void ConvertToInt32(ProtoTypeCode typeCode, bool uint32Overflow) { }

	// RVA: 0x8C65CA0 Offset: 0x8C65CA0 VA: 0x8C65CA0
	internal void ConvertFromInt32(ProtoTypeCode typeCode, bool uint32Overflow) { }

	// RVA: 0x8C65F04 Offset: 0x8C65F04 VA: 0x8C65F04
	internal void LoadValue(Decimal value) { }

	// RVA: 0x8C663C0 Offset: 0x8C663C0 VA: 0x8C663C0
	internal void LoadValue(Guid value) { }

	// RVA: 0x8C66BFC Offset: 0x8C66BFC VA: 0x8C66BFC
	internal void LoadSerializationContext() { }

	// RVA: 0x8C60544 Offset: 0x8C60544 VA: 0x8C60544
	internal Type MapType(Type type) { }

	// RVA: 0x8C60588 Offset: 0x8C60588 VA: 0x8C60588
	public CompilerContext.ILVersion get_MetadataVersion() { }

	// RVA: 0x8C66DF0 Offset: 0x8C66DF0 VA: 0x8C66DF0
	internal bool AllowInternal(PropertyInfo property) { }
}

// Dll : protobuf-net.dll
// Namespace: 
private sealed class UsingBlock : IDisposable // TypeDefIndex: 43563
{

	// Fields
	private Local local; // 0x10
	private CompilerContext ctx; // 0x18
	private CodeLabel label; // 0x20

	// Methods

	// RVA: 0x8C64BF0 Offset: 0x8C64BF0 VA: 0x8C64BF0
	public void .ctor(CompilerContext ctx, Local local) { }

	// RVA: 0x8C66EAC Offset: 0x8C66EAC VA: 0x8C66EAC Slot: 4
	public void Dispose() { }
}

// Dll : protobuf-net.dll
// Namespace: 
public enum ILVersion // TypeDefIndex: 43564
{

	// Fields
	public int value__; // 0x0
	public const CompilerContext.ILVersion Net1 = 0;
	public const CompilerContext.ILVersion Net2 = 1;
}
