// Dll : mscorlib.dll
// Namespace: System.Threading
[IsReadOnly]
public struct CancellationTokenRegistration : IEquatable<CancellationTokenRegistration>, IDisposable // TypeDefIndex: 40271
{

	// Fields
	private readonly CancellationCallbackInfo m_callbackInfo; // 0x0
	private readonly SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> m_registrationInfo; // 0x8

	// Methods

	// RVA: 0x8BE9CC8 Offset: 0x8BE9CC8 VA: 0x8BE9CC8
	internal void .ctor(CancellationCallbackInfo callbackInfo, SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> registrationInfo) { }

	// RVA: 0x8BE9D48 Offset: 0x8BE9D48 VA: 0x8BE9D48
	public bool Unregister() { }

	// RVA: 0x8BE9E48 Offset: 0x8BE9E48 VA: 0x8BE9E48 Slot: 5
	public void Dispose() { }

	// RVA: 0x8BEA07C Offset: 0x8BEA07C VA: 0x8BEA07C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BEA174 Offset: 0x8BEA174 VA: 0x8BEA174 Slot: 4
	public bool Equals(CancellationTokenRegistration other) { }

	// RVA: 0x8BEA2DC Offset: 0x8BEA2DC VA: 0x8BEA2DC Slot: 2
	public override int GetHashCode() { }
}
