// Dll : mscorlib.dll
// Namespace: System.Reflection
[ComVisible(true)]
public class MethodBody // TypeDefIndex: 41078
{

	// Fields
	private ExceptionHandlingClause[] clauses; // 0x10
	private LocalVariableInfo[] locals; // 0x18
	private byte[] il; // 0x20
	private bool init_locals; // 0x28
	private int sig_token; // 0x2C
	private int max_stack; // 0x30

	// Properties
	public virtual IList<ExceptionHandlingClause> ExceptionHandlingClauses { get; }
	public virtual IList<LocalVariableInfo> LocalVariables { get; }
	public virtual bool InitLocals { get; }
	public virtual int LocalSignatureMetadataToken { get; }
	public virtual int MaxStackSize { get; }

	// Methods

	// RVA: 0x8A815E8 Offset: 0x8A815E8 VA: 0x8A815E8
	protected void .ctor() { }

	// RVA: 0x8A815F0 Offset: 0x8A815F0 VA: 0x8A815F0
	internal void .ctor(ExceptionHandlingClause[] clauses, LocalVariableInfo[] locals, byte[] il, bool init_locals, int sig_token, int max_stack) { }

	// RVA: 0x8A8167C Offset: 0x8A8167C VA: 0x8A8167C Slot: 4
	public virtual IList<ExceptionHandlingClause> get_ExceptionHandlingClauses() { }

	// RVA: 0x8A816D0 Offset: 0x8A816D0 VA: 0x8A816D0 Slot: 5
	public virtual IList<LocalVariableInfo> get_LocalVariables() { }

	// RVA: 0x8A81724 Offset: 0x8A81724 VA: 0x8A81724 Slot: 6
	public virtual bool get_InitLocals() { }

	// RVA: 0x8A8172C Offset: 0x8A8172C VA: 0x8A8172C Slot: 7
	public virtual int get_LocalSignatureMetadataToken() { }

	// RVA: 0x8A81734 Offset: 0x8A81734 VA: 0x8A81734 Slot: 8
	public virtual int get_MaxStackSize() { }

	// RVA: 0x8A8173C Offset: 0x8A8173C VA: 0x8A8173C Slot: 9
	public virtual byte[] GetILAsByteArray() { }
}
