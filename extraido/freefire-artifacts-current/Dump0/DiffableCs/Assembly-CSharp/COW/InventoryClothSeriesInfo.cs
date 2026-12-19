// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InventoryClothSeriesInfo : IEventContext // TypeDefIndex: 26232
{

	// Fields
	[CompilerGenerated]
	private List<InventoryClothInfo> <Cloths>k__BackingField; // 0x10
	[CompilerGenerated]
	private uint <SeriesId>k__BackingField; // 0x18
	[CompilerGenerated]
	private int <Index>k__BackingField; // 0x1C
	[CompilerGenerated]
	private ESeriesClothType <SeriesType>k__BackingField; // 0x20

	// Properties
	public List<InventoryClothInfo> Cloths { get; set; }
	public uint SeriesId { get; set; }
	public int Index { get; set; }
	public ESeriesClothType SeriesType { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4963D20 Offset: 0x4963D20 VA: 0x4963D20
	public List<InventoryClothInfo> get_Cloths() { }

	[CompilerGenerated]
	// RVA: 0x4963D28 Offset: 0x4963D28 VA: 0x4963D28
	private void set_Cloths(List<InventoryClothInfo> value) { }

	[CompilerGenerated]
	// RVA: 0x4963D30 Offset: 0x4963D30 VA: 0x4963D30
	public uint get_SeriesId() { }

	[CompilerGenerated]
	// RVA: 0x4963D38 Offset: 0x4963D38 VA: 0x4963D38
	private void set_SeriesId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4963D40 Offset: 0x4963D40 VA: 0x4963D40
	public int get_Index() { }

	[CompilerGenerated]
	// RVA: 0x4963D48 Offset: 0x4963D48 VA: 0x4963D48
	private void set_Index(int value) { }

	[CompilerGenerated]
	// RVA: 0x4963D50 Offset: 0x4963D50 VA: 0x4963D50
	public ESeriesClothType get_SeriesType() { }

	[CompilerGenerated]
	// RVA: 0x4963D58 Offset: 0x4963D58 VA: 0x4963D58
	private void set_SeriesType(ESeriesClothType value) { }

	// RVA: 0x4963D60 Offset: 0x4963D60 VA: 0x4963D60
	public void .ctor(uint seriesId, ESeriesClothType seriesType) { }

	// RVA: 0x4963E08 Offset: 0x4963E08 VA: 0x4963E08
	public void SetIndex(int index) { }

	// RVA: 0x4963E88 Offset: 0x4963E88 VA: 0x4963E88
	public InventoryClothInfo GetCurrentClothInfo() { }

	// RVA: 0x4963F4C Offset: 0x4963F4C VA: 0x4963F4C
	public void PrepareClothInfo(int count) { }

	// RVA: 0x49640FC Offset: 0x49640FC VA: 0x49640FC
	public void AddSeriesCloth(InventoryClothInfo cloth, int index) { }

	// RVA: 0x49641DC Offset: 0x49641DC VA: 0x49641DC
	public void PickCurrentIndex() { }
}
