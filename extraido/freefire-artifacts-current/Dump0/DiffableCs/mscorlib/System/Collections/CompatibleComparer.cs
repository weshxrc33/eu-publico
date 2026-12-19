// Dll : mscorlib.dll
// Namespace: System.Collections
[Serializable]
internal sealed class CompatibleComparer : IEqualityComparer // TypeDefIndex: 41322
{

	// Fields
	private readonly IHashCodeProvider _hcp; // 0x10
	private readonly IComparer _comparer; // 0x18

	// Properties
	internal IHashCodeProvider HashCodeProvider { get; }
	internal IComparer Comparer { get; }

	// Methods

	// RVA: 0x8B2D3F0 Offset: 0x8B2D3F0 VA: 0x8B2D3F0
	internal void .ctor(IHashCodeProvider hashCodeProvider, IComparer comparer) { }

	// RVA: 0x8B2D440 Offset: 0x8B2D440 VA: 0x8B2D440
	internal IHashCodeProvider get_HashCodeProvider() { }

	// RVA: 0x8B2D448 Offset: 0x8B2D448 VA: 0x8B2D448
	internal IComparer get_Comparer() { }

	// RVA: 0x8B2D450 Offset: 0x8B2D450 VA: 0x8B2D450 Slot: 4
	public bool Equals(object a, object b) { }

	// RVA: 0x8B2D46C Offset: 0x8B2D46C VA: 0x8B2D46C
	public int Compare(object a, object b) { }

	// RVA: 0x8B2D678 Offset: 0x8B2D678 VA: 0x8B2D678 Slot: 5
	public int GetHashCode(object obj) { }
}
