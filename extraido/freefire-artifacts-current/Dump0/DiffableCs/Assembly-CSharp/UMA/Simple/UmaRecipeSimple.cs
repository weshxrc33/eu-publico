// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public struct UmaRecipeSimple : IUintId // TypeDefIndex: 1194
{

	// Fields
	public const int INVALID_VAL = 0;
	public static readonly UmaRecipeSimple INVALID; // 0x0
	internal int m_Ptr; // 0x0
	private static List<KeyValuePair<int, bool>> s_SharedSlotOverlayHashList; // 0x8

	// Properties
	public string Name { get; }
	public uint Id { get; set; }

	// Methods

	// RVA: 0x1BDBD50 Offset: 0x1BDBD50 VA: 0x1BDBD50
	public string get_Name() { }

	// RVA: 0x1BDBD60 Offset: 0x1BDBD60 VA: 0x1BDBD60
	private void .ctor(int ptr) { }

	// RVA: 0x1BDBD70 Offset: 0x1BDBD70 VA: 0x1BDBD70
	public void .ctor(int ptr, string name) { }

	// RVA: 0x1BD5200 Offset: 0x1BD5200 VA: 0x1BD5200 Slot: 3
	public override string ToString() { }

	// RVA: 0x1BDBD8C Offset: 0x1BDBD8C VA: 0x1BDBD8C
	public static int op_Implicit(UmaRecipeSimple id) { }

	// RVA: 0x1BD51FC Offset: 0x1BD51FC VA: 0x1BD51FC
	public static UmaRecipeSimple op_Implicit(int value) { }

	// RVA: 0x1BC5918 Offset: 0x1BC5918 VA: 0x1BC5918
	public static bool op_Equality(UmaRecipeSimple a, UmaRecipeSimple b) { }

	// RVA: 0x1BDBD90 Offset: 0x1BDBD90 VA: 0x1BDBD90
	public static bool op_Inequality(UmaRecipeSimple a, UmaRecipeSimple b) { }

	// RVA: 0x1BDBD9C Offset: 0x1BDBD9C VA: 0x1BDBD9C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1BDBF14 Offset: 0x1BDBF14 VA: 0x1BDBF14 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1BD501C Offset: 0x1BD501C VA: 0x1BD501C
	public EWardrobeSlot GetSlot() { }

	// RVA: 0x1BD7DB8 Offset: 0x1BD7DB8 VA: 0x1BD7DB8
	public int GetSuppressBits() { }

	// RVA: 0x1BD7E68 Offset: 0x1BD7E68 VA: 0x1BD7E68
	public int GetHidesBits() { }

	// RVA: 0x1BDC120 Offset: 0x1BDC120 VA: 0x1BDC120
	private int GetSlotsPtr(out int[] data, out int slotCnt, out int isSkins, out int isAdditive, out int pAdditive) { }

	// RVA: 0x1BC67E0 Offset: 0x1BC67E0 VA: 0x1BC67E0
	public List<KeyValuePair<int, bool>> GetSlotOverlaysInSharedListIgnoreNull() { }

	// RVA: 0x1BC5D4C Offset: 0x1BC5D4C VA: 0x1BC5D4C
	public List<SlotOverlayHashPair> GetSlotOverlaysInSharedList() { }

	// RVA: 0x1BD5950 Offset: 0x1BD5950 VA: 0x1BD5950 Slot: 4
	public uint get_Id() { }

	// RVA: 0x1BD4F08 Offset: 0x1BD4F08 VA: 0x1BD4F08 Slot: 5
	public void set_Id(uint value) { }

	// RVA: 0x1BDC240 Offset: 0x1BDC240 VA: 0x1BDC240
	private int GetHashPtr(out int[] data) { }

	// RVA: 0x1BD94A4 Offset: 0x1BD94A4 VA: 0x1BD94A4
	public bool MergeTo(UMAContextSimple context, RaceData racedata, UMAData.UMARecipe umaRecipe, List<SlotData> dst, List<KeyValuePair<SlotData, AdditiveInfo>> additiveSlots) { }

	// RVA: 0x1BDC3B8 Offset: 0x1BDC3B8 VA: 0x1BDC3B8
	private static SlotData CreateMergeSlotData(UMAData.UMARecipe umaRecipe, UMAContextSimple context, int slotHash, int overlayHash, bool isSkin, int limitSize, bool potensialAdditive) { }

	// RVA: 0x1BDCA24 Offset: 0x1BDCA24 VA: 0x1BDCA24
	private static bool MergeSlot(List<SlotData> dst, SlotData slotData) { }

	// RVA: 0x1BDD02C Offset: 0x1BDD02C VA: 0x1BDD02C
	private void MergeAdditiveSlot(List<SlotData> dst, OverlayData srcOverlay, AdditiveInfo addtiveInfo, int beforeAddSlotCount, int addedSlotCount, int[] data, int pSlots) { }

	// RVA: 0x1BD9F5C Offset: 0x1BD9F5C VA: 0x1BD9F5C
	public void MergeAdditiveSlot(List<SlotData> dst, OverlayData srcOverlay, AdditiveInfo addtiveInfo) { }

	// RVA: 0x1BDD598 Offset: 0x1BDD598 VA: 0x1BDD598
	public bool AllSlotOverlaysCached(UMAContextSimple context) { }

	// RVA: 0x1BDD6FC Offset: 0x1BDD6FC VA: 0x1BDD6FC
	public void GetUnCachedSlotOverlays(UMAContextSimple context, List<int> dst) { }

	// RVA: 0x1BDDA18 Offset: 0x1BDDA18 VA: 0x1BDDA18
	private static void .cctor() { }
}
