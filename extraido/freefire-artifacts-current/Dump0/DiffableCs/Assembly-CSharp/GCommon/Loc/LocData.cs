// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Loc
public class LocData // TypeDefIndex: 39474
{

	// Fields
	private const uint LocTextIdxMask = 16777215;
	private const uint LocTextFlagCleared = 268435456;
	private Dictionary<string, uint> m_LocTextName; // 0x10
	private Dictionary<int, uint> m_LocTextHash; // 0x18
	private List<string> m_LocTextTranslations; // 0x20
	private int m_NextId; // 0x28

	// Methods

	// RVA: 0x73171F4 Offset: 0x73171F4 VA: 0x73171F4
	public void .ctor(Dictionary<string, uint> names, Dictionary<int, uint> hash, List<string> trans) { }

	// RVA: 0x7317258 Offset: 0x7317258 VA: 0x7317258
	internal int BeforeAddIds() { }

	// RVA: 0x73172A8 Offset: 0x73172A8 VA: 0x73172A8
	internal int AfterAddIds() { }

	// RVA: 0x7317678 Offset: 0x7317678 VA: 0x7317678
	internal void AddTranslation(int hashKey) { }

	// RVA: 0x7317758 Offset: 0x7317758 VA: 0x7317758
	internal void AddTranslation(string id, bool needOverWrite) { }
}
