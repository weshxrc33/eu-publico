// Dll : System.dll
// Namespace: System.Text.RegularExpressions
[Serializable]
public class Group : Capture // TypeDefIndex: 43193
{

	// Fields
	internal static readonly Group s_emptyGroup; // 0x0
	internal readonly int[] _caps; // 0x20
	internal int _capcount; // 0x28
	internal CaptureCollection _capcoll; // 0x30
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; // 0x38

	// Properties
	public bool Success { get; }
	public CaptureCollection Captures { get; }

	// Methods

	// RVA: 0x8C8E4F8 Offset: 0x8C8E4F8 VA: 0x8C8E4F8
	internal void .ctor(string text, int[] caps, int capcount, string name) { }

	// RVA: 0x8C8E5C0 Offset: 0x8C8E5C0 VA: 0x8C8E5C0
	public bool get_Success() { }

	// RVA: 0x8C8E5D0 Offset: 0x8C8E5D0 VA: 0x8C8E5D0
	public CaptureCollection get_Captures() { }

	// RVA: 0x8C8E688 Offset: 0x8C8E688 VA: 0x8C8E688
	private static void .cctor() { }

	// RVA: 0x8C8E780 Offset: 0x8C8E780 VA: 0x8C8E780
	internal void .ctor() { }
}
