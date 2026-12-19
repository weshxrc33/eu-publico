// Dll : IFix.Core.dll
// Namespace: IFix.Core
internal class ReflectionMethodInvoker // TypeDefIndex: 43932
{

	// Fields
	private int paramCount; // 0x10
	private bool hasThis; // 0x14
	private bool hasReturn; // 0x15
	private bool[] refFlags; // 0x18
	private bool[] outFlags; // 0x20
	private Type[] rawTypes; // 0x28
	private MethodBase method; // 0x30
	private ConstructorInfo ctor; // 0x38
	private Type returnType; // 0x40
	private bool isNullableHasValue; // 0x48
	private bool isNullableValue; // 0x49

	// Methods

	// RVA: 0x87EAC50 Offset: 0x87EAC50 VA: 0x87EAC50
	public void .ctor(MethodBase method) { }

	// RVA: 0x87EB2AC Offset: 0x87EB2AC VA: 0x87EB2AC
	public void Invoke(VirtualMachine virtualMachine, ref Call call, bool isInstantiate) { }
}
