// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public sealed class OnCheckboxValueChangedNtf : MulticastDelegate // TypeDefIndex: 39341
{

	// Methods

	// RVA: 0x72DB000 Offset: 0x72DB000 VA: 0x72DB000
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72DB124 Offset: 0x72DB124 VA: 0x72DB124 Slot: 13
	public virtual void Invoke(UICheckboxButton checkboxButton);

	// RVA: 0x72DB138 Offset: 0x72DB138 VA: 0x72DB138 Slot: 14
	public virtual IAsyncResult BeginInvoke(UICheckboxButton checkboxButton, AsyncCallback callback, object object);

	// RVA: 0x72DB188 Offset: 0x72DB188 VA: 0x72DB188 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
