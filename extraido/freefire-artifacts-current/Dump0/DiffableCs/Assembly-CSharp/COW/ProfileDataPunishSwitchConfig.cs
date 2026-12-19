// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ProfileDataPunishSwitchConfig // TypeDefIndex: 26832
{

	// Fields
	private const ESwitch.SwitchFunc SwitchFunc = 533;
	private const char Separator = ';';
	private const int KillTimesIndex = 0;
	private const int HeadShotRatioIndex = 1;
	private const int KDIndex = 2;
	private bool m_HasKillTimes; // 0x10
	private float m_KillTimes; // 0x14
	private bool m_HasHeadShotRatio; // 0x18
	private float m_HeadShotRatio; // 0x1C
	private bool m_HasKD; // 0x20
	private float m_KD; // 0x24

	// Methods

	// RVA: 0x4BF37F0 Offset: 0x4BF37F0 VA: 0x4BF37F0
	public static ProfileDataPunishSwitchConfig Create(bool masked) { }

	// RVA: 0x4BF39F4 Offset: 0x4BF39F4 VA: 0x4BF39F4
	public float GetKillTimesValue(uint killTimes) { }

	// RVA: 0x4BF3A74 Offset: 0x4BF3A74 VA: 0x4BF3A74
	public string GetKillTimesText(uint killTimes) { }

	// RVA: 0x4BF3BDC Offset: 0x4BF3BDC VA: 0x4BF3BDC
	public float GetHeadShotRatioValue(float headShotRatio) { }

	// RVA: 0x4BF3C60 Offset: 0x4BF3C60 VA: 0x4BF3C60
	public string GetHeadShotRatioText(float headShotRatio) { }

	// RVA: 0x4BF3D6C Offset: 0x4BF3D6C VA: 0x4BF3D6C
	public float GetKDValue(float kd) { }

	// RVA: 0x4BF3DF0 Offset: 0x4BF3DF0 VA: 0x4BF3DF0
	public string GetKDText(float kd) { }

	// RVA: 0x4BF38D8 Offset: 0x4BF38D8 VA: 0x4BF38D8
	private void Parse(string content) { }

	// RVA: 0x4BF3B0C Offset: 0x4BF3B0C VA: 0x4BF3B0C
	private string FormatValue(float value) { }

	// RVA: 0x4BF38D0 Offset: 0x4BF38D0 VA: 0x4BF38D0
	public void .ctor() { }
}
