// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ExploreFilterTabData // TypeDefIndex: 18675
{

	// Fields
	public ExploreFilterTabData.ETabType TabType; // 0x10
	public string TabName; // 0x18
	public uint SeriesID; // 0x20
	public UGCCategoryType CategoryType; // 0x24
	public bool IsSelected; // 0x28

	// Methods

	// RVA: 0x286721C Offset: 0x286721C VA: 0x286721C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETabType // TypeDefIndex: 18674
{

	// Fields
	public int value__; // 0x0
	public const ExploreFilterTabData.ETabType Waterfall = 0;
	public const ExploreFilterTabData.ETabType Category = 1;
}
