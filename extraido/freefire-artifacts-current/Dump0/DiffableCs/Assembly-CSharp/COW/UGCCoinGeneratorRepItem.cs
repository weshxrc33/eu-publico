// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCoinGeneratorRepItem // TypeDefIndex: 13952
{

	// Fields
	public const int PROP_ID_MONEYTYPE = -95000;
	public const int PROP_ID_COUNT = -95001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnMoneyTypeChangeEvent; // 0x18
	public Action<float> OnCountChangeEvent; // 0x20
	[CompilerGenerated]
	private int <MoneyType>k__BackingField; // 0x28
	[CompilerGenerated]
	private float <Count>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public int MoneyType { get; set; }
	public float Count { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB3E70 Offset: 0x6EB3E70 VA: 0x6EB3E70
	public int get_MoneyType() { }

	[CompilerGenerated]
	// RVA: 0x6EB3E78 Offset: 0x6EB3E78 VA: 0x6EB3E78
	private void set_MoneyType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB3E80 Offset: 0x6EB3E80 VA: 0x6EB3E80
	public float get_Count() { }

	[CompilerGenerated]
	// RVA: 0x6EB3E88 Offset: 0x6EB3E88 VA: 0x6EB3E88
	private void set_Count(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB3E90 Offset: 0x6EB3E90 VA: 0x6EB3E90
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB3E98 Offset: 0x6EB3E98 VA: 0x6EB3E98
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB3EA0 Offset: 0x6EB3EA0 VA: 0x6EB3EA0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB4030 Offset: 0x6EB4030 VA: 0x6EB4030
	public void OnDestroy() { }

	// RVA: 0x6EB4138 Offset: 0x6EB4138 VA: 0x6EB4138
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
