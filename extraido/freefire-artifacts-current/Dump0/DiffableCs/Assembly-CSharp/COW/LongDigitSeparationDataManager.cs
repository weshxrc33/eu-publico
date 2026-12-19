// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LongDigitSeparationDataManager : SingletonModule<LongDigitSeparationDataManager> // TypeDefIndex: 11659
{

	// Fields
	public const string DEFAULT_LANGUAGE_SPLIT = "default";
	public string CurrentCultureCode; // 0x18
	private List<FormatCultureInfoData> m_FormateCultureInfoData; // 0x20
	public List<LongDigitSeparationData> m_LongDigitSeparationDataList; // 0x28

	// Methods

	// RVA: 0x4CB9184 Offset: 0x4CB9184 VA: 0x4CB9184 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4CB94C4 Offset: 0x4CB94C4 VA: 0x4CB94C4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4CB9534 Offset: 0x4CB9534 VA: 0x4CB9534
	public void .ctor() { }
}
