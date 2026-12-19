// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Networking/Ping.bindings.h")]
public sealed class Ping // TypeDefIndex: 42383
{

	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public bool isDone { get; }
	public int time { get; }

	// Methods

	// RVA: 0x8D95640 Offset: 0x8D95640 VA: 0x8D95640
	public void .ctor(string address) { }

	// RVA: 0x8D956EC Offset: 0x8D956EC VA: 0x8D956EC Slot: 1
	protected override void Finalize() { }

	[ThreadAndSerializationSafe]
	// RVA: 0x8D957C8 Offset: 0x8D957C8 VA: 0x8D957C8
	public void DestroyPing() { }

	[FreeFunction("DestroyPing", IsThreadSafe = true)]
	// RVA: 0x8D95830 Offset: 0x8D95830 VA: 0x8D95830
	private static void Internal_Destroy(IntPtr ptr) { }

	[FreeFunction("CreatePing")]
	// RVA: 0x8D9569C Offset: 0x8D9569C VA: 0x8D9569C
	private static IntPtr Internal_Create(string address) { }

	// RVA: 0x8D95880 Offset: 0x8D95880 VA: 0x8D95880
	public bool get_isDone() { }

	[NativeName("GetIsDone")]
	// RVA: 0x8D958F4 Offset: 0x8D958F4 VA: 0x8D958F4
	private bool Internal_IsDone() { }

	// RVA: 0x8D95944 Offset: 0x8D95944 VA: 0x8D95944
	public int get_time() { }
}
