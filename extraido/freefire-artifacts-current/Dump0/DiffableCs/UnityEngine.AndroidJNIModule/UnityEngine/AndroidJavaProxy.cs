// Dll : UnityEngine.AndroidJNIModule.dll
// Namespace: UnityEngine
public class AndroidJavaProxy // TypeDefIndex: 44013
{

	// Fields
	public readonly AndroidJavaClass javaInterface; // 0x10
	internal IntPtr proxyObject; // 0x18
	private static readonly GlobalJavaObjectRef s_JavaLangSystemClass; // 0x0
	private static readonly IntPtr s_HashCodeMethodID; // 0x8

	// Methods

	// RVA: 0x8D07D74 Offset: 0x8D07D74 VA: 0x8D07D74
	public void .ctor(string javaInterface) { }

	// RVA: 0x8D084A8 Offset: 0x8D084A8 VA: 0x8D084A8
	public void .ctor(AndroidJavaClass javaInterface) { }

	// RVA: 0x8D084E0 Offset: 0x8D084E0 VA: 0x8D084E0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8D08618 Offset: 0x8D08618 VA: 0x8D08618 Slot: 4
	public virtual AndroidJavaObject Invoke(string methodName, object[] args) { }

	// RVA: 0x8D09E88 Offset: 0x8D09E88 VA: 0x8D09E88 Slot: 5
	public virtual AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] javaArgs) { }

	// RVA: 0x8D07FC8 Offset: 0x8D07FC8 VA: 0x8D07FC8 Slot: 6
	public virtual IntPtr Invoke(string methodName, IntPtr javaArgs) { }

	// RVA: 0x8D0ACC8 Offset: 0x8D0ACC8 VA: 0x8D0ACC8 Slot: 7
	public virtual bool equals(AndroidJavaObject obj) { }

	// RVA: 0x8D0ADB4 Offset: 0x8D0ADB4 VA: 0x8D0ADB4 Slot: 8
	public virtual int hashCode() { }

	// RVA: 0x8D0B0D4 Offset: 0x8D0B0D4 VA: 0x8D0B0D4 Slot: 9
	public virtual string toString() { }

	// RVA: 0x8D0B154 Offset: 0x8D0B154 VA: 0x8D0B154
	internal AndroidJavaObject GetProxyObject() { }

	// RVA: 0x8D0AEA0 Offset: 0x8D0AEA0 VA: 0x8D0AEA0
	internal IntPtr GetRawProxy() { }

	// RVA: 0x8D0B370 Offset: 0x8D0B370 VA: 0x8D0B370
	private static void .cctor() { }
}
