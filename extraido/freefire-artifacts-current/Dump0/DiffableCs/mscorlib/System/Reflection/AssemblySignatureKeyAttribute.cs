// Dll : mscorlib.dll
// Namespace: System.Reflection
[Usage(Inherited = , Inherited = false)]
public sealed class AssemblySignatureKeyAttribute : Attribute // TypeDefIndex: 40983
{

	// Fields
	[CompilerGenerated]
	private readonly string <PublicKey>k__BackingField; // 0x10
	[CompilerGenerated]
	private readonly string <Countersignature>k__BackingField; // 0x18

	// Properties
	public string PublicKey { get; }
	public string Countersignature { get; }

	// Methods

	// RVA: 0x8A66E88 Offset: 0x8A66E88 VA: 0x8A66E88
	public void .ctor(string publicKey, string countersignature) { }

	[CompilerGenerated]
	// RVA: 0x8A66ED8 Offset: 0x8A66ED8 VA: 0x8A66ED8
	public string get_PublicKey() { }

	[CompilerGenerated]
	// RVA: 0x8A66EE0 Offset: 0x8A66EE0 VA: 0x8A66EE0
	public string get_Countersignature() { }
}
