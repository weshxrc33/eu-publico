// Dll : IFix.Core.dll
// Namespace: IFix.Core
public class NewFieldInfo // TypeDefIndex: 43942
{

	// Fields
	public string Name; // 0x10
	public Type DeclaringType; // 0x18
	public Type FieldType; // 0x20
	public int MethodId; // 0x28
	private static readonly int staticObjectKey; // 0x0
	private static readonly ThreadStackInfo stack; // 0x8
	private static readonly Dictionary<int, Dictionary<string, object>> newFieldValues; // 0x10
	private static readonly Dictionary<int, WeakReference> objList; // 0x18

	// Methods

	// RVA: 0x87E7018 Offset: 0x87E7018 VA: 0x87E7018
	public void .ctor() { }

	// RVA: 0x87EF0A0 Offset: 0x87EF0A0 VA: 0x87EF0A0
	private object SetDefaultValue(object obj) { }

	// RVA: 0x87EEDDC Offset: 0x87EEDDC VA: 0x87EEDDC
	public static void Sweep() { }

	// RVA: 0x87ED060 Offset: 0x87ED060 VA: 0x87ED060
	public void CheckInit(VirtualMachine virtualMachine, object obj) { }

	// RVA: 0x87EF2EC Offset: 0x87EF2EC VA: 0x87EF2EC
	public int ObjectToIndex(object obj) { }

	// RVA: 0x87EF148 Offset: 0x87EF148 VA: 0x87EF148
	public bool HasInitialize(object obj) { }

	// RVA: 0x87EC878 Offset: 0x87EC878 VA: 0x87EC878
	public object GetValue(object obj) { }

	// RVA: 0x87ECDC0 Offset: 0x87ECDC0 VA: 0x87ECDC0
	public void SetValue(object obj, object value) { }

	// RVA: 0x87EF384 Offset: 0x87EF384 VA: 0x87EF384
	private static void .cctor() { }
}
