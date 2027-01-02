namespace QuanLyLichGia_Moi;

public sealed class MainForm : Form
{
    private readonly TextBox txtBranch = new();
    private readonly TextBox txtProduct = new();
    private readonly DateTimePicker dtStart = new();
    private readonly DateTimePicker dtEnd = new();
    private readonly CheckBox chkOpenEnded = new();
    private readonly NumericUpDown numPrice = new();
    private readonly DataGridView grid = new();
    private readonly TextBox txtSearchBranch = new();
    private readonly TextBox txtSearchProduct = new();
    private readonly DateTimePicker dtSearch = new();
    private readonly Label lblResult = new();
    private int selectedId;
    private bool refreshing;
    private readonly Button addButton = Button("Thêm lịch", Color.SeaGreen);
    private readonly Button editButton = Button("Lưu sửa", Color.SteelBlue);

    public MainForm()
    {
        Text = "QUẢN LÝ VÀ KIỂM TRA CHỒNG LẤN LỊCH GIÁ BÁN";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1050, 680);
        Size = new Size(1250, 800);
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);

        PriceStore.Initialize();
        BuildUi();
        RefreshGrid();
        ClearFields();
    }

    private void BuildUi()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 55,
            BackColor = Color.FromArgb(18, 75, 120)
        };
        header.Controls.Add(new Label
        {
            Text = "QUẢN LÝ LỊCH GIÁ BÁN THEO CHI NHÁNH VÀ THỜI GIAN",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 15, FontStyle.Bold)
        });

        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 3,
            BackColor = BackColor
        };
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 245));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));

        body.Controls.Add(BuildInputGroup(), 0, 0);
        body.Controls.Add(BuildGridGroup(), 0, 1);
        body.Controls.Add(BuildSearchGroup(), 0, 2);

        Controls.Add(body);
        Controls.Add(header);
    }

    private Control BuildInputGroup()
    {
        var group = new GroupBox
        {
            Text = "THÔNG TIN LỊCH GIÁ",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            BackColor = Color.White
        };

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(6)
        };
        for (int i = 0; i < 4; i++)
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        txtBranch.PlaceholderText = "Ví dụ: CN01";
        txtProduct.PlaceholderText = "Ví dụ: SP01";
        ConfigureDate(dtStart);
        ConfigureDate(dtEnd);

        numPrice.Minimum = 1;
        numPrice.Maximum = 1000000000;
        numPrice.DecimalPlaces = 0;
        numPrice.ThousandsSeparator = true;
        numPrice.Dock = DockStyle.Fill;

        table.Controls.Add(Field("Mã chi nhánh", txtBranch), 0, 0);
        table.Controls.Add(Field("Mã sản phẩm", txtProduct), 1, 0);
        table.Controls.Add(Field("Thời điểm bắt đầu", dtStart), 2, 0);
        table.Controls.Add(Field("Thời điểm kết thúc", dtEnd), 3, 0);
        table.Controls.Add(Field("Giá bán (VNĐ)", numPrice), 0, 1);

        chkOpenEnded.Text = "Không có thời điểm kết thúc (NULL)";
        chkOpenEnded.AutoSize = true;
        chkOpenEnded.Anchor = AnchorStyles.Left;
        chkOpenEnded.CheckedChanged += (_, _) => dtEnd.Enabled = !chkOpenEnded.Checked;
        var checkPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5, 8, 0, 0) };
        checkPanel.Controls.Add(chkOpenEnded);
        table.Controls.Add(checkPanel, 1, 1);
        table.SetColumnSpan(checkPanel, 3);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            Padding = new Padding(0, 3, 0, 0)
        };
        var save = addButton;
        var edit = editButton;
        var clear = Button("Làm mới", Color.SteelBlue);
        var delete = Button("Xóa lịch", Color.Firebrick);
        save.Click += (_, _) => SaveItem(false);
        edit.Click += (_, _) => SaveItem(true);
        clear.Click += (_, _) => ClearFields();
        delete.Click += (_, _) => DeleteItem();
        buttons.WrapContents = true;
        buttons.Controls.AddRange(new Control[] { save, edit, clear, delete });
        table.Controls.Add(buttons, 0, 2);
        table.SetColumnSpan(buttons, 4);

        group.Controls.Add(table);
        return group;
    }

    private Control BuildGridGroup()
    {
        var group = new GroupBox
        {
            Text = "DANH SÁCH LỊCH GIÁ",
            Dock = DockStyle.Fill,
            Padding = new Padding(8),
            BackColor = Color.White
        };

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.RowHeadersWidth = 32;
        grid.RowTemplate.Height = 30;
        grid.ColumnHeadersHeight = 36;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(220, 235, 247);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        grid.SelectionChanged += (_, _) => SelectGridRow();
        group.Controls.Add(grid);
        return group;
    }

    private Control BuildSearchGroup()
    {
        var group = new GroupBox
        {
            Text = "TRA CỨU GIÁ TẠI THỜI ĐIỂM BÁN",
            Dock = DockStyle.Fill,
            Padding = new Padding(8),
            BackColor = Color.White
        };

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 2,
            Padding = new Padding(5)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        txtSearchBranch.Text = "CN01";
        txtSearchProduct.Text = "SP01";
        ConfigureDate(dtSearch);
        dtSearch.Value = DateTime.Now;

        var search = Button("Kiểm tra giá", Color.DarkOrange);
        search.Click += (_, _) => SearchPrice();

        table.Controls.Add(Field("Mã chi nhánh", txtSearchBranch), 0, 0);
        table.Controls.Add(Field("Mã sản phẩm", txtSearchProduct), 1, 0);
        table.Controls.Add(Field("Thời điểm tra cứu", dtSearch), 2, 0);
        search.Anchor = AnchorStyles.Left;
        table.Controls.Add(search, 3, 0);

        lblResult.Text = "Nhập thông tin và nhấn Kiểm tra giá.";
        lblResult.Dock = DockStyle.Fill;
        lblResult.TextAlign = ContentAlignment.MiddleLeft;
        table.Controls.Add(lblResult, 0, 1);
        table.SetColumnSpan(lblResult, 4);

        group.Controls.Add(table);
        return group;
    }

    private static void ConfigureDate(DateTimePicker picker)
    {
        picker.Format = DateTimePickerFormat.Custom;
        picker.CustomFormat = "dd/MM/yyyy HH:mm";
        picker.Dock = DockStyle.Fill;
        picker.Margin = new Padding(3, 5, 8, 3);
    }

    private static Control Field(string title, Control input)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(3),
            Padding = new Padding(2)
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        input.Dock = DockStyle.Fill;
        panel.Controls.Add(input, 0, 1);
        return panel;
    }

    private static Button Button(string title, Color color) => new()
    {
        Text = title,
        Width = 115,
        Height = 32,
        BackColor = color,
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        UseVisualStyleBackColor = false,
        Margin = new Padding(4)
    };

    private void RefreshGrid()
    {
        refreshing = true;
        grid.DataSource = PriceStore.GetAll().Select(x => new
        {
            x.Id,
            ChiNhanh = x.BranchCode,
            SanPham = x.ProductCode,
            BatDau = x.StartTime.ToString("dd/MM/yyyy HH:mm"),
            KetThuc = x.EndTime?.ToString("dd/MM/yyyy HH:mm") ?? "Không giới hạn",
            GiaBan = x.Price.ToString("N0") + " đ"
        }).ToList();

        if (grid.Columns["Id"] != null)
            grid.Columns["Id"].Visible = false;
        grid.CurrentCell = null;
        grid.ClearSelection();
        refreshing = false;
    }

    private void SelectGridRow()
    {
        if (refreshing || grid.SelectedRows.Count == 0) return;
        object? idValue = grid.SelectedRows[0].Cells["Id"].Value;
        if (idValue == null) return;

        selectedId = Convert.ToInt32(idValue);
        var item = PriceStore.GetAll().FirstOrDefault(x => x.Id == selectedId);
        if (item == null) return;

        txtBranch.Text = item.BranchCode;
        txtProduct.Text = item.ProductCode;
        dtStart.Value = item.StartTime;
        chkOpenEnded.Checked = item.EndTime == null;
        if (item.EndTime.HasValue) dtEnd.Value = item.EndTime.Value;
        numPrice.Value = Math.Clamp(item.Price, numPrice.Minimum, numPrice.Maximum);
    }

    private void SaveItem(bool editing)
    {
        if (editing && selectedId == 0)
        {
            MessageBox.Show("Vui lòng chọn lịch giá cần sửa trong bảng.");
            return;
        }
        var item = new PriceSchedule
        {
            Id = editing ? selectedId : 0,
            BranchCode = txtBranch.Text.Trim().ToUpperInvariant(),
            ProductCode = txtProduct.Text.Trim().ToUpperInvariant(),
            StartTime = dtStart.Value,
            EndTime = chkOpenEnded.Checked ? null : dtEnd.Value,
            Price = numPrice.Value
        };

        try
        {
            PriceStore.Save(item);
            MessageBox.Show("Đã lưu lịch giá thành công. Không phát hiện chồng lấn.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshGrid();
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể lưu lịch giá",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void DeleteItem()
    {
        if (selectedId == 0)
        {
            MessageBox.Show("Vui lòng chọn một lịch giá trong bảng.");
            return;
        }

        if (MessageBox.Show("Bạn có chắc muốn xóa lịch giá đang chọn?",
            "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            PriceStore.Delete(selectedId);
            RefreshGrid();
            ClearFields();
            MessageBox.Show("Đã xóa lịch giá.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể xóa lịch giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ClearFields()
    {
        selectedId = 0;
        txtBranch.Clear();
        txtProduct.Clear();
        dtStart.Value = DateTime.Now;
        dtEnd.Value = DateTime.Now.AddHours(1);
        chkOpenEnded.Checked = false;
        numPrice.Value = 1;
        grid.CurrentCell = null;
        grid.ClearSelection();
        selectedId = 0;
    }

    private void SearchPrice()
    {
        var found = PriceStore.FindEffective(
            txtSearchBranch.Text.Trim(),
            txtSearchProduct.Text.Trim(),
            dtSearch.Value);

        if (found.Count == 0)
        {
            lblResult.ForeColor = Color.DarkRed;
            lblResult.Text = "KẾT QUẢ: Không có giá hiệu lực. Báo thiếu giá và dừng chốt.";
        }
        else if (found.Count == 1)
        {
            lblResult.ForeColor = Color.DarkGreen;
            lblResult.Text = $"KẾT QUẢ: Giá hợp lệ duy nhất = {found[0].Price:N0} đ.";
        }
        else
        {
            lblResult.ForeColor = Color.DarkRed;
            lblResult.Text = $"KẾT QUẢ: Có {found.Count} lịch cùng hiệu lực. DỪNG CHỐT VÀ KIỂM TRA DỮ LIỆU!";
        }
    }
}
