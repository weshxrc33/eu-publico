// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UITopAlarmTipCreator : MulticastDelegate // TypeDefIndex: 27853
{

	// Methods

	// RVA: 0x4FB2CBC Offset: 0x4FB2CBC VA: 0x4FB2CBC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x4FB2DD0 Offset: 0x4FB2DD0 VA: 0x4FB2DD0 Slot: 13
	public virtual UIBaseController Invoke(Transform parent, Vector3 localPosition, EUIAnchor anchor);

	// RVA: 0x4FB2DE4 Offset: 0x4FB2DE4 VA: 0x4FB2DE4 Slot: 14
	public virtual IAsyncResult BeginInvoke(Transform parent, Vector3 localPosition, EUIAnchor anchor, AsyncCallback callback, object object);

	// RVA: 0x4FB2EDC Offset: 0x4FB2EDC VA: 0x4FB2EDC Slot: 15
	public virtual UIBaseController EndInvoke(IAsyncResult result);
}
