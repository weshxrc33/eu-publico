// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
public abstract class EventInfo : MemberInfo, _EventInfo // TypeDefIndex: 40995
{

	// Fields
	private EventInfo.AddEventAdapter cached_add_event; // 0x10

	// Properties
	public override MemberTypes MemberType { get; }
	public abstract EventAttributes Attributes { get; }
	public bool IsSpecialName { get; }
	public virtual MethodInfo AddMethod { get; }
	public virtual MethodInfo RemoveMethod { get; }
	public virtual MethodInfo RaiseMethod { get; }
	public virtual bool IsMulticast { get; }
	public virtual Type EventHandlerType { get; }

	// Methods

	// RVA: 0x8A67508 Offset: 0x8A67508 VA: 0x8A67508
	protected void .ctor() { }

	// RVA: 0x8A67518 Offset: 0x8A67518 VA: 0x8A67518 Slot: 12
	public override MemberTypes get_MemberType() { }

	//  Slot: 30
	public abstract EventAttributes get_Attributes();

	// RVA: 0x8A67520 Offset: 0x8A67520 VA: 0x8A67520 Slot: 31
	public bool get_IsSpecialName() { }

	// RVA: 0x8A6755C Offset: 0x8A6755C VA: 0x8A6755C
	public MethodInfo[] GetOtherMethods() { }

	// RVA: 0x8A67594 Offset: 0x8A67594 VA: 0x8A67594 Slot: 32
	public virtual MethodInfo[] GetOtherMethods(bool nonPublic) { }

	// RVA: 0x8A675C4 Offset: 0x8A675C4 VA: 0x8A675C4 Slot: 33
	public virtual MethodInfo get_AddMethod() { }

	// RVA: 0x8A675FC Offset: 0x8A675FC VA: 0x8A675FC Slot: 34
	public virtual MethodInfo get_RemoveMethod() { }

	// RVA: 0x8A67634 Offset: 0x8A67634 VA: 0x8A67634 Slot: 35
	public virtual MethodInfo get_RaiseMethod() { }

	// RVA: 0x8A6766C Offset: 0x8A6766C VA: 0x8A6766C Slot: 36
	public MethodInfo GetAddMethod() { }

	// RVA: 0x8A676A4 Offset: 0x8A676A4 VA: 0x8A676A4 Slot: 37
	public MethodInfo GetRemoveMethod() { }

	// RVA: 0x8A676DC Offset: 0x8A676DC VA: 0x8A676DC Slot: 38
	public MethodInfo GetRaiseMethod() { }

	//  Slot: 39
	public abstract MethodInfo GetAddMethod(bool nonPublic);

	//  Slot: 40
	public abstract MethodInfo GetRemoveMethod(bool nonPublic);

	//  Slot: 41
	public abstract MethodInfo GetRaiseMethod(bool nonPublic);

	// RVA: 0x8A67714 Offset: 0x8A67714 VA: 0x8A67714 Slot: 42
	public virtual bool get_IsMulticast() { }

	// RVA: 0x8A677E0 Offset: 0x8A677E0 VA: 0x8A677E0 Slot: 43
	public virtual Type get_EventHandlerType() { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x8A6793C Offset: 0x8A6793C VA: 0x8A6793C Slot: 44
	public virtual void RemoveEventHandler(object target, Delegate handler) { }

	// RVA: 0x8A67B38 Offset: 0x8A67B38 VA: 0x8A67B38 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A67B48 Offset: 0x8A67B48 VA: 0x8A67B48 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A67B58 Offset: 0x8A67B58 VA: 0x8A67B58
	public static bool op_Equality(EventInfo left, EventInfo right) { }

	// RVA: 0x8A67BB4 Offset: 0x8A67BB4 VA: 0x8A67BB4
	public static bool op_Inequality(EventInfo left, EventInfo right) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x8A67C10 Offset: 0x8A67C10 VA: 0x8A67C10 Slot: 45
	public virtual void AddEventHandler(object target, Delegate handler) { }

	// RVA: 0x8A67E30 Offset: 0x8A67E30 VA: 0x8A67E30
	private static EventInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle) { }

	// RVA: 0x8A67E34 Offset: 0x8A67E34 VA: 0x8A67E34
	internal static EventInfo GetEventFromHandle(RuntimeEventHandle handle, RuntimeTypeHandle reflectedType) { }

	// RVA: 0x8A67EDC Offset: 0x8A67EDC VA: 0x8A67EDC Slot: 25
	private void System.Runtime.InteropServices._EventInfo.GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId) { }

	// RVA: 0x8A67F18 Offset: 0x8A67F18 VA: 0x8A67F18 Slot: 29
	private Type System.Runtime.InteropServices._EventInfo.GetType() { }

	// RVA: 0x8A67F54 Offset: 0x8A67F54 VA: 0x8A67F54 Slot: 26
	private void System.Runtime.InteropServices._EventInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo) { }

	// RVA: 0x8A67F90 Offset: 0x8A67F90 VA: 0x8A67F90 Slot: 27
	private void System.Runtime.InteropServices._EventInfo.GetTypeInfoCount(out uint pcTInfo) { }

	// RVA: 0x8A67FCC Offset: 0x8A67FCC VA: 0x8A67FCC Slot: 28
	private void System.Runtime.InteropServices._EventInfo.Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr) { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class AddEventAdapter : MulticastDelegate // TypeDefIndex: 40994
{

	// Methods

	// RVA: 0x8A682B4 Offset: 0x8A682B4 VA: 0x8A682B4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8A683C8 Offset: 0x8A683C8 VA: 0x8A683C8 Slot: 13
	public virtual void Invoke(object _this, Delegate dele);

	// RVA: 0x8A683DC Offset: 0x8A683DC VA: 0x8A683DC Slot: 14
	public virtual IAsyncResult BeginInvoke(object _this, Delegate dele, AsyncCallback callback, object object);

	// RVA: 0x8A68438 Offset: 0x8A68438 VA: 0x8A68438 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
