using System;
using System.Drawing;
using System.Windows.Forms;

namespace SpecialistJournal
{
    public class RecordEditForm : Form
    {
        private TextBox txtStudent, txtGroup, txtDate, txtSpec, txtTopic, txtDyn;
        public SessionRecord Record { get; private set; }

        public RecordEditForm() : this(null) { }

        public RecordEditForm(SessionRecord existing)
        {
            this.Text = existing == null ? "Добавить запись в журнал" : "Редактировать запись";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int y = 20;
            txtStudent = AddField("ФИО учащегося:", ref y, 150, 220, existing?.StudentName);
            txtGroup = AddField("Группа/Класс:", ref y, 150, 220, existing?.Group);
            txtDate = AddField("Дата (дд.мм.гггг):", ref y, 150, 220, existing?.Date);
            txtSpec = AddField("Специалист:", ref y, 150, 220, existing?.SpecialistType);
            txtTopic = AddField("Тема занятия:", ref y, 150, 220, existing?.Topic);
            txtDyn = AddField("Динамика/Результат:", ref y, 150, 220, existing?.Dynamics);

            var btnOk = new Button { Text = "ОК", DialogResult = DialogResult.None, Location = new Point(120, y + 10), Size = new Size(80, 30) };
            var btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Location = new Point(220, y + 10), Size = new Size(80, 30) };
            btnOk.Click += BtnOk_Click;

            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
            this.CancelButton = btnCancel;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudent.Text))
            {
                MessageBox.Show("ФИО учащегося обязательно для заполнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudent.Focus();
                return;
            }

            // Валидация формата даты
            DateTime parsedDate;
            if (!DateTime.TryParse(txtDate.Text.Trim(), out parsedDate))
            {
                MessageBox.Show("Некорректный формат даты. Используйте формат дд.мм.гггг (например, 15.11.2026).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDate.Focus();
                return;
            }

            Record = new SessionRecord
            {
                StudentName = txtStudent.Text.Trim(),
                Group = txtGroup.Text.Trim(),
                Date = parsedDate.ToString("dd.MM.yyyy"), // Сохраняем в едином формате
                SpecialistType = txtSpec.Text.Trim(),
                Topic = txtTopic.Text.Trim(),
                Dynamics = txtDyn.Text.Trim()
            };
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private TextBox AddField(string label, ref int y, int labelWidth, int inputWidth, string value)
        {
            var lbl = new Label { Text = label, Location = new Point(10, y + 3), AutoSize = true };
            var txt = new TextBox { Location = new Point(labelWidth + 15, y), Size = new Size(inputWidth, 20), Text = value ?? "" };
            this.Controls.Add(lbl);
            this.Controls.Add(txt);
            y += 35;
            return txt;
        }
    }
}