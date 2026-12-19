// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class UmaRecipeSimpleLibrary // TypeDefIndex: 1195
{

	// Fields
	public const byte Version = 3;
	public const byte FlagHasAdditive = 128;
	public const byte FlagHasHides = 64;
	public const byte FlagHasSups = 32;
	public const byte FlagHasBeSups = 16;
	public const byte FlagHasSupOrBeSups = 48;
	public const byte FlagMaskSlotCount = 15;
	public const int EndMark = 3;
	public const bool ExportBaseRecipes = false;
	public static UmaRecipeSimpleLibrary Instance; // 0x0
	public static bool ParseDataByUnsafe; // 0x8
	private bool m_Inited; // 0x10
	internal int[] m_Data; // 0x18
	private byte m_Version; // 0x20
	private ushort m_Count; // 0x22
	private int[] m_pBaseRecipes; // 0x28
	private int m_pWardrobeRecipeStart; // 0x30
	private Dictionary<int, int> m_pWardrobeRecipes; // 0x38
	private HashSet<int> m_SharedRecipePtrs; // 0x40

	// Properties
	public int Count { get; }

	// Methods

	// RVA: 0x1BDDA64 Offset: 0x1BDDA64 VA: 0x1BDDA64
	public int get_Count() { }

	// RVA: 0x1BDC348 Offset: 0x1BDC348 VA: 0x1BDC348
	public bool IsSharedRecipe(int ptr) { }

	// RVA: 0x1BDDA6C Offset: 0x1BDDA6C VA: 0x1BDDA6C
	public Dictionary<int, int> GetAllRecipes() { }

	// RVA: 0x1BDDA74 Offset: 0x1BDDA74 VA: 0x1BDDA74
	public static void ClearForRestart() { }

	// RVA: 0x1BDDAC4 Offset: 0x1BDDAC4 VA: 0x1BDDAC4
	public static void InitInstanceInNeed() { }

	// RVA: 0x1BDDB6C Offset: 0x1BDDB6C VA: 0x1BDDB6C
	private void InitInNeed() { }

	// RVA: 0x1BDDD4C Offset: 0x1BDDD4C VA: 0x1BDDD4C
	public void Load(TextAsset asset) { }

	// RVA: 0x1BDE480 Offset: 0x1BDE480 VA: 0x1BDE480
	private bool ReadRecipe(int[] data, ref int p, bool isBase) { }

	// RVA: 0x1BDE7CC Offset: 0x1BDE7CC VA: 0x1BDE7CC
	private bool GetWardrobeReipcePtr(string name, out int ptr) { }

	// RVA: 0x1BDE854 Offset: 0x1BDE854 VA: 0x1BDE854
	private bool GetWardrobeReipcePtr(int hash, out int ptr) { }

	// RVA: 0x1BD4C18 Offset: 0x1BD4C18 VA: 0x1BD4C18
	public UmaRecipeSimple GetWardrobeRecipe(int hash) { }

	// RVA: 0x1BDDB64 Offset: 0x1BDDB64 VA: 0x1BDDB64
	public void .ctor() { }
}
