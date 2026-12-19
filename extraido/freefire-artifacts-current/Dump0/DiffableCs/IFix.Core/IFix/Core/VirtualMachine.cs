// Dll : IFix.Core.dll
// Namespace: IFix.Core
public class VirtualMachine // TypeDefIndex: 43943
{

	// Fields
	internal ObjectClone objectClone; // 0x10
	private Instruction** unmanagedCodes; // 0x18
	private ExceptionHandler[][] exceptionHandlers; // 0x20
	private Action onDispose; // 0x28
	private ExternInvoker[] externInvokers; // 0x30
	private MethodBase[] externMethods; // 0x38
	private Type[] externTypes; // 0x40
	private string[] internStrings; // 0x48
	internal FieldInfo[] fieldInfos; // 0x50
	internal Dictionary<int, NewFieldInfo> newFieldInfos; // 0x58
	private AnonymousStoreyInfo[] anonymousStoreyInfos; // 0x60
	private Dictionary<Type, Dictionary<MethodInfo, MethodInfo>> overrideCache; // 0x68
	internal Type[] staticFieldTypes; // 0x70
	internal object[] staticFields; // 0x78
	private int[] cctors; // 0x80
	private WrappersManager wrappersManager; // 0x88
	public static Action<string> Info; // 0x0
	[CompilerGenerated]
	private static Action<string> <>f__mg$cache0; // 0x8

	// Properties
	public ExceptionHandler[][] ExceptionHandlers { set; }
	public Type[] ExternTypes { get; set; }
	public MethodBase[] ExternMethods { set; }
	public string[] InternStrings { set; }
	public FieldInfo[] FieldInfos { set; }
	public Dictionary<int, NewFieldInfo> NewFieldInfos { set; }
	public AnonymousStoreyInfo[] AnonymousStoreyInfos { set; }
	public Type[] StaticFieldTypes { set; }
	public int[] Cctors { set; }
	public WrappersManager WrappersManager { set; }

	// Methods

	// RVA: 0x87D396C Offset: 0x87D396C VA: 0x87D396C
	internal void .ctor(Instruction** unmanaged_codes, Action on_dispose) { }

	// RVA: 0x87D3A88 Offset: 0x87D3A88 VA: 0x87D3A88
	public void set_ExceptionHandlers(ExceptionHandler[][] value) { }

	// RVA: 0x87D3A90 Offset: 0x87D3A90 VA: 0x87D3A90
	public Type[] get_ExternTypes() { }

	// RVA: 0x87D3A98 Offset: 0x87D3A98 VA: 0x87D3A98
	public void set_ExternTypes(Type[] value) { }

	// RVA: 0x87D3AA0 Offset: 0x87D3AA0 VA: 0x87D3AA0
	public void set_ExternMethods(MethodBase[] value) { }

	// RVA: 0x87D3B28 Offset: 0x87D3B28 VA: 0x87D3B28
	public void set_InternStrings(string[] value) { }

	// RVA: 0x87D3B30 Offset: 0x87D3B30 VA: 0x87D3B30
	public void set_FieldInfos(FieldInfo[] value) { }

	// RVA: 0x87D3B38 Offset: 0x87D3B38 VA: 0x87D3B38
	public void set_NewFieldInfos(Dictionary<int, NewFieldInfo> value) { }

	// RVA: 0x87D3B40 Offset: 0x87D3B40 VA: 0x87D3B40
	public void set_AnonymousStoreyInfos(AnonymousStoreyInfo[] value) { }

	// RVA: 0x87D3B48 Offset: 0x87D3B48 VA: 0x87D3B48
	public void set_StaticFieldTypes(Type[] value) { }

	// RVA: 0x87D3BD4 Offset: 0x87D3BD4 VA: 0x87D3BD4
	public void set_Cctors(int[] value) { }

	// RVA: 0x87D3BDC Offset: 0x87D3BDC VA: 0x87D3BDC
	public void set_WrappersManager(WrappersManager value) { }

	// RVA: 0x87D3BE4 Offset: 0x87D3BE4 VA: 0x87D3BE4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x87D3CD8 Offset: 0x87D3CD8 VA: 0x87D3CD8
	private void checkCctorExecute(int fieldId, Value* argumentBase, object[] managedStack, Value* evaluationStackBase) { }

	[Il2CppSetOption]
	[Il2CppSetOption(<Option>k__BackingField = false, , <Option>k__BackingField = true, <Option>k__BackingField = false, , 2)]
	// RVA: 0x87D3E9C Offset: 0x87D3E9C VA: 0x87D3E9C
	private void store(Value* stackBase, Value* dst, Value* src, object[] managedStack) { }

	[Il2CppSetOption]
	[Il2CppSetOption(<Option>k__BackingField = false, , Option = 2, Option = false)]
	[Il2CppSetOption(false)]
	// RVA: 0x87D4010 Offset: 0x87D4010 VA: 0x87D4010
	private void copy(Value* stackBase, Value* dst, Value* src, object[] managedStack) { }

	// RVA: 0x87D4180 Offset: 0x87D4180 VA: 0x87D4180
	public void Execute(int methodIndex, ref Call call, int argsCount, int refCount = 0) { }

	// RVA: 0x87D3E6C Offset: 0x87D3E6C VA: 0x87D3E6C
	public Value* Execute(int methodIndex, Value* argumentBase, object[] managedStack, Value* evaluationStackBase, int argsCount) { }

	// RVA: 0x87E0B00 Offset: 0x87E0B00 VA: 0x87E0B00
	private void throwRuntimeException(Exception e, bool bWrap) { }

	// RVA: 0x87E0B80 Offset: 0x87E0B80 VA: 0x87E0B80
	private ExceptionHandler getExceptionHandler(int methodIndex, Type exceptionType, int pc) { }

	// RVA: 0x87E0C70 Offset: 0x87E0C70 VA: 0x87E0C70
	private void arrayGet(object obj, int idx, Value* val, object[] managedStack, Value* evaluationStackBase) { }

	// RVA: 0x87E108C Offset: 0x87E108C VA: 0x87E108C
	private void arraySet(object obj, int idx, Value* val, object[] managedStack, Value* evaluationStackBase) { }

	// RVA: 0x87E149C Offset: 0x87E149C VA: 0x87E149C
	public static void _Info(string a) { }

	// RVA: 0x87D41C8 Offset: 0x87D41C8 VA: 0x87D41C8
	public Value* Execute(Instruction* pc, Value* argumentBase, object[] managedStack, Value* evaluationStackBase, int argsCount, int methodIndex, int refCount = 0, Value** topWriteBack) { }

	// RVA: 0x87E1560 Offset: 0x87E1560 VA: 0x87E1560
	private static void .cctor() { }
}
