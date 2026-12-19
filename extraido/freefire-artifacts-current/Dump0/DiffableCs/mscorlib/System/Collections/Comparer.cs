// Dll : mscorlib.dll
// Namespace: System.Collections
[Serializable]
public sealed class Comparer : IComparer, ISerializable // TypeDefIndex: 41304
{

	// Fields
	private CompareInfo _compareInfo; // 0x10
	public static readonly Comparer Default; // 0x0
	public static readonly Comparer DefaultInvariant; // 0x8

	// Methods

	// RVA: 0x8B2B000 Offset: 0x8B2B000 VA: 0x8B2B000
	public void .ctor(CultureInfo culture) { }

	// RVA: 0x8B2B098 Offset: 0x8B2B098 VA: 0x8B2B098
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B2B238 Offset: 0x8B2B238 VA: 0x8B2B238 Slot: 5
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B2B2E4 Offset: 0x8B2B2E4 VA: 0x8B2B2E4 Slot: 4
	public int Compare(object a, object b) { }

	// RVA: 0x8B2B564 Offset: 0x8B2B564 VA: 0x8B2B564
	private static void .cctor() { }
}
