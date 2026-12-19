// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class DataLegalRule : MulticastDelegate // TypeDefIndex: 14249
{

	// Methods

	// RVA: 0x77D12AC Offset: 0x77D12AC VA: 0x77D12AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x77D1350 Offset: 0x77D1350 VA: 0x77D1350 Slot: 13
	public virtual bool Invoke(long expectType, object data, PropValueChangeOriginType changeOrigin);

	// RVA: 0x77D1364 Offset: 0x77D1364 VA: 0x77D1364 Slot: 14
	public virtual IAsyncResult BeginInvoke(long expectType, object data, PropValueChangeOriginType changeOrigin, AsyncCallback callback, object object);

	// RVA: 0x77D1454 Offset: 0x77D1454 VA: 0x77D1454 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}
