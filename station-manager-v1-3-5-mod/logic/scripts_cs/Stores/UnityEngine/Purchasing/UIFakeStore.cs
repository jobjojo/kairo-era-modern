using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.UI;

namespace UnityEngine.Purchasing;

internal class UIFakeStore : FakeStore
{
	protected class DialogRequest
	{
		public string QueryText;

		public string OkayButtonText;

		public string CancelButtonText;

		public List<string> Options;

		public Action<bool, int> Callback;
	}

	protected class LifecycleNotifier : MonoBehaviour
	{
		public Action OnDestroyCallback;

		private void OnDestroy()
		{
		}
	}

	private DialogRequest m_CurrentDialog;

	private int m_LastSelectedDropdownIndex;

	private GameObject UIFakeStoreCanvasPrefab;

	private Canvas m_Canvas;

	private GameObject m_EventSystem;

	private string m_ParentGameObjectPath;

	protected override bool StartUI<T>(object model, DialogType dialogType, Action<bool, T> callback)
	{
		return false;
	}

	private bool StartUI(string queryText, string okayButtonText, string cancelButtonText, List<string> options, Action<bool, int> callback)
	{
		return false;
	}

	private void InstantiateDialog()
	{
	}

	private string CreatePurchaseQuestion(ProductDefinition definition)
	{
		return null;
	}

	private string CreateRetrieveProductsQuestion(ReadOnlyCollection<ProductDefinition> definitions)
	{
		return null;
	}

	private Button GetOkayButton()
	{
		return null;
	}

	private Button GetCancelButton()
	{
		return null;
	}

	private GameObject GetCancelButtonGameObject()
	{
		return null;
	}

	private Text GetOkayButtonText()
	{
		return null;
	}

	private Text GetCancelButtonText()
	{
		return null;
	}

	private Dropdown GetDropdown()
	{
		return null;
	}

	private GameObject GetDropdownContainerGameObject()
	{
		return null;
	}

	private void OkayButtonClicked()
	{
	}

	private void CancelButtonClicked()
	{
	}

	private void DropdownValueChanged(int selectedItem)
	{
	}

	private void CloseDialog()
	{
	}

	public bool IsShowingDialog()
	{
		return false;
	}
}
