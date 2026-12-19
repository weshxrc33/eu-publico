// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMoneyRepItem // TypeDefIndex: 14053
{

	// Fields
	public const int PROP_ID_TYPE = -89000;
	public const int PROP_ID_COUNT = -89001;
	public const int PROP_ID_MONEYICON = -89002;
	public const int PROP_ID_MONEYICONCOLOR = -89003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnTypeChangeEvent; // 0x18
	public Action<ExactNumber> OnCountChangeEvent; // 0x20
	public Action<string> OnMoneyIconChangeEvent; // 0x28
	public Action<int> OnMoneyIconColorChangeEvent; // 0x30
	[CompilerGenerated]
	private int <Type>k__BackingField; // 0x38
	[CompilerGenerated]
	private ExactNumber <Count>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <MoneyIcon>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <MoneyIconColor>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x60

	// Properties
	public int Type { get; set; }
	public ExactNumber Count { get; set; }
	public string MoneyIcon { get; set; }
	public int MoneyIconColor { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7257408 Offset: 0x7257408 VA: 0x7257408
	public int get_Type() { }

	[CompilerGenerated]
	// RVA: 0x7257410 Offset: 0x7257410 VA: 0x7257410
	private void set_Type(int value) { }

	[CompilerGenerated]
	// RVA: 0x7257418 Offset: 0x7257418 VA: 0x7257418
	public ExactNumber get_Count() { }

	[CompilerGenerated]
	// RVA: 0x7257424 Offset: 0x7257424 VA: 0x7257424
	private void set_Count(ExactNumber value) { }

	[CompilerGenerated]
	// RVA: 0x725742C Offset: 0x725742C VA: 0x725742C
	public string get_MoneyIcon() { }

	[CompilerGenerated]
	// RVA: 0x7257434 Offset: 0x7257434 VA: 0x7257434
	private void set_MoneyIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x725743C Offset: 0x725743C VA: 0x725743C
	public int get_MoneyIconColor() { }

	[CompilerGenerated]
	// RVA: 0x7257444 Offset: 0x7257444 VA: 0x7257444
	private void set_MoneyIconColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x725744C Offset: 0x725744C VA: 0x725744C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7257454 Offset: 0x7257454 VA: 0x7257454
	private void set_UGCEntityID(string value) { }

	// RVA: 0x725745C Offset: 0x725745C VA: 0x725745C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7257664 Offset: 0x7257664 VA: 0x7257664
	public void OnDestroy() { }

	// RVA: 0x725778C Offset: 0x725778C VA: 0x725778C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
