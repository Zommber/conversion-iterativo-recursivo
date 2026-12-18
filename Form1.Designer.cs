#nullable enable
namespace RecursividadCSharp;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private Panel menuPanel = null!, contentPanel = null!;
    private Label brandLabel = null!, titleLabel = null!, descriptionLabel = null!, inputLabel = null!, targetLabel = null!, scenarioLabel = null!, statusLabel = null!;
    private ListBox exerciseList = null!;
    private TextBox inputBox = null!, targetBox = null!;
    private ComboBox scenarioBox = null!;
    private Button runButton = null!, measureButton = null!;
    private RichTextBox resultBox = null!;
    private DataGridView mazeGrid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        menuPanel = new Panel();
        contentPanel = new Panel();
        brandLabel = new Label();
        titleLabel = new Label();
        descriptionLabel = new Label();
        inputLabel = new Label();
        targetLabel = new Label();
        scenarioLabel = new Label();
        statusLabel = new Label();
        exerciseList = new ListBox();
        inputBox = new TextBox();
        targetBox = new TextBox();
        scenarioBox = new ComboBox();
        runButton = new Button();
        measureButton = new Button();
        resultBox = new RichTextBox();
        mazeGrid = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)mazeGrid).BeginInit();
        SuspendLayout();
        menuPanel.Dock = DockStyle.Left;
        menuPanel.Width = 220;
        menuPanel.BackColor = Color.FromArgb(25, 43, 61);
        brandLabel.Text = "UNIDAD 2\nRecursividad";
        brandLabel.ForeColor = Color.White;
        brandLabel.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        brandLabel.Location = new Point(18, 24);
        brandLabel.Size = new Size(188, 75);
        exerciseList.Location = new Point(12, 118);
        exerciseList.Size = new Size(196, 246);
        exerciseList.Font = new Font("Segoe UI", 11F);
        exerciseList.BackColor = Color.FromArgb(37, 58, 78);
        exerciseList.ForeColor = Color.White;
        exerciseList.BorderStyle = BorderStyle.None;
        exerciseList.ItemHeight = 31;
        exerciseList.IntegralHeight = false;
        menuPanel.Controls.Add(exerciseList);
        menuPanel.Controls.Add(brandLabel);
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.BackColor = Color.FromArgb(246, 248, 251);
        titleLabel.Location = new Point(24, 20);
        titleLabel.Size = new Size(750, 47);
        titleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        titleLabel.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(25, 43, 61);
        descriptionLabel.Location = new Point(26, 73);
        descriptionLabel.Size = new Size(735, 52);
        descriptionLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        descriptionLabel.Font = new Font("Segoe UI", 11F);
        descriptionLabel.ForeColor = Color.FromArgb(65, 82, 101);
        inputLabel.Location = new Point(26, 130);
        inputLabel.Size = new Size(320, 24);
        inputLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        inputBox.Location = new Point(26, 158);
        inputBox.Size = new Size(350, 30);
        inputBox.Font = new Font("Segoe UI", 12F);
        targetLabel.Location = new Point(408, 130);
        targetLabel.Size = new Size(130, 24);
        targetLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        targetBox.Location = new Point(408, 158);
        targetBox.Size = new Size(120, 30);
        targetBox.Font = new Font("Segoe UI", 12F);
        scenarioLabel.Location = new Point(26, 130);
        scenarioLabel.Size = new Size(250, 24);
        scenarioLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        scenarioBox.Location = new Point(26, 158);
        scenarioBox.Size = new Size(250, 30);
        scenarioBox.Font = new Font("Segoe UI", 11F);
        scenarioBox.DropDownStyle = ComboBoxStyle.DropDownList;
        runButton.Location = new Point(26, 207);
        runButton.Size = new Size(148, 40);
        runButton.Text = "Ejecutar";
        runButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        runButton.BackColor = Color.FromArgb(0, 115, 125);
        runButton.ForeColor = Color.White;
        runButton.FlatStyle = FlatStyle.Flat;
        runButton.FlatAppearance.BorderSize = 0;
        measureButton.Location = new Point(186, 207);
        measureButton.Size = new Size(194, 40);
        measureButton.Text = "Medir profundidades";
        measureButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        measureButton.BackColor = Color.FromArgb(218, 230, 237);
        measureButton.ForeColor = Color.FromArgb(25, 43, 61);
        measureButton.FlatStyle = FlatStyle.Flat;
        measureButton.FlatAppearance.BorderSize = 0;
        resultBox.Location = new Point(26, 263);
        resultBox.Size = new Size(748, 395);
        resultBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        resultBox.ReadOnly = true;
        resultBox.Font = new Font("Consolas", 11F);
        resultBox.BackColor = Color.White;
        resultBox.ForeColor = Color.FromArgb(25, 43, 61);
        resultBox.BorderStyle = BorderStyle.FixedSingle;
        mazeGrid.Location = new Point(26, 371);
        mazeGrid.Size = new Size(748, 287);
        mazeGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        mazeGrid.AllowUserToAddRows = false;
        mazeGrid.AllowUserToDeleteRows = false;
        mazeGrid.AllowUserToResizeColumns = false;
        mazeGrid.AllowUserToResizeRows = false;
        mazeGrid.ReadOnly = true;
        mazeGrid.RowHeadersVisible = false;
        mazeGrid.ColumnHeadersVisible = false;
        mazeGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        mazeGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        mazeGrid.BackgroundColor = Color.White;
        mazeGrid.BorderStyle = BorderStyle.FixedSingle;
        mazeGrid.Visible = false;
        statusLabel.Location = new Point(26, 675);
        statusLabel.Size = new Size(740, 24);
        statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        statusLabel.Font = new Font("Segoe UI", 9F);
        statusLabel.ForeColor = Color.FromArgb(65, 82, 101);
        contentPanel.Controls.AddRange(new Control[] { titleLabel, descriptionLabel, inputLabel, inputBox, targetLabel, targetBox, scenarioLabel, scenarioBox, runButton, measureButton, resultBox, mazeGrid, statusLabel });
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1018, 710);
        MinimumSize = new Size(900, 620);
        Text = "Recursividad en C#";
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(contentPanel);
        Controls.Add(menuPanel);
        ((System.ComponentModel.ISupportInitialize)mazeGrid).EndInit();
        ResumeLayout(false);
    }
}

