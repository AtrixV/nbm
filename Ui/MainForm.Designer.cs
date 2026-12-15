using System.Drawing;
using System.Windows.Forms;

public partial class MainForm
{
  private DateTimePicker dateFrom = null!;
  private DateTimePicker dateTo = null!;
  private ComboBox currencyBox = null!;
  private Button showButton = null!;
  private Button monthButton = null!;
  private DataGridView ratesGrid = null!;
  private Label emptyStateLabel = null!;
  private ToolStripStatusLabel recordsLabel = null!;
  private ToolStripStatusLabel databaseLabel = null!;
  private ToolStripProgressBar progressBar = null!;

  private void InitializeComponent()
  {
    dateFrom = CreateDatePicker();
    dateTo = CreateDatePicker();
    currencyBox = new ComboBox
    {
      DropDownStyle = ComboBoxStyle.DropDownList,
      Dock = DockStyle.Bottom
    };

    showButton = new Button
    {
      Text = "Показать",
      Width = 120,
      Height = 30,
      Anchor = AnchorStyles.Left | AnchorStyles.Bottom
    };
    showButton.Click += ShowButton_Click;

    monthButton = new Button
    {
      Text = "Загрузить за месяц",
      Width = 155,
      Height = 30,
      Anchor = AnchorStyles.Left | AnchorStyles.Bottom
    };
    monthButton.Click += MonthButton_Click;

    var filterLayout = new FlowLayoutPanel
    {
      Dock = DockStyle.Fill,
      WrapContents = false,
      AutoScroll = true,
      Padding = new Padding(8, 8, 8, 0)
    };
    filterLayout.Controls.Add(CreateFilterField("Дата с", dateFrom, 170));
    filterLayout.Controls.Add(CreateFilterField("Дата по", dateTo, 170));
    filterLayout.Controls.Add(CreateFilterField("Валюта", currencyBox, 190));
    filterLayout.Controls.Add(showButton);
    filterLayout.Controls.Add(monthButton);
    showButton.Margin = new Padding(10, 28, 8, 0);
    monthButton.Margin = new Padding(4, 28, 8, 0);

    var filterGroup = new GroupBox
    {
      Text = "Фильтр",
      Dock = DockStyle.Fill
    };
    filterGroup.Controls.Add(filterLayout);

    ratesGrid = new DataGridView
    {
      Dock = DockStyle.Fill,
      AllowUserToAddRows = false,
      AllowUserToDeleteRows = false,
      AutoGenerateColumns = false,
      AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
      BackgroundColor = SystemColors.Window,
      BorderStyle = BorderStyle.None,
      MultiSelect = false,
      ReadOnly = true,
      RowHeadersVisible = false,
      SelectionMode = DataGridViewSelectionMode.FullRowSelect
    };
    ratesGrid.Columns.Add(new DataGridViewTextBoxColumn
    {
      Name = "Date",
      HeaderText = "Дата",
      DataPropertyName = nameof(RateGridRow.Date),
      FillWeight = 16,
      DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }
    });
    ratesGrid.Columns.Add(new DataGridViewTextBoxColumn
    {
      Name = "Code",
      HeaderText = "Код",
      DataPropertyName = nameof(RateGridRow.Code),
      FillWeight = 14
    });
    ratesGrid.Columns.Add(new DataGridViewTextBoxColumn
    {
      Name = "Name",
      HeaderText = "Название",
      DataPropertyName = nameof(RateGridRow.Name),
      FillWeight = 34
    });
    ratesGrid.Columns.Add(new DataGridViewTextBoxColumn
    {
      Name = "Nominal",
      HeaderText = "Номинал",
      DataPropertyName = nameof(RateGridRow.Nominal),
      FillWeight = 16,
      DefaultCellStyle = new DataGridViewCellStyle
      {
        Alignment = DataGridViewContentAlignment.MiddleRight
      }
    });
    ratesGrid.Columns.Add(new DataGridViewTextBoxColumn
    {
      Name = "Rate",
      HeaderText = "Курс",
      DataPropertyName = nameof(RateGridRow.Rate),
      FillWeight = 20,
      DefaultCellStyle = new DataGridViewCellStyle
      {
        Alignment = DataGridViewContentAlignment.MiddleRight,
        Format = "0.######"
      }
    });

    emptyStateLabel = new Label
    {
      Dock = DockStyle.Fill,
      Text = "Нет данных за выбранный период. Нажмите «Загрузить за месяц».",
      TextAlign = ContentAlignment.MiddleCenter,
      BackColor = SystemColors.Window,
      ForeColor = SystemColors.GrayText,
      Visible = true
    };

    var gridPanel = new Panel { Dock = DockStyle.Fill };
    gridPanel.Controls.Add(ratesGrid);
    gridPanel.Controls.Add(emptyStateLabel);
    emptyStateLabel.BringToFront();

    recordsLabel = new ToolStripStatusLabel("Записей: 0");
    databaseLabel = new ToolStripStatusLabel("Данные в базе: проверка...")
    {
      Spring = true,
      TextAlign = ContentAlignment.MiddleLeft
    };
    progressBar = new ToolStripProgressBar
    {
      Minimum = 0,
      Maximum = 31,
      Value = 0,
      Width = 150,
      Visible = false
    };

    var statusStrip = new StatusStrip { Dock = DockStyle.Fill };
    statusStrip.Items.Add(recordsLabel);
    statusStrip.Items.Add(databaseLabel);
    statusStrip.Items.Add(progressBar);

    var layout = new TableLayoutPanel
    {
      Dock = DockStyle.Fill,
      ColumnCount = 1,
      RowCount = 3
    };
    layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
    layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
    layout.Controls.Add(filterGroup, 0, 0);
    layout.Controls.Add(gridPanel, 0, 1);
    layout.Controls.Add(statusStrip, 0, 2);

    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(1000, 620);
    MinimumSize = new Size(900, 500);
    StartPosition = FormStartPosition.CenterScreen;
    Text = "Курсы валют НБМ";
    Controls.Add(layout);
    Load += MainForm_Load;
  }

  private static DateTimePicker CreateDatePicker()
  {
    return new DateTimePicker
    {
      Dock = DockStyle.Bottom,
      Format = DateTimePickerFormat.Custom,
      CustomFormat = "dd.MM.yyyy",
      Value = DateTime.Today
    };
  }

  private static Panel CreateFilterField(string labelText, Control control, int width)
  {
    var field = new Panel
    {
      Width = width,
      Height = 68,
      Margin = new Padding(4, 0, 4, 0)
    };
    field.Controls.Add(new Label
    {
      Text = labelText,
      Dock = DockStyle.Top,
      Height = 24
    });
    field.Controls.Add(control);
    return field;
  }
}
