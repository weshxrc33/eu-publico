// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LastVehicleObject : MonoBehaviour // TypeDefIndex: 24467
{

	// Fields
	private const float DELAY_SECOUNDS = 2;
	private Vehicle m_BindVehicle; // 0x20
	private uint m_HideDelayCallID; // 0x28
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x30

	// Methods

	// RVA: 0x43CF588 Offset: 0x43CF588 VA: 0x43CF588
	public void InitByMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43CF5F0 Offset: 0x43CF5F0 VA: 0x43CF5F0
	public void BindVehicleAndShow(uint vehicleObjID) { }

	// RVA: 0x43CFAE0 Offset: 0x43CFAE0 VA: 0x43CFAE0
	public void HideObject(bool needDelay = false) { }

	// RVA: 0x43CFC7C Offset: 0x43CFC7C VA: 0x43CFC7C
	private void OnHide() { }

	// RVA: 0x43CFD64 Offset: 0x43CFD64 VA: 0x43CFD64
	public void Update() { }

	// RVA: 0x43CF8AC Offset: 0x43CF8AC VA: 0x43CF8AC
	private void UpdatePositionAndRotation() { }

	// RVA: 0x43CFE34 Offset: 0x43CFE34 VA: 0x43CFE34
	public void .ctor() { }
}
