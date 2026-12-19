// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommonSettingDragableSliderItemData : CommonSettingDragableItemBaseData // TypeDefIndex: 20245
{

	// Fields
	public bool ShowSlider; // 0x60
	public float MinValue; // 0x64
	public float MaxValue; // 0x68
	public Action<float> OnSliderChanged; // 0x70
	public Func<float> OnSliderIncreaseClick; // 0x78
	public Func<float> OnSliderDecreaseClick; // 0x80
	public Func<float> CurrentSettingValue; // 0x88

	// Methods

	// RVA: 0x2FC2C0C Offset: 0x2FC2C0C VA: 0x2FC2C0C
	public void .ctor() { }
}
