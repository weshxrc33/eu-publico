// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CreditScoreChangeKeyDataManager : SingletonModule<CreditScoreChangeKeyDataManager> // TypeDefIndex: 11393
{

	// Fields
	private List<CreditScoreChangeKeyData> m_DataList; // 0x18
	public const string DEFAULT_CHANGE_KEY = "T_39_L_CREDIT_REPORTREASONNOTFOUND";

	// Methods

	// RVA: 0x47584D8 Offset: 0x47584D8 VA: 0x47584D8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4758580 Offset: 0x4758580 VA: 0x4758580 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4758680 Offset: 0x4758680 VA: 0x4758680
	private CreditScoreChangeKeyData GetData(uint reasonId) { }

	// RVA: 0x47587C8 Offset: 0x47587C8 VA: 0x47587C8
	public string GetReasonLocKey(uint reasonId) { }

	// RVA: 0x47589E0 Offset: 0x47589E0 VA: 0x47589E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 11392
{

	// Fields
	public uint reasonId; // 0x10

	// Methods

	// RVA: 0x47587C0 Offset: 0x47587C0 VA: 0x47587C0
	public void .ctor() { }

	// RVA: 0x4758A38 Offset: 0x4758A38 VA: 0x4758A38
	internal bool <GetData>b__0(CreditScoreChangeKeyData value) { }
}
