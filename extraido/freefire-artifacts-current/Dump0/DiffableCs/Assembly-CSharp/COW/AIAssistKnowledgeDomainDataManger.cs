// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AIAssistKnowledgeDomainDataManger : SingletonModule<AIAssistKnowledgeDomainDataManger> // TypeDefIndex: 24669
{

	// Fields
	private CSVAsyncDataMap<uint, AIAssistKnowledgeDomainData> m_Dict; // 0x18

	// Methods

	// RVA: 0x44A2F60 Offset: 0x44A2F60 VA: 0x44A2F60 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44A314C Offset: 0x44A314C VA: 0x44A314C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44A31DC Offset: 0x44A31DC VA: 0x44A31DC
	public AIAssistKnowledgeDomainData GetAIAssistKnowledgeDomainDataById(uint id) { }

	// RVA: 0x44A3298 Offset: 0x44A3298 VA: 0x44A3298 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x44A32F8 Offset: 0x44A32F8 VA: 0x44A32F8
	public void .ctor() { }

	// RVA: 0x44A33A0 Offset: 0x44A33A0 VA: 0x44A33A0
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24668
{

	// Fields
	public static readonly AIAssistKnowledgeDomainDataManger.<>c <>9; // 0x0
	public static Func<AIAssistKnowledgeDomainData, uint> <>9__1_0; // 0x8

	// Methods

	// RVA: 0x44A3400 Offset: 0x44A3400 VA: 0x44A3400
	private static void .cctor() { }

	// RVA: 0x44A3464 Offset: 0x44A3464 VA: 0x44A3464
	public void .ctor() { }

	// RVA: 0x44A346C Offset: 0x44A346C VA: 0x44A346C
	internal uint <OnInit>b__1_0(AIAssistKnowledgeDomainData value) { }
}
