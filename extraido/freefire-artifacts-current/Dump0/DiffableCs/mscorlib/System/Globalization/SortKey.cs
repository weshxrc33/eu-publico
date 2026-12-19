// Dll : mscorlib.dll
// Namespace: System.Globalization
[ComVisible(true)]
[Serializable]
public class SortKey // TypeDefIndex: 41263
{

	// Fields
	private readonly string source; // 0x10
	private readonly byte[] key; // 0x18
	private readonly CompareOptions options; // 0x20
	private readonly int lcid; // 0x24

	// Properties
	public virtual string OriginalString { get; }
	public virtual byte[] KeyData { get; }

	// Methods

	// RVA: 0x8B14114 Offset: 0x8B14114 VA: 0x8B14114
	public static int Compare(SortKey sortkey1, SortKey sortkey2) { }

	// RVA: 0x8B142C8 Offset: 0x8B142C8 VA: 0x8B142C8
	internal void .ctor(int lcid, string source, CompareOptions opt) { }

	// RVA: 0x8B143D0 Offset: 0x8B143D0 VA: 0x8B143D0
	internal void .ctor(int lcid, string source, byte[] buffer, CompareOptions opt, int lv1Length, int lv2Length, int lv3Length, int kanaSmallLength, int markTypeLength, int katakanaLength, int kanaWidthLength, int identLength) { }

	// RVA: 0x8B1443C Offset: 0x8B1443C VA: 0x8B1443C
	internal void .ctor(string localeName, string str, CompareOptions options, byte[] keyData) { }

	// RVA: 0x8B14484 Offset: 0x8B14484 VA: 0x8B14484 Slot: 4
	public virtual string get_OriginalString() { }

	// RVA: 0x8B1448C Offset: 0x8B1448C VA: 0x8B1448C Slot: 5
	public virtual byte[] get_KeyData() { }

	// RVA: 0x8B14494 Offset: 0x8B14494 VA: 0x8B14494 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8B1455C Offset: 0x8B1455C VA: 0x8B1455C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B14758 Offset: 0x8B14758 VA: 0x8B14758 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B148FC Offset: 0x8B148FC VA: 0x8B148FC
	internal void .ctor() { }
}
