// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelUGCModeConfig : UIBaseModel // TypeDefIndex: 27385
{

	// Fields
	private List<WorkshopModeSwitchDesc> m_SwitchDataList; // 0x20

	// Methods

	// RVA: 0x4DA4008 Offset: 0x4DA4008 VA: 0x4DA4008 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DA4068 Offset: 0x4DA4068 VA: 0x4DA4068
	public void LoadSwitchConfig(List<WorkshopModeSwitchDesc> list) { }

	// RVA: 0x4DA40D0 Offset: 0x4DA40D0 VA: 0x4DA40D0
	public WorkshopModeSwitchDesc GetSwitchConfigData(uint gameMode, uint templateID) { }

	// RVA: 0x4DA4200 Offset: 0x4DA4200 VA: 0x4DA4200
	public bool CheckHudEnabled(uint gameMode, uint templateID) { }

	// RVA: 0x4DA42B8 Offset: 0x4DA42B8 VA: 0x4DA42B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 27384
{

	// Fields
	public uint gameMode; // 0x10
	public uint templateID; // 0x14

	// Methods

	// RVA: 0x4DA41F8 Offset: 0x4DA41F8 VA: 0x4DA41F8
	public void .ctor() { }

	// RVA: 0x4DA42C0 Offset: 0x4DA42C0 VA: 0x4DA42C0
	internal bool <GetSwitchConfigData>b__0(WorkshopModeSwitchDesc x) { }
}
