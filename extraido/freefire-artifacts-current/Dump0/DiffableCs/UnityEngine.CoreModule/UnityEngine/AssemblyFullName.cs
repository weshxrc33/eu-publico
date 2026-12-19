// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode(GenerateProxy = true)]
[NativeHeader("Runtime/Mono/AssemblyFullName.h")]
internal struct AssemblyFullName // TypeDefIndex: 42427
{

	// Fields
	[NativeName("name")]
	public string Name; // 0x0
	[NativeName("version")]
	public AssemblyVersion Version; // 0x8
	[NativeName("publicKeyToken")]
	public string PublicKeyToken; // 0x10
	[NativeName("culture")]
	public string Culture; // 0x18

	// Methods

	// RVA: 0x8D9A62C Offset: 0x8D9A62C VA: 0x8D9A62C Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D9A714 Offset: 0x8D9A714 VA: 0x8D9A714 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D9A83C Offset: 0x8D9A83C VA: 0x8D9A83C Slot: 3
	public override string ToString() { }
}
