// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public sealed class UpdateBonesDelegate : MulticastDelegate // TypeDefIndex: 41986
{

	// Methods

	// RVA: 0x1443EAC Offset: 0x1443EAC VA: 0x1443EAC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14539E0 Offset: 0x14539E0 VA: 0x14539E0 Slot: 13
	public virtual void Invoke(ISkeletonAnimation animated);

	// RVA: 0x14539F4 Offset: 0x14539F4 VA: 0x14539F4 Slot: 14
	public virtual IAsyncResult BeginInvoke(ISkeletonAnimation animated, AsyncCallback callback, object object);

	// RVA: 0x1453A44 Offset: 0x1453A44 VA: 0x1453A44 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
