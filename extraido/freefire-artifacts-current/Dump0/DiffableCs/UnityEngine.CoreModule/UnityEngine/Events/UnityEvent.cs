// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Events
[Serializable]
public class UnityEvent : UnityEventBase // TypeDefIndex: 42524
{

	// Fields
	private object[] m_InvokeArray; // 0x28

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8DB3738 Offset: 0x8DB3738 VA: 0x8DB3738
	public void .ctor() { }

	// RVA: 0x8DB3764 Offset: 0x8DB3764 VA: 0x8DB3764 Slot: 6
	protected override MethodInfo FindMethod_Impl(string name, Type targetObjType) { }

	// RVA: 0x8DB37CC Offset: 0x8DB37CC VA: 0x8DB37CC Slot: 7
	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

	// RVA: 0x8DB3838 Offset: 0x8DB3838 VA: 0x8DB3838
	public void Invoke() { }
}
