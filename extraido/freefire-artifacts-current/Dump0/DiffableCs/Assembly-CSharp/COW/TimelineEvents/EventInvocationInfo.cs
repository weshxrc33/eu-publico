// Dll : Assembly-CSharp.dll
// Namespace: COW.TimelineEvents
public class EventInvocationInfo // TypeDefIndex: 32499
{

	// Fields
	public Behaviour TargetBehaviour; // 0x10
	public MethodInfo MethodInfo; // 0x18
	public static Type[] SupportedTypes; // 0x0
	public string Key; // 0x20

	// Methods

	// RVA: 0x562806C Offset: 0x562806C VA: 0x562806C
	public void .ctor(string key, Behaviour targetBehaviour, MethodInfo methodInfo) { }

	[IDTag(0)]
	// RVA: 0x56280D0 Offset: 0x56280D0 VA: 0x56280D0
	public void Invoke(object value) { }

	// RVA: 0x56281F8 Offset: 0x56281F8 VA: 0x56281F8
	public void InvokeNoArgs() { }

	[IDTag(1)]
	// RVA: 0x5628288 Offset: 0x5628288 VA: 0x5628288
	public void Invoke(bool isSingleArg, string value) { }

	// RVA: 0x5628B10 Offset: 0x5628B10 VA: 0x5628B10
	private static void .cctor() { }
}
