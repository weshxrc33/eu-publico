// Dll : Assembly-CSharp.dll
// Namespace: 
public class ExchangeCurrencyDataManager : SingletonModule<ExchangeCurrencyDataManager> // TypeDefIndex: 529
{

	// Fields
	private Dictionary<uint, uint> m_ExchangeCurrencyDict; // 0x18

	// Methods

	// RVA: 0x3FAB72C Offset: 0x3FAB72C VA: 0x3FAB72C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x3FAB730 Offset: 0x3FAB730 VA: 0x3FAB730
	public void ProcessData(CSGetExchangeCurrencyAllDescRes res) { }

	// RVA: 0x3FAB914 Offset: 0x3FAB914 VA: 0x3FAB914 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x3FAB968 Offset: 0x3FAB968 VA: 0x3FAB968
	public uint GetExchangeCurrencySubType(uint id) { }

	// RVA: 0x3FAB9E4 Offset: 0x3FAB9E4 VA: 0x3FAB9E4
	public bool HasExchangeCurrency(uint id) { }

	// RVA: 0x3FABA48 Offset: 0x3FABA48 VA: 0x3FABA48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EExchangeCurrencyType // TypeDefIndex: 527
{

	// Fields
	public int value__; // 0x0
	public const ExchangeCurrencyDataManager.EExchangeCurrencyType NONE = 0;
	public const ExchangeCurrencyDataManager.EExchangeCurrencyType ACTIVITYEXCHANGE = 1;
	public const ExchangeCurrencyDataManager.EExchangeCurrencyType MALLEXCHANGE = 2;
	public const ExchangeCurrencyDataManager.EExchangeCurrencyType WEBSITE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EExchangeCurrencySubType // TypeDefIndex: 528
{

	// Fields
	public int value__; // 0x0
	public const ExchangeCurrencyDataManager.EExchangeCurrencySubType NONE = 0;
	public const ExchangeCurrencyDataManager.EExchangeCurrencySubType Rank = 5;
	public const ExchangeCurrencyDataManager.EExchangeCurrencySubType Crystal = 6;
	public const ExchangeCurrencyDataManager.EExchangeCurrencySubType Clan = 16;
}
