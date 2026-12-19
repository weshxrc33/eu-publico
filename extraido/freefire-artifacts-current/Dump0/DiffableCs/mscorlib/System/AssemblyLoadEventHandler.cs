// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public sealed class AssemblyLoadEventHandler : MulticastDelegate // TypeDefIndex: 39951
{

	// Methods

	// RVA: 0x8AD4708 Offset: 0x8AD4708 VA: 0x8AD4708
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8AD481C Offset: 0x8AD481C VA: 0x8AD481C Slot: 13
	public virtual void Invoke(object sender, AssemblyLoadEventArgs args);
}
