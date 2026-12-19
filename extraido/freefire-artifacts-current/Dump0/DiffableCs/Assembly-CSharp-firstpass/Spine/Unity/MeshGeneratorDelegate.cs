// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public sealed class MeshGeneratorDelegate : MulticastDelegate // TypeDefIndex: 41994
{

	// Methods

	// RVA: 0x1453AF4 Offset: 0x1453AF4 VA: 0x1453AF4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1453B98 Offset: 0x1453B98 VA: 0x1453B98 Slot: 13
	public virtual void Invoke(MeshGeneratorBuffers buffers);

	// RVA: 0x1453BD8 Offset: 0x1453BD8 VA: 0x1453BD8 Slot: 14
	public virtual IAsyncResult BeginInvoke(MeshGeneratorBuffers buffers, AsyncCallback callback, object object);

	// RVA: 0x1453C94 Offset: 0x1453C94 VA: 0x1453C94 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
