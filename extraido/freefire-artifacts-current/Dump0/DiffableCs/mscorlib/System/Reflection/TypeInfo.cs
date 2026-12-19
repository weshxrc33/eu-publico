// Dll : mscorlib.dll
// Namespace: System.Reflection
public abstract class TypeInfo : Type, IReflectableType // TypeDefIndex: 41049
{

	// Fields
	private const BindingFlags DeclaredOnlyLookup = 62;

	// Properties
	public virtual Type[] GenericTypeParameters { get; }
	public virtual IEnumerable<ConstructorInfo> DeclaredConstructors { get; }
	public virtual IEnumerable<EventInfo> DeclaredEvents { get; }
	public virtual IEnumerable<FieldInfo> DeclaredFields { get; }
	public virtual IEnumerable<MemberInfo> DeclaredMembers { get; }
	public virtual IEnumerable<MethodInfo> DeclaredMethods { get; }
	public virtual IEnumerable<TypeInfo> DeclaredNestedTypes { get; }
	public virtual IEnumerable<PropertyInfo> DeclaredProperties { get; }
	public virtual IEnumerable<Type> ImplementedInterfaces { get; }

	// Methods

	// RVA: 0x8A7356C Offset: 0x8A7356C VA: 0x8A7356C
	protected void .ctor() { }

	// RVA: 0x8A745CC Offset: 0x8A745CC VA: 0x8A745CC Slot: 196
	private TypeInfo System.Reflection.IReflectableType.GetTypeInfo() { }

	// RVA: 0x8A745D0 Offset: 0x8A745D0 VA: 0x8A745D0 Slot: 197
	public virtual Type AsType() { }

	// RVA: 0x8A745D4 Offset: 0x8A745D4 VA: 0x8A745D4 Slot: 198
	public virtual Type[] get_GenericTypeParameters() { }

	// RVA: 0x8A7468C Offset: 0x8A7468C VA: 0x8A7468C Slot: 199
	public virtual EventInfo GetDeclaredEvent(string name) { }

	// RVA: 0x8A746CC Offset: 0x8A746CC VA: 0x8A746CC Slot: 200
	public virtual FieldInfo GetDeclaredField(string name) { }

	// RVA: 0x8A7470C Offset: 0x8A7470C VA: 0x8A7470C Slot: 201
	public virtual MethodInfo GetDeclaredMethod(string name) { }

	// RVA: 0x8A74718 Offset: 0x8A74718 VA: 0x8A74718 Slot: 202
	public virtual TypeInfo GetDeclaredNestedType(string name) { }

	// RVA: 0x8A7476C Offset: 0x8A7476C VA: 0x8A7476C Slot: 203
	public virtual PropertyInfo GetDeclaredProperty(string name) { }

	[IteratorStateMachine]
	// RVA: 0x8A74778 Offset: 0x8A74778 VA: 0x8A74778 Slot: 204
	public virtual IEnumerable<MethodInfo> GetDeclaredMethods(string name) { }

	// RVA: 0x8A7484C Offset: 0x8A7484C VA: 0x8A7484C Slot: 205
	public virtual IEnumerable<ConstructorInfo> get_DeclaredConstructors() { }

	// RVA: 0x8A74884 Offset: 0x8A74884 VA: 0x8A74884 Slot: 206
	public virtual IEnumerable<EventInfo> get_DeclaredEvents() { }

	// RVA: 0x8A748BC Offset: 0x8A748BC VA: 0x8A748BC Slot: 207
	public virtual IEnumerable<FieldInfo> get_DeclaredFields() { }

	// RVA: 0x8A748F4 Offset: 0x8A748F4 VA: 0x8A748F4 Slot: 208
	public virtual IEnumerable<MemberInfo> get_DeclaredMembers() { }

	// RVA: 0x8A7492C Offset: 0x8A7492C VA: 0x8A7492C Slot: 209
	public virtual IEnumerable<MethodInfo> get_DeclaredMethods() { }

