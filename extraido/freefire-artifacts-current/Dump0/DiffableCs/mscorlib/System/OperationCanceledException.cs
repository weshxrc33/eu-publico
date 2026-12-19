// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class OperationCanceledException : SystemException // TypeDefIndex: 40047
{

	// Fields
	private CancellationToken _cancellationToken; // 0x90

	// Properties
	public CancellationToken CancellationToken { get; set; }

	// Methods

	// RVA: 0x8B76D74 Offset: 0x8B76D74 VA: 0x8B76D74
	public CancellationToken get_CancellationToken() { }

	// RVA: 0x8B76D7C Offset: 0x8B76D7C VA: 0x8B76D7C
	private void set_CancellationToken(CancellationToken value) { }

	// RVA: 0x8B76D88 Offset: 0x8B76D88 VA: 0x8B76D88
	public void .ctor() { }

	// RVA: 0x8B76ED0 Offset: 0x8B76ED0 VA: 0x8B76ED0
	public void .ctor(string message) { }

	// RVA: 0x8B76F4C Offset: 0x8B76F4C VA: 0x8B76F4C
	public void .ctor(string message, CancellationToken token) { }

	// RVA: 0x8B76FE0 Offset: 0x8B76FE0 VA: 0x8B76FE0
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
}
