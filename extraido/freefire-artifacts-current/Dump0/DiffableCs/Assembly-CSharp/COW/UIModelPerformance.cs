// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelPerformance : UIBaseModel // TypeDefIndex: 26760
{

	// Fields
	private bool m_IsPopup; // 0x1C
	private bool m_IsNeedEnergySaving; // 0x1D
	private PerformancePopUpType m_PopUpType; // 0x20
	private string m_AdviceKey; // 0x28

	// Properties
	public bool IsPopup { get; set; }
	public bool IsNeedEnergySaving { get; set; }

	// Methods

	// RVA: 0x4BAF5B0 Offset: 0x4BAF5B0 VA: 0x4BAF5B0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4BAF610 Offset: 0x4BAF610 VA: 0x4BAF610
	public bool get_IsPopup() { }

	// RVA: 0x4BAF668 Offset: 0x4BAF668 VA: 0x4BAF668
	public void set_IsPopup(bool value) { }

	// RVA: 0x4BAF6C8 Offset: 0x4BAF6C8 VA: 0x4BAF6C8
	public bool get_IsNeedEnergySaving() { }

	// RVA: 0x4BAF720 Offset: 0x4BAF720 VA: 0x4BAF720
	public void set_IsNeedEnergySaving(bool value) { }

	// RVA: 0x4BAF780 Offset: 0x4BAF780 VA: 0x4BAF780
	public int GetPopUpType() { }

	// RVA: 0x4BAF7D8 Offset: 0x4BAF7D8 VA: 0x4BAF7D8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4BAF864 Offset: 0x4BAF864 VA: 0x4BAF864
	public bool IsSettingAdviceNeedShow(float enterBattery, float leaveBattery) { }

	// RVA: 0x4BB023C Offset: 0x4BB023C VA: 0x4BB023C
	public string GetAdviceKey() { }

	// RVA: 0x4BAFDAC Offset: 0x4BAFDAC VA: 0x4BAFDAC
	private bool IsAdvisedBefore() { }

	// RVA: 0x4BAFFC8 Offset: 0x4BAFFC8 VA: 0x4BAFFC8
	private bool IsNeedShowInHighFps() { }

	// RVA: 0x4BB00A0 Offset: 0x4BB00A0 VA: 0x4BB00A0
	private bool IsNeedShowInHighGraphicsQuality() { }

	// RVA: 0x4BB0294 Offset: 0x4BB0294 VA: 0x4BB0294
	private float GetAdviceBatteryConsumption() { }

	// RVA: 0x4BB0178 Offset: 0x4BB0178 VA: 0x4BB0178
	private bool IsNeedShowInHighBatteryConsumption(float enterBattery, float leaveBattery) { }

	// RVA: 0x4BB0384 Offset: 0x4BB0384 VA: 0x4BB0384
	public void .ctor() { }

	// RVA: 0x4BB038C Offset: 0x4BB038C VA: 0x4BB038C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26759
{

	// Fields
	public static readonly UIModelPerformance.<>c <>9; // 0x0
	public static Converter<string, uint> <>9__13_0; // 0x8
	public static Converter<string, uint> <>9__13_1; // 0x10

	// Methods

	// RVA: 0x4BC62F8 Offset: 0x4BC62F8 VA: 0x4BC62F8
	private static void .cctor() { }

	// RVA: 0x4BC635C Offset: 0x4BC635C VA: 0x4BC635C
	public void .ctor() { }

	// RVA: 0x4BC6364 Offset: 0x4BC6364 VA: 0x4BC6364
	internal uint <IsSettingAdviceNeedShow>b__13_0(string s) { }

	// RVA: 0x4BC6370 Offset: 0x4BC6370 VA: 0x4BC6370
	internal uint <IsSettingAdviceNeedShow>b__13_1(string s) { }
}
