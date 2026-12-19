// Dll : ECAPackage.dll
// Namespace: ECAPackage
public class FormalLogic : IFormalLogic // TypeDefIndex: 44059
{

	// Fields
	public string word; // 0x10
	[CompilerGenerated]
	private IList<IFormalLogic> <SubLogics>k__BackingField; // 0x18
	private FormalLogicOperator _operator; // 0x20

	// Properties
	public IList<IFormalLogic> SubLogics { get; set; }
	public FormalLogicOperator Operator { get; set; }

	// Methods

	// RVA: 0x7814A48 Offset: 0x7814A48 VA: 0x7814A48
	public void .ctor(string word) { }

	// RVA: 0x7814B04 Offset: 0x7814B04 VA: 0x7814B04 Slot: 3
	public override string ToString() { }

	[CompilerGenerated]
	// RVA: 0x7814E80 Offset: 0x7814E80 VA: 0x7814E80
	public IList<IFormalLogic> get_SubLogics() { }

	[CompilerGenerated]
	// RVA: 0x7814E88 Offset: 0x7814E88 VA: 0x7814E88
	private void set_SubLogics(IList<IFormalLogic> value) { }

	// RVA: 0x7814E90 Offset: 0x7814E90 VA: 0x7814E90 Slot: 4
	public FormalLogicOperator get_Operator() { }

	// RVA: 0x7814E98 Offset: 0x7814E98 VA: 0x7814E98
	public void set_Operator(FormalLogicOperator value) { }
}

// Dll : ECAPackage.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 44058
{

	// Fields
	public static readonly FormalLogic.<>c <>9; // 0x0
	public static Func<IFormalLogic, string> <>9__1_0; // 0x8

	// Methods

	// RVA: 0x7814EA0 Offset: 0x7814EA0 VA: 0x7814EA0
	private static void .cctor() { }

	// RVA: 0x7814F04 Offset: 0x7814F04 VA: 0x7814F04
	public void .ctor() { }

	// RVA: 0x7814F0C Offset: 0x7814F0C VA: 0x7814F0C
	internal string <ToString>b__1_0(IFormalLogic o) { }
}
