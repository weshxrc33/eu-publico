// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NationFlagDataManager : SingletonModule<NationFlagDataManager> // TypeDefIndex: 24920
{

	// Fields
	private List<NationFlagData> m_datas; // 0x18
	public const string DEFAULT_FLAG = "A_DEFAULT";

	// Methods

	// RVA: 0x4554A0C Offset: 0x4554A0C VA: 0x4554A0C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4554ABC Offset: 0x4554ABC VA: 0x4554ABC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4554D80 Offset: 0x4554D80 VA: 0x4554D80
	public List<NationFlagData> OpenedDatas() { }

	// RVA: 0x4554EEC Offset: 0x4554EEC VA: 0x4554EEC
	public NationFlagData Get(string countryOrArea) { }

	// RVA: 0x4555058 Offset: 0x4555058 VA: 0x4555058
	public NationFlagData GetWithDefault(string countryOrArea) { }

	// RVA: 0x4555184 Offset: 0x4555184 VA: 0x4555184
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24917
{

	// Fields
	public static readonly NationFlagDataManager.<>c <>9; // 0x0
	public static Predicate<NationFlagData> <>9__3_0; // 0x8
	public static Comparison<NationFlagData> <>9__3_1; // 0x10
	public static Predicate<NationFlagData> <>9__4_0; // 0x18

	// Methods

	// RVA: 0x455522C Offset: 0x455522C VA: 0x455522C
	private static void .cctor() { }

	// RVA: 0x4555290 Offset: 0x4555290 VA: 0x4555290
	public void .ctor() { }

	// RVA: 0x4555298 Offset: 0x4555298 VA: 0x4555298
	internal bool <OnInit>b__3_0(NationFlagData e) { }

	// RVA: 0x45552B8 Offset: 0x45552B8 VA: 0x45552B8
	internal int <OnInit>b__3_1(NationFlagData e, NationFlagData o) { }

	// RVA: 0x45553BC Offset: 0x45553BC VA: 0x45553BC
	internal bool <OpenedDatas>b__4_0(NationFlagData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 24918
{

	// Fields
	public string countryOrArea; // 0x10

	// Methods

	// RVA: 0x4555050 Offset: 0x4555050 VA: 0x4555050
	public void .ctor() { }

	// RVA: 0x45553D4 Offset: 0x45553D4 VA: 0x45553D4
	internal bool <Get>b__0(NationFlagData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 24919
{

	// Fields
	public string countryOrArea; // 0x10

	// Methods

	// RVA: 0x455517C Offset: 0x455517C VA: 0x455517C
	public void .ctor() { }

	// RVA: 0x45553F8 Offset: 0x45553F8 VA: 0x45553F8
	internal bool <GetWithDefault>b__0(NationFlagData e) { }
}
