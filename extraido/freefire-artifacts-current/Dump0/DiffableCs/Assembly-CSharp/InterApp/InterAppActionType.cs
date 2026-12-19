// Dll : Assembly-CSharp.dll
// Namespace: InterApp
public class InterAppActionType // TypeDefIndex: 937
{

	// Fields
	public string Action; // 0x10
	public string[] Parameters; // 0x18
	public string[] OptionalParameters; // 0x20
	public InterAppActionType.ActDelegate Act; // 0x28
	public bool NeedCheckVersion; // 0x30

	// Methods

	// RVA: 0x16BA158 Offset: 0x16BA158 VA: 0x16BA158
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ActDelegate : MulticastDelegate // TypeDefIndex: 936
{

	// Methods

	// RVA: 0x16BA3E0 Offset: 0x16BA3E0 VA: 0x16BA3E0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x16BA504 Offset: 0x16BA504 VA: 0x16BA504 Slot: 13
	public virtual void Invoke(InterAppAction action);

	// RVA: 0x16BA518 Offset: 0x16BA518 VA: 0x16BA518 Slot: 14
	public virtual IAsyncResult BeginInvoke(InterAppAction action, AsyncCallback callback, object object);

	// RVA: 0x16BA568 Offset: 0x16BA568 VA: 0x16BA568 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
