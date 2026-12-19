// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class VoucherDataManager : SingletonModule<VoucherDataManager> // TypeDefIndex: 27507
{

	// Fields
	private List<VoucherData> m_VoucherDataList; // 0x18

	// Properties
	public List<VoucherData> VoucherDataList { get; }

	// Methods

	// RVA: 0x4E3749C Offset: 0x4E3749C VA: 0x4E3749C
	public List<VoucherData> get_VoucherDataList() { }

	// RVA: 0x4E374FC Offset: 0x4E374FC VA: 0x4E374FC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4E37618 Offset: 0x4E37618 VA: 0x4E37618 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4E376DC Offset: 0x4E376DC VA: 0x4E376DC
	public VoucherData FindVoucherDataByID(uint id) { }

	// RVA: 0x4E377FC Offset: 0x4E377FC VA: 0x4E377FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 27506
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4E377F4 Offset: 0x4E377F4 VA: 0x4E377F4
	public void .ctor() { }

	// RVA: 0x4E378A4 Offset: 0x4E378A4 VA: 0x4E378A4
	internal bool <FindVoucherDataByID>b__0(VoucherData data) { }
}
