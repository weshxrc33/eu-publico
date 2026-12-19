// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIBarrageItemBaseController : UIBaseController // TypeDefIndex: 19821
{

	// Fields
	public bool IsInBarrageArea; // 0xAA
	public EBarrageType m_BarrageType; // 0xAC

	// Methods

	//  Slot: 56
	public abstract bool SetBarrageData(BarrageData data);

	// RVA: 0x2D81A84 Offset: 0x2D81A84 VA: 0x2D81A84 Slot: 57
	public virtual void OnReachDestination() { }

	// RVA: 0x2D81AE0 Offset: 0x2D81AE0 VA: 0x2D81AE0
	protected void .ctor() { }
}
