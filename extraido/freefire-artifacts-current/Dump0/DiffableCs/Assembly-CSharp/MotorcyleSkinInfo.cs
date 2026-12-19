// Dll : Assembly-CSharp.dll
// Namespace: 
public class MotorcyleSkinInfo : VehicleSkinInfoBase // TypeDefIndex: 678
{

	// Fields
	public Transform MotorcyleBodyModel; // 0xC0
	public Transform VehicleBrakeLight; // 0xC8
	public Transform FrontWheelModel; // 0xD0
	public Transform RearWheelModel; // 0xD8
	public Transform FenderModel; // 0xE0
	public Transform SteerHandleModel; // 0xE8
	protected List<Transform> m_WheelModels; // 0xF0

	// Properties
	public override Transform BodyModel { get; }
	public override List<Transform> WheelModels { get; }

	// Methods

	// RVA: 0x62B5F24 Offset: 0x62B5F24 VA: 0x62B5F24 Slot: 4
	public override Transform get_BodyModel() { }

	// RVA: 0x62B5F2C Offset: 0x62B5F2C VA: 0x62B5F2C Slot: 5
	public override List<Transform> get_WheelModels() { }

	// RVA: 0x62B6114 Offset: 0x62B6114 VA: 0x62B6114 Slot: 6
	public override void SetSkinState(bool is_show) { }

	// RVA: 0x62B6430 Offset: 0x62B6430 VA: 0x62B6430 Slot: 7
	public override void ClearSkinAttached() { }

	// RVA: 0x62B678C Offset: 0x62B678C VA: 0x62B678C Slot: 8
	public override void EnableBrakeLightsEffect(bool enable) { }

	// RVA: 0x62B6858 Offset: 0x62B6858 VA: 0x62B6858 Slot: 9
	public override void EnableTailAimi(int state) { }

	// RVA: 0x62B685C Offset: 0x62B685C VA: 0x62B685C
	public void .ctor() { }
}
