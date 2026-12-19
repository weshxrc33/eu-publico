// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public sealed class OnCheckboxValueChanged : MulticastDelegate // TypeDefIndex: 39340
{

	// Methods

	// RVA: 0x72DAC70 Offset: 0x72DAC70 VA: 0x72DAC70
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72DAD10 Offset: 0x72DAD10 VA: 0x72DAD10 Slot: 13
	public virtual void Invoke();

	// RVA: 0x72DAD24 Offset: 0x72DAD24 VA: 0x72DAD24 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x72DAD7C Offset: 0x72DAD7C VA: 0x72DAD7C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
