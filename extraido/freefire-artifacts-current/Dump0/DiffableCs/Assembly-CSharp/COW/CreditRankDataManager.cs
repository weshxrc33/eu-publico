// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CreditRankDataManager : SingletonModule<CreditRankDataManager> // TypeDefIndex: 11386
{

	// Fields
	private List<CreditRankData> m_DataList; // 0x18

	// Methods

	// RVA: 0x475347C Offset: 0x475347C VA: 0x475347C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4753524 Offset: 0x4753524 VA: 0x4753524 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4753624 Offset: 0x4753624 VA: 0x4753624
	public CreditRankData GetData(uint score) { }

	// RVA: 0x475376C Offset: 0x475376C VA: 0x475376C
	public List<string> GetCreditRankRuleData() { }

	// RVA: 0x4753AFC Offset: 0x4753AFC VA: 0x4753AFC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 11385
{

	// Fields
	public uint score; // 0x10

	// Methods

	// RVA: 0x4753764 Offset: 0x4753764 VA: 0x4753764
	public void .ctor() { }

	// RVA: 0x4753B54 Offset: 0x4753B54 VA: 0x4753B54
	internal bool <GetData>b__0(CreditRankData value) { }
}
