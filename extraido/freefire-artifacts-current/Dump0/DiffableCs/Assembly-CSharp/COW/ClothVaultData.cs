// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothVaultData : IComparable<ClothVaultData> // TypeDefIndex: 22497
{

	// Fields
	[CompilerGenerated]
	private uint <LegendId>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <IsOwned>k__BackingField; // 0x14
	[CompilerGenerated]
	private EClothVaultType <ClothVaultType>k__BackingField; // 0x18
	public uint m_BaseItemId; // 0x1C
	[CompilerGenerated]
	private bool <IsNew>k__BackingField; // 0x20

	// Properties
	public uint LegendId { get; set; }
	public bool IsOwned { get; set; }
	public EClothVaultType ClothVaultType { get; set; }
	public bool IsNew { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3B2C98C Offset: 0x3B2C98C VA: 0x3B2C98C
	private void set_LegendId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x3B2C994 Offset: 0x3B2C994 VA: 0x3B2C994
	public uint get_LegendId() { }

	[CompilerGenerated]
	// RVA: 0x3B2C99C Offset: 0x3B2C99C VA: 0x3B2C99C
	private void set_IsOwned(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3B2C9A4 Offset: 0x3B2C9A4 VA: 0x3B2C9A4
	public bool get_IsOwned() { }

	[CompilerGenerated]
	// RVA: 0x3B2C9AC Offset: 0x3B2C9AC VA: 0x3B2C9AC
	private void set_ClothVaultType(EClothVaultType value) { }

	[CompilerGenerated]
	// RVA: 0x3B2C9B4 Offset: 0x3B2C9B4 VA: 0x3B2C9B4
	public EClothVaultType get_ClothVaultType() { }

	[CompilerGenerated]
	// RVA: 0x3B2C9BC Offset: 0x3B2C9BC VA: 0x3B2C9BC
	private void set_IsNew(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3B2C9C4 Offset: 0x3B2C9C4 VA: 0x3B2C9C4
	public bool get_IsNew() { }

	// RVA: 0x3B2C9CC Offset: 0x3B2C9CC VA: 0x3B2C9CC
	public void .ctor() { }

	// RVA: 0x3B2C50C Offset: 0x3B2C50C VA: 0x3B2C50C
	public void .ctor(uint legendId, EClothVaultType type, bool isNew = false) { }

	// RVA: 0x3B2C9D4 Offset: 0x3B2C9D4 VA: 0x3B2C9D4 Slot: 4
	public int CompareTo(ClothVaultData other) { }
}
