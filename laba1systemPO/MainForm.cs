using System.Diagnostics;
using System.Timers;

namespace laba1systemPO;

public partial class MainForm : Form
{
	private IProcessProvider _processProvider;
	private ProcessData[] _processesData = new ProcessData[0];
	private List<ThreadData> _selectedThreads = new List<ThreadData>();
    public MainForm(IProcessProvider processProvider)
    {
		_processProvider = processProvider;

		InitializeComponent();	
        this.MinimumSize = new System.Drawing.Size(500, 400);

		SetupDataGrid();	
		UpdateGrid();
		_updateButton.Click += (obj, args) => UpdateGrid();
		_displayGrid.CellMouseClick += ShowThreads;
		_displayGrid.CellMouseDoubleClick += closeThreads;
	}

	private void closeThreads(object? sender, DataGridViewCellMouseEventArgs e)
	{
		RemoveOldThreads();
	}

	private void ShowThreads(object? sender, DataGridViewCellMouseEventArgs eventArgs)
	{
		if (eventArgs.RowIndex <= 0)
			return;

		DataGridViewRow clickedRow = _displayGrid.Rows[eventArgs.RowIndex];

		if (!Int32.TryParse((string)clickedRow.Cells["ID"].Value, out int processId))
			return;
		//MessageBox.Show(_selectedProcessId.ToString());
		ProcessData? selectedProcess = null;
		foreach (var process in _processesData)
		{
			if (process.ID == processId)
			{
				selectedProcess = process;
				break;
			}
		}
		if (selectedProcess == null)
			return;

		AddThreads(selectedProcess);
	}

	private void SetupDataGrid()
	{
		this._displayGrid.ColumnCount = 5;

		_displayGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
		_displayGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

		_displayGrid.GridColor = Color.Black;

		_displayGrid.Columns[0].Name = "Name";
		_displayGrid.Columns[1].Name = "Memory";
		_displayGrid.Columns[2].Name = "ID";
		_displayGrid.Columns[3].Name = "User";
		_displayGrid.Columns[4].Name = "Priority";

		for (int i = 0; i < 5;i++)
			_displayGrid.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;

		_displayGrid.SelectionMode =
			DataGridViewSelectionMode.FullRowSelect;
		_displayGrid.MultiSelect = false;
		_displayGrid.ReadOnly = true;

	}

	private void UpdateGrid()
	{
		_processesData = _processProvider.GetProcessData();
		this._processCountLabel.Text = "Процессов: " + _processesData.Length;
		UpdateGridDisplay();
	}

	private void AddThreads(ProcessData selectedProcess)
	{
		RemoveOldThreads();

		int rowIndex = -1;
		foreach (DataGridViewRow row in _displayGrid.Rows)
		{
			if (Int32.Parse((string)row.Cells["ID"].Value) == selectedProcess.ID)
			{
				rowIndex = row.Index;
				break;
			}
		}
		if (rowIndex < 0)
			return;

		foreach (var thread in selectedProcess.Threads)
		{
			string[] threadRow = new string[5];
			threadRow[0] = thread.Name;
			threadRow[2] = thread.Id.ToString();
			threadRow[4] = thread.Priority.ToString();
			_displayGrid.Rows.Insert(rowIndex+1,threadRow);

			_selectedThreads.Add(thread);
		}
	}

	private void RemoveOldThreads()
	{
		foreach (var thread in _selectedThreads)
		{
			foreach (DataGridViewRow row in _displayGrid.Rows)
			{
				string rowName = (string)row.Cells["Name"].Value;
				if (!Int32.TryParse((string)row.Cells["ID"].Value, out int rowId))
					continue;

				if (thread.Name.Equals(rowName) && thread.Id == rowId)
				{
					_displayGrid.Rows.Remove(row);
					break;
				}
			}
		}
		_selectedThreads.Clear();
	}
	private void UpdateGridDisplay()
	{
		_displayGrid.Rows.Clear();

		foreach (var process in _processesData)
		{
			string[] row = new string[5];
			row[0] = process.ProcessName;
			row[1] = process.GetFormattedMemory();
			row[2] = process.ID.ToString();
			row[3] = process.UserName;
			row[4] = process.Priority.ToString();
			_displayGrid.Rows.Add(row);
		}
	}
}
