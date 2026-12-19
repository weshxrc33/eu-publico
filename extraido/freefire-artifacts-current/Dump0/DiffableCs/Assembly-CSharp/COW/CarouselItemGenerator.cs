// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class CarouselItemGenerator : MulticastDelegate // TypeDefIndex: 14644
{

	// Methods

	// RVA: 0x167837C Offset: 0x167837C VA: 0x167837C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x16784A0 Offset: 0x16784A0 VA: 0x16784A0 Slot: 13
	public virtual IFixTimeCarouselItem Invoke(Transform carouselContainer);

	// RVA: 0x16784B4 Offset: 0x16784B4 VA: 0x16784B4 Slot: 14
	public virtual IAsyncResult BeginInvoke(Transform carouselContainer, AsyncCallback callback, object object);

	// RVA: 0x1678504 Offset: 0x1678504 VA: 0x1678504 Slot: 15
	public virtual IFixTimeCarouselItem EndInvoke(IAsyncResult result);
}
