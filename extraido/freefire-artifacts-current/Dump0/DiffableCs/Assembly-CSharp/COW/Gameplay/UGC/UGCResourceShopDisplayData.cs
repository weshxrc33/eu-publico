// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceShopDisplayData // TypeDefIndex: 33540
{

	// Fields
	public int PageMaxItemCount; // 0x10
	public bool IsEnd; // 0x14
	public List<UGCResourceShopPageData> Pages; // 0x18
	private HashSet<ulong> m_ResourceIds; // 0x20
	public bool IsAISearch; // 0x28

	// Methods

	// RVA: 0x59B7AB4 Offset: 0x59B7AB4 VA: 0x59B7AB4
	public void Clear() { }

	// RVA: 0x59B7B84 Offset: 0x59B7B84 VA: 0x59B7B84
	public void GetAllItems(ref List<UGCResourceShopItem> totalDataList, int sortId) { }

	// RVA: 0x59B8040 Offset: 0x59B8040 VA: 0x59B8040
	public bool ContainsPage(int index) { }

	// RVA: 0x59B81D8 Offset: 0x59B81D8 VA: 0x59B81D8
	public UGCResourceShopPageData AddPage(int index, List<ulong> resourceIds, List<ulong> aiIds) { }

	// RVA: 0x59B8830 Offset: 0x59B8830 VA: 0x59B8830
	public void SortPages() { }

	// RVA: 0x59B8988 Offset: 0x59B8988 VA: 0x59B8988
	public int GetLastPageIndex() { }

	// RVA: 0x59B8A48 Offset: 0x59B8A48 VA: 0x59B8A48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33539
{

	// Fields
	public static readonly UGCResourceShopDisplayData.<>c <>9; // 0x0
	public static Comparison<UGCResourceShopItem> <>9__6_0; // 0x8
	public static Comparison<UGCResourceShopItem> <>9__6_1; // 0x10
	public static Comparison<UGCResourceShopItem> <>9__6_2; // 0x18
	public static Comparison<UGCResourceShopPageData> <>9__9_0; // 0x20

	// Methods

	// RVA: 0x59B8B30 Offset: 0x59B8B30 VA: 0x59B8B30
	private static void .cctor() { }

	// RVA: 0x59B8B94 Offset: 0x59B8B94 VA: 0x59B8B94
	public void .ctor() { }

	// RVA: 0x59B8B9C Offset: 0x59B8B9C VA: 0x59B8B9C
	internal int <GetAllItems>b__6_0(UGCResourceShopItem a, UGCResourceShopItem b) { }

	// RVA: 0x59B8BD4 Offset: 0x59B8BD4 VA: 0x59B8BD4
	internal int <GetAllItems>b__6_1(UGCResourceShopItem a, UGCResourceShopItem b) { }

	// RVA: 0x59B8C0C Offset: 0x59B8C0C VA: 0x59B8C0C
	internal int <GetAllItems>b__6_2(UGCResourceShopItem a, UGCResourceShopItem b) { }

	// RVA: 0x59B8C44 Offset: 0x59B8C44 VA: 0x59B8C44
	internal int <SortPages>b__9_0(UGCResourceShopPageData a, UGCResourceShopPageData b) { }
}
