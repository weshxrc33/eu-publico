// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RematchConfigDataManager : SingletonModule<RematchConfigDataManager> // TypeDefIndex: 24987
{

	// Fields
	private CSVAsyncDataMap<uint, RematchConfig> m_Dict; // 0x18
	private float m_EmergencyEffect; // 0x20

	// Methods

	// RVA: 0x45793E0 Offset: 0x45793E0 VA: 0x45793E0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x45795CC Offset: 0x45795CC VA: 0x45795CC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x457965C Offset: 0x457965C VA: 0x457965C Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x45796BC Offset: 0x45796BC VA: 0x45796BC
	public float GetEmergencyEffect() { }

	// RVA: 0x45798A0 Offset: 0x45798A0 VA: 0x45798A0
	public void .ctor() { }

	// RVA: 0x4579948 Offset: 0x4579948 VA: 0x4579948
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24986
{

	// Fields
	public static readonly RematchConfigDataManager.<>c <>9; // 0x0
	public static Func<RematchConfig, uint> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x45799A8 Offset: 0x45799A8 VA: 0x45799A8
	private static void .cctor() { }

	// RVA: 0x4579A0C Offset: 0x4579A0C VA: 0x4579A0C
	public void .ctor() { }

	// RVA: 0x4579A14 Offset: 0x4579A14 VA: 0x4579A14
	internal uint <OnInit>b__2_0(RematchConfig value) { }
}
