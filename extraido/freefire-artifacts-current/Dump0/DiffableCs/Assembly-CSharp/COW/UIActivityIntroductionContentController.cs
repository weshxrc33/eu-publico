// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityIntroductionContentController : UIActivityContentController // TypeDefIndex: 15355
{

	// Fields
	private UIActivityIntroductionContentView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private UIActivityIntroductionContentController.Data m_Data; // 0xC0

	// Methods

	// RVA: 0x1954D20 Offset: 0x1954D20 VA: 0x1954D20
	public static ResourceID GetResourceID() { }

	// RVA: 0x1954DC4 Offset: 0x1954DC4 VA: 0x1954DC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x195503C Offset: 0x195503C VA: 0x195503C Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x1955200 Offset: 0x1955200 VA: 0x1955200
	public void GoTo() { }

	// RVA: 0x1955360 Offset: 0x1955360 VA: 0x1955360 Slot: 65
	public override void Reload() { }

	// RVA: 0x1955404 Offset: 0x1955404 VA: 0x1955404
	public void .ctor() { }

	// RVA: 0x195540C Offset: 0x195540C VA: 0x195540C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1955414 Offset: 0x1955414 VA: 0x1955414
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x195541C Offset: 0x195541C VA: 0x195541C
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 15354
{

	// Fields
	public uint groupId; // 0x10
	public string introduction; // 0x18
	public uint goPos; // 0x20
	public string subGoPos; // 0x28
	public bool prefersExternal; // 0x30

	// Methods

	// RVA: 0x1955424 Offset: 0x1955424 VA: 0x1955424
	public void .ctor() { }
}
