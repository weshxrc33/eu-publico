// Dll : ECAPackage.dll
// Namespace: ECAPackage
public static class FormalLogicUtil // TypeDefIndex: 44063
{

	// Fields
	public static IFormalLogicAdapter s_adapter; // 0x0
	public static char[] ops; // 0x8
	private static List<List<HashSet<IFormalLogic>>> s_caches; // 0x10

	// Methods

	// RVA: 0x780E2BC Offset: 0x780E2BC VA: 0x780E2BC
	public static IFormalLogic ParseAndSimplify(string s, IFormalLogicAdapter factory) { }

	// RVA: 0x78157B0 Offset: 0x78157B0 VA: 0x78157B0
	public static IFormalLogic Parse(string s, IFormalLogicAdapter factory) { }

	// RVA: 0x780D88C Offset: 0x780D88C VA: 0x780D88C
	public static IFormalLogic ParseAndSimplify(string s, ref int index, IFormalLogicAdapter factory) { }

	// RVA: 0x7815870 Offset: 0x7815870 VA: 0x7815870
	public static IFormalLogic Parse(string s, ref int index, IFormalLogicAdapter factory) { }

	// RVA: 0x7816274 Offset: 0x7816274 VA: 0x7816274
	private static char skipAngle(string s, int cnt, ref int next) { }

	// RVA: 0x781638C Offset: 0x781638C VA: 0x781638C
	private static List<HashSet<IFormalLogic>> alloc() { }

	// RVA: 0x78164EC Offset: 0x78164EC VA: 0x78164EC
	private static void free(List<HashSet<IFormalLogic>> ret) { }

	// RVA: 0x7816608 Offset: 0x7816608 VA: 0x7816608
	public static List<HashSet<IFormalLogic>> simplify(IFormalLogic logic, IFormalLogicAdapter adapter) { }

	// RVA: 0x7811728 Offset: 0x7811728 VA: 0x7811728
	public static IFormalLogic Simplify(IFormalLogic logic, IFormalLogicAdapter adapter) { }

	// RVA: 0x7817D6C Offset: 0x7817D6C VA: 0x7817D6C
	private static IFormalLogic orAndsToLogic(List<HashSet<IFormalLogic>> orAndLogics, IFormalLogicAdapter adapter) { }

	// RVA: 0x78181CC Offset: 0x78181CC VA: 0x78181CC
	private static IFormalLogic pushAnds(IFormalLogic logic, HashSet<IFormalLogic> ands, IFormalLogicAdapter adapter) { }

	// RVA: 0x7817898 Offset: 0x7817898 VA: 0x7817898
	private static List<HashSet<IFormalLogic>> simplifyHashes(List<HashSet<IFormalLogic>> inLogics, bool freeold = true) { }

	// RVA: 0x780F084 Offset: 0x780F084 VA: 0x780F084
	public static bool CheckAssignable(IFormalLogic defineType, IFormalLogic assignType, IFormalLogicAdapter adapter) { }

	// RVA: 0x781856C Offset: 0x781856C VA: 0x781856C
	private static void .cctor() { }
}

// Dll : ECAPackage.dll
// Namespace: 
private enum state // TypeDefIndex: 44061
{

	// Fields
	public int value__; // 0x0
	public const FormalLogicUtil.state WaitWord = 0;
	public const FormalLogicUtil.state WaitOper = 1;
	public const FormalLogicUtil.state WaitEndParenthesis = 2;
}

// Dll : ECAPackage.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 44062
{

	// Fields
	public static readonly FormalLogicUtil.<>c <>9; // 0x0
	public static Comparison<HashSet<IFormalLogic>> <>9__15_0; // 0x8

	// Methods

	// RVA: 0x7818674 Offset: 0x7818674 VA: 0x7818674
	private static void .cctor() { }

	// RVA: 0x78186D8 Offset: 0x78186D8 VA: 0x78186D8
	public void .ctor() { }

	// RVA: 0x78186E0 Offset: 0x78186E0 VA: 0x78186E0
	internal int <simplifyHashes>b__15_0(HashSet<IFormalLogic> a, HashSet<IFormalLogic> b) { }
}