	[IteratorStateMachine]
	// RVA: 0x8A74964 Offset: 0x8A74964 VA: 0x8A74964 Slot: 210
	public virtual IEnumerable<TypeInfo> get_DeclaredNestedTypes() { }

	// RVA: 0x8A74A24 Offset: 0x8A74A24 VA: 0x8A74A24 Slot: 211
	public virtual IEnumerable<PropertyInfo> get_DeclaredProperties() { }

	// RVA: 0x8A74A5C Offset: 0x8A74A5C VA: 0x8A74A5C Slot: 212
	public virtual IEnumerable<Type> get_ImplementedInterfaces() { }

	// RVA: 0x8A74A90 Offset: 0x8A74A90 VA: 0x8A74A90 Slot: 213
	public virtual bool IsAssignableFrom(TypeInfo typeInfo) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetDeclaredMethods>d__10 : IEnumerable<MethodInfo>, IEnumerable, IEnumerator<MethodInfo>, IDisposable, IEnumerator // TypeDefIndex: 41047
{

	// Fields
	private int <>1__state; // 0x10
	private MethodInfo <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	public TypeInfo <>4__this; // 0x28
	private string name; // 0x30
	public string <>3__name; // 0x38
	private MethodInfo[] <>7__wrap1; // 0x40
	private int <>7__wrap2; // 0x48

	// Properties
	private MethodInfo System.Collections.Generic.IEnumerator<System.Reflection.MethodInfo>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x8A74814 Offset: 0x8A74814 VA: 0x8A74814
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x8A74C78 Offset: 0x8A74C78 VA: 0x8A74C78 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8A74C7C Offset: 0x8A74C7C VA: 0x8A74C7C Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8A74DA0 Offset: 0x8A74DA0 VA: 0x8A74DA0 Slot: 6
	private MethodInfo System.Collections.Generic.IEnumerator<System.Reflection.MethodInfo>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8A74DA8 Offset: 0x8A74DA8 VA: 0x8A74DA8 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x8A74DE8 Offset: 0x8A74DE8 VA: 0x8A74DE8 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8A74DF0 Offset: 0x8A74DF0 VA: 0x8A74DF0 Slot: 4
	private IEnumerator<MethodInfo> System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x8A74EA8 Offset: 0x8A74EA8 VA: 0x8A74EA8 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_DeclaredNestedTypes>d__22 : IEnumerable<TypeInfo>, IEnumerable, IEnumerator<TypeInfo>, IDisposable, IEnumerator // TypeDefIndex: 41048
{

	// Fields
	private int <>1__state; // 0x10
	private TypeInfo <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	public TypeInfo <>4__this; // 0x28
	private Type[] <>7__wrap1; // 0x30
	private int <>7__wrap2; // 0x38

	// Properties
	private TypeInfo System.Collections.Generic.IEnumerator<System.Reflection.TypeInfo>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x8A749EC Offset: 0x8A749EC VA: 0x8A749EC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x8A74EAC Offset: 0x8A74EAC VA: 0x8A74EAC Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8A74EB0 Offset: 0x8A74EB0 VA: 0x8A74EB0 Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8A74FA4 Offset: 0x8A74FA4 VA: 0x8A74FA4 Slot: 6
	private TypeInfo System.Collections.Generic.IEnumerator<System.Reflection.TypeInfo>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8A74FAC Offset: 0x8A74FAC VA: 0x8A74FAC Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x8A74FEC Offset: 0x8A74FEC VA: 0x8A74FEC Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8A74FF4 Offset: 0x8A74FF4 VA: 0x8A74FF4 Slot: 4
	private IEnumerator<TypeInfo> System.Collections.Generic.IEnumerable<System.Reflection.TypeInfo>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x8A750A8 Offset: 0x8A750A8 VA: 0x8A750A8 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
