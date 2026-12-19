// Dll : mscorlib.dll
// Namespace: System.Resources
internal sealed class FastResourceComparer : IComparer, IEqualityComparer, IComparer<string>, IEqualityComparer<string> // TypeDefIndex: 40954
{

	// Fields
	internal static readonly FastResourceComparer Default; // 0x0

	// Methods

	// RVA: 0x8A607C4 Offset: 0x8A607C4 VA: 0x8A607C4 Slot: 6
	public int GetHashCode(object key) { }

	// RVA: 0x8A60940 Offset: 0x8A60940 VA: 0x8A60940 Slot: 9
	public int GetHashCode(string key) { }

	// RVA: 0x8A608BC Offset: 0x8A608BC VA: 0x8A608BC
	internal static int HashFunction(string key) { }

	// RVA: 0x8A60A0C Offset: 0x8A60A0C VA: 0x8A60A0C Slot: 4
	public int Compare(object a, object b) { }

	// RVA: 0x8A60AB8 Offset: 0x8A60AB8 VA: 0x8A60AB8 Slot: 7
	public int Compare(string a, string b) { }

	// RVA: 0x8A60AC8 Offset: 0x8A60AC8 VA: 0x8A60AC8 Slot: 8
	public bool Equals(string a, string b) { }

	// RVA: 0x8A60AD8 Offset: 0x8A60AD8 VA: 0x8A60AD8 Slot: 5
	public bool Equals(object a, object b) { }

	// RVA: 0x8A60B84 Offset: 0x8A60B84 VA: 0x8A60B84
	public static int CompareOrdinal(string a, byte[] bytes, int bCharLength) { }

	// RVA: 0x8A60C4C Offset: 0x8A60C4C VA: 0x8A60C4C
	public static int CompareOrdinal(byte[] bytes, int aCharLength, string b) { }

	// RVA: 0x8A60D70 Offset: 0x8A60D70 VA: 0x8A60D70
	internal static int CompareOrdinal(byte* a, int byteLen, string b) { }

	// RVA: 0x8A60E10 Offset: 0x8A60E10 VA: 0x8A60E10
	public void .ctor() { }

	// RVA: 0x8A60E18 Offset: 0x8A60E18 VA: 0x8A60E18
	private static void .cctor() { }
}
