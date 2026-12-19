// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCShareShortLinkDataManager : SingletonModule<UGCShareShortLinkDataManager> // TypeDefIndex: 11996
{

	// Fields
	private Dictionary<string, Dictionary<string, Dictionary<string, string>>> m_Data; // 0x18

	// Methods

	// RVA: 0x50E0774 Offset: 0x50E0774 VA: 0x50E0774 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x50E0D1C Offset: 0x50E0D1C VA: 0x50E0D1C
	public string GetUGCShareShortLinkMapping(string flag, string type, string original) { }

	// RVA: 0x50E0E94 Offset: 0x50E0E94 VA: 0x50E0E94
	public bool TryDecodeMapDetailShortLink(string shortCode, out Dictionary<string, string> parameters) { }

	// RVA: 0x50E159C Offset: 0x50E159C VA: 0x50E159C
	private bool TryGetOriginalValue(string flag, string type, char mappedValue, out string original) { }

	// RVA: 0x50E186C Offset: 0x50E186C VA: 0x50E186C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x50E18F4 Offset: 0x50E18F4 VA: 0x50E18F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11995
{

	// Fields
	public static readonly UGCShareShortLinkDataManager.<>c <>9; // 0x0
	public static Func<char, bool> <>9__3_0; // 0x8

	// Methods

	// RVA: 0x50E199C Offset: 0x50E199C VA: 0x50E199C
	private static void .cctor() { }

	// RVA: 0x50E1A00 Offset: 0x50E1A00 VA: 0x50E1A00
	public void .ctor() { }

	// RVA: 0x50E1A08 Offset: 0x50E1A08 VA: 0x50E1A08
	internal bool <TryDecodeMapDetailShortLink>b__3_0(char c) { }
}
