// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelGoPos : UIBaseModel // TypeDefIndex: 26075
{

	// Fields
	private Dictionary<uint, List<GoPos>> m_GoPosData; // 0x20

	// Methods

	// RVA: 0x48F2B34 Offset: 0x48F2B34 VA: 0x48F2B34 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x48F2B94 Offset: 0x48F2B94 VA: 0x48F2B94
	public void ProcessGoPosDate(CSGetGoPosRes res) { }

	// RVA: 0x48F2E54 Offset: 0x48F2E54 VA: 0x48F2E54
	public List<GoPos> GetGoPosDataList(uint id) { }

	// RVA: 0x48F2F34 Offset: 0x48F2F34 VA: 0x48F2F34
	public GoPos GetGoPosData(uint id) { }

	// RVA: 0x48F3124 Offset: 0x48F3124 VA: 0x48F3124
	private Predicate<GoPos> FindGoPosByTime(ulong now) { }

	// RVA: 0x48F3220 Offset: 0x48F3220 VA: 0x48F3220
	private int SortGoPos(GoPos a, GoPos b) { }

	// RVA: 0x48F32FC Offset: 0x48F32FC VA: 0x48F32FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 26074
{

	// Fields
	public ulong now; // 0x10

	// Methods

	// RVA: 0x48F3218 Offset: 0x48F3218 VA: 0x48F3218
	public void .ctor() { }

	// RVA: 0x48F3388 Offset: 0x48F3388 VA: 0x48F3388
	internal bool <FindGoPosByTime>b__0(GoPos pos) { }
}
