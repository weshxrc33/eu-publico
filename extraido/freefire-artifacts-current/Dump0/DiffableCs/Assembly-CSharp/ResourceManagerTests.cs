// Dll : Assembly-CSharp.dll
// Namespace: 
public class ResourceManagerTests : MonoBehaviour // TypeDefIndex: 904
{

	// Fields
	private ResourceManagerTests.TestMode mode; // 0x20
	private List<uint> tickets; // 0x28
	private Dictionary<uint, ResourceID> ticketRid; // 0x30
	private List<string> res; // 0x38

	// Methods

	// RVA: 0x1587FB0 Offset: 0x1587FB0 VA: 0x1587FB0
	private bool TestCancelDeps(uint ticket) { }

	// RVA: 0x158833C Offset: 0x158833C VA: 0x158833C
	public bool TestDelLoading(uint ticket) { }

	// RVA: 0x15889A4 Offset: 0x15889A4 VA: 0x15889A4
	public bool TestUnloadLoading(uint ticket) { }

	// RVA: 0x1588DB4 Offset: 0x1588DB4 VA: 0x1588DB4
	private void Update() { }

	// RVA: 0x1589000 Offset: 0x1589000 VA: 0x1589000
	public void UnloadLoadingTest() { }

	// RVA: 0x15894DC Offset: 0x15894DC VA: 0x15894DC
	public void TestDelWhileAsyncLoading() { }

	// RVA: 0x15894E4 Offset: 0x15894E4 VA: 0x15894E4
	public void TestCancelDependent() { }

	// RVA: 0x1589008 Offset: 0x1589008 VA: 0x1589008
	private void AsyncStartAll(ResourceManagerTests.TestMode tm) { }

	// RVA: 0x15894EC Offset: 0x15894EC VA: 0x15894EC
	private void OnLoadOver(uint ticket, bool succeed, Object obj) { }

	// RVA: 0x1589618 Offset: 0x1589618 VA: 0x1589618
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TestMode // TypeDefIndex: 903
{

	// Fields
	public int value__; // 0x0
	public const ResourceManagerTests.TestMode TestDelLoading = 0;
	public const ResourceManagerTests.TestMode TestUnloadLoading = 1;
	public const ResourceManagerTests.TestMode TestCancelDependent = 2;
}
