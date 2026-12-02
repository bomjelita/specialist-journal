using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpecialistJournal
{
    public partial class MainForm : Form
    {
        private DataGridView dataGridView;
        private Button btnAdd, btnEdit, btnDelete, btnSearch, btnRefresh;
        private TextBox txtSearch;

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
            LoadData();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Заглушка, если Visual Studio добавит обработчик автоматически
        }

        private void SetupUI()
        {
            this.Text = "Журнал работы специалиста — МБОУ С(К)ШИ № 39";
            this.Size = new Size(1050, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Таблица
            dataGridView = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(1010, 450),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoGenerateColumns = false
            };

            // Настройка колонок
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStudent",
                HeaderText = "ФИО учащегося",
                DataPropertyName = "StudentName"
            });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colGroup",
                HeaderText = "Группа/Класс",
                DataPropertyName = "Group"
            });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDate",
                HeaderText = "Дата",
                DataPropertyName = "Date"
            });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSpec",
                HeaderText = "Специалист",
                DataPropertyName = "SpecialistType"
            });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTopic",
                HeaderText = "Тема занятия",
                DataPropertyName = "Topic"
            });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDyn",
                HeaderText = "Динамика/Результат",
                DataPropertyName = "Dynamics"
            });

            // Кнопки
            btnAdd = new Button { Text = "Добавить", Location = new Point(10, 10), Size = new Size(110, 30) };
            btnEdit = new Button { Text = "Редактировать", Location = new Point(130, 10), Size = new Size(120, 30) };
            btnDelete = new Button { Text = "Удалить", Location = new Point(260, 10), Size = new Size(100, 30) };
            btnRefresh = new Button { Text = "Обновить", Location = new Point(370, 10), Size = new Size(100, 30) };

            txtSearch = new TextBox { Location = new Point(480, 13), Size = new Size(350, 20) };
            btnSearch = new Button { Text = "Поиск", Location = new Point(840, 10), Size = new Size(100, 30) };

            // Настройка якорей (Anchor) для корректного масштабирования при изменении размера окна
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // События
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();
            btnSearch.Click += BtnSearch_Click;

            // Добавляем элементы на форму
            this.Controls.Add(dataGridView);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnEdit);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnSearch);
        }

        private void LoadData()
        {
            var records = JournalLogic.GetAllRecords();
            dataGridView.DataSource = null;
            dataGridView.DataSource = records;

            // Индикация пустого списка
            if (records.Count == 0)
            {
                MessageBox.Show("Журнал пуст. Добавьте первую запись, нажав кнопку 'Добавить'.",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new RecordEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        JournalLogic.AddRecord(form.Record);
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;
            int index = dataGridView.CurrentRow.Index;
            var records = JournalLogic.GetAllRecords();
            if (index < 0 || index >= records.Count) return;

            using (var form = new RecordEditForm(records[index]))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        JournalLogic.UpdateRecord(index, form.Record);
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;
            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                JournalLogic.DeleteRecord(dataGridView.CurrentRow.Index);
                LoadData();
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim();

            // Обработка пустого поиска
            if (string.IsNullOrWhiteSpace(query))
            {
                LoadData();
                return;
            }

            dataGridView.DataSource = null;
            dataGridView.DataSource = JournalLogic.SearchRecords(query);
        }
    }
}