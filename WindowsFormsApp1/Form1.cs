using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private List<Project> projects = new List<Project>();
        private List<Task> tasks = new List<Task>();
        private List<Employee> employees = new List<Employee>();
        public Form1()
        {
            InitializeComponent();
            LoadData();
            SetupInterface();
        }
        private void SetupInterface()
        {
            // Настройка названий вкладок
            tabPage1.Text = "Проекты";
            tabPage2.Text = "Задачи";
            tabPage3.Text = "Сотрудники";
            tabPage4.Text = "Отчеты";
            // Настройка кнопок
            button1.Text = "Добавить";
            button2.Text = "Удалить";
            button3.Text = "Редактировать";
            button4.Text = "Обновить";
            button5.Text = "Добавить";
            button6.Text = "Удалить";
            button7.Text = "Редактировать";
            button8.Text = "Обновить";
            button9.Text = "Добавить";
            button10.Text = "Удалить";
            button11.Text = "Редактировать";
            button12.Text = "Обновить отчеты";
            textBox1.Text = "Поиск...";
            textBox1.ForeColor = Color.Gray;
            comboBox1.Text = "Все проекты";
        }
        private void LoadData()
        {
            // Загрузка тестовых данных
            if (employees.Count == 0)
            {
                employees.Add(new Employee { Id = 1, Name = "Иван Петров", Position = "Менеджер" });
                employees.Add(new Employee { Id = 2, Name = "Мария Сидорова", Position = "Разработчик" });
                employees.Add(new Employee { Id = 3, Name = "Алексей Козлов", Position = "Дизайнер" });
            }
            if (projects.Count == 0)
            {
                projects.Add(new Project { Id = 1, Name = "Разработка сайта", Status = "В работе", Manager = "Иван Петров" });
                projects.Add(new Project { Id = 2, Name = "Мобильное приложение", Status = "Запланирован", Manager = "Иван Петров" });
            }
            if (tasks.Count == 0)
            {
                tasks.Add(new Task { Id = 1, Title = "Дизайн главной страницы", Project = "Разработка сайта", Assignee = "Алексей Козлов", Status = "В работе", Progress = 75 });
                tasks.Add(new Task { Id = 2, Title = "Разработка API", Project = "Разработка сайта", Assignee = "Мария Сидорова", Status = "Завершена", Progress = 100 });
            }
            // Обновление DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = projects;
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = tasks;
            dataGridView3.DataSource = null;
            dataGridView3.DataSource = employees;
            // Настройка комбобокса
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Все проекты");
            foreach (var project in projects)
            {
                comboBox1.Items.Add(project.Name);
            }
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
            UpdateReports();
        }
        private void UpdateReports()
        {
            // Отчет по проектам
            var projectReports = projects.Select(p => new
            {
                Проект = p.Name,
                Статус = p.Status,
                Менеджер = p.Manager,
                Задач = tasks.Count(t => t.Project == p.Name),
                Завершено = tasks.Count(t => t.Project == p.Name && t.Status == "Завершена")
            }).ToList();

            dataGridView4.DataSource = null;
            dataGridView4.DataSource = projectReports;
            // Отчет по задачам
            var taskReports = tasks.Select(t => new
            {
                Задача = t.Title,
                Проект = t.Project,
                Исполнитель = t.Assignee,
                Статус = t.Status,
                Прогресс = t.Progress + "%"
            }).ToList();
            dataGridView5.DataSource = null;
            dataGridView5.DataSource = taskReports;
        }
        private void SaveData()
        {
            UpdateReports();
        }
        // Проекты
        private void button1_Click(object sender, EventArgs e) // Добавить проект
        {
            using (var form = new InputForm("Добавить проект"))
            {
                form.AddField("Название", "");
                form.AddField("Статус", "В работе");
                form.AddField("Менеджер", employees.First().Name);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var values = form.GetValues();
                    projects.Add(new Project
                    {
                        Id = projects.Count + 1,
                        Name = values[0],
                        Status = values[1],
                        Manager = values[2]
                    });
                    SaveData();
                    LoadData();
                }
            }
        }
        private void button2_Click(object sender, EventArgs e) // Удалить проект
        {
            if (dataGridView1.CurrentRow != null)
            {
                var project = (Project)dataGridView1.CurrentRow.DataBoundItem;
                if (MessageBox.Show($"Удалить проект '{project.Name}'?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    projects.Remove(project);
                    SaveData();
                    LoadData();
                }
            }
        }
        private void button3_Click(object sender, EventArgs e) // Редактировать проект
        {
            if (dataGridView1.CurrentRow != null)
            {
                var project = (Project)dataGridView1.CurrentRow.DataBoundItem;
                using (var form = new InputForm("Редактировать проект"))
                {
                    form.AddField("Название", project.Name);
                    form.AddField("Статус", project.Status);
                    form.AddField("Менеджер", project.Manager);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        var values = form.GetValues();
                        project.Name = values[0];
                        project.Status = values[1];
                        project.Manager = values[2];
                        SaveData();
                        LoadData();
                    }
                }
            }
        }
        private void button4_Click(object sender, EventArgs e) // Обновить проекты
        {
            LoadData();
        }
        private void textBox1_TextChanged(object sender, EventArgs e) // Поиск проектов
        {
            var search = textBox1.Text.ToLower();
            if (search == "поиск...") return;
            var filtered = projects.Where(p =>
                p.Name.ToLower().Contains(search) ||
                p.Status.ToLower().Contains(search) ||
                p.Manager.ToLower().Contains(search)).ToList();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = filtered;
        }
        // Задачи
        private void button5_Click(object sender, EventArgs e) // Добавить задачу
        {
            using (var form = new InputForm("Добавить задачу"))
            {
                form.AddField("Название", "");
                form.AddComboBox("Проект", projects.Select(p => p.Name).ToArray());
                form.AddComboBox("Исполнитель", employees.Select(emp => emp.Name).ToArray());
                form.AddComboBox("Статус", new[] { "Новая", "В работе", "Завершена" });
                form.AddField("Прогресс", "0");
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var values = form.GetValues();
                    tasks.Add(new Task
                    {
                        Id = tasks.Count + 1,
                        Title = values[0],
                        Project = values[1],
                        Assignee = values[2],
                        Status = values[3],
                        Progress = int.Parse(values[4])
                    });
                    SaveData();
                    LoadData();
                }
            }
        }
        private void button6_Click(object sender, EventArgs e) // Удалить задачу
        {
            if (dataGridView2.CurrentRow != null)
            {
                var task = (Task)dataGridView2.CurrentRow.DataBoundItem;
                if (MessageBox.Show($"Удалить задачу '{task.Title}'?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    tasks.Remove(task);
                    SaveData();
                    LoadData();
                }
            }
        }
        private void button7_Click(object sender, EventArgs e) // Редактировать задачу
        {
            if (dataGridView2.CurrentRow != null)
            {
                var task = (Task)dataGridView2.CurrentRow.DataBoundItem;
                using (var form = new InputForm("Редактировать задачу"))
                {
                    form.AddField("Название", task.Title);
                    form.AddComboBox("Проект", projects.Select(p => p.Name).ToArray(), task.Project);
                    form.AddComboBox("Исполнитель", employees.Select(emp => emp.Name).ToArray(), task.Assignee);
                    form.AddComboBox("Статус", new[] { "Новая", "В работе", "Завершена" }, task.Status);
                    form.AddField("Прогресс", task.Progress.ToString());
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        var values = form.GetValues();
                        task.Title = values[0];
                        task.Project = values[1];
                        task.Assignee = values[2];
                        task.Status = values[3];
                        task.Progress = int.Parse(values[4]);
                        SaveData();
                        LoadData();
                    }
                }
            }
        }
        private void button8_Click(object sender, EventArgs e) // Обновить задачи
        {
            LoadData();
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) // Фильтр задач по проекту
        {
            if (comboBox1.SelectedIndex == 0)
            {
                dataGridView2.DataSource = null;
                dataGridView2.DataSource = tasks;
            }
            else
            {
                var projectName = comboBox1.SelectedItem.ToString();
                var filtered = tasks.Where(t => t.Project == projectName).ToList();
                dataGridView2.DataSource = null;
                dataGridView2.DataSource = filtered;
            }
        }
        // Сотрудники
        private void button9_Click(object sender, EventArgs e) // Добавить сотрудника
        {
            using (var form = new InputForm("Добавить сотрудника"))
            {
                form.AddField("ФИО", "");
                form.AddField("Должность", "");
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var values = form.GetValues();
                    employees.Add(new Employee
                    {
                        Id = employees.Count + 1,
                        Name = values[0],
                        Position = values[1]
                    });
                    SaveData();
                    LoadData();
                }
            }
        }
        private void button10_Click(object sender, EventArgs e) // Удалить сотрудника
        {
            if (dataGridView3.CurrentRow != null)
            {
                var employee = (Employee)dataGridView3.CurrentRow.DataBoundItem;
                if (MessageBox.Show($"Удалить сотрудника '{employee.Name}'?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    employees.Remove(employee);
                    SaveData();
                    LoadData();
                }
            }
        }
        private void button11_Click(object sender, EventArgs e) // Редактировать сотрудника
        {
            if (dataGridView3.CurrentRow != null)
            {
                var employee = (Employee)dataGridView3.CurrentRow.DataBoundItem;
                using (var form = new InputForm("Редактировать сотрудника"))
                {
                    form.AddField("ФИО", employee.Name);
                    form.AddField("Должность", employee.Position);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        var values = form.GetValues();
                        employee.Name = values[0];
                        employee.Position = values[1];
                        SaveData();
                        LoadData();
                    }
                }
            }
        }
        // Отчеты
        private void button12_Click(object sender, EventArgs e) // Обновить отчеты
        {
            UpdateReports();
            MessageBox.Show("Отчеты обновлены!");
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateReports();
        }
        // Добавляем недостающие методы для DataGridView
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        // Классы моделей
        public class Project
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Status { get; set; }
            public string Manager { get; set; }
        }
        public class Task
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Project { get; set; }
            public string Assignee { get; set; }
            public string Status { get; set; }
            public int Progress { get; set; }
        }
        public class Employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Position { get; set; }
        }
    }
    // Простая форма для ввода данных
    public class InputForm : Form
    {
        private List<Control> controls = new List<Control>();
        private List<string> values = new List<string>();

        public InputForm(string title)
        {
            this.Text = title;
            this.Size = new Size(300, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
        }
        public void AddField(string label, string defaultValue)
        {
            var y = 20 + controls.Count * 30;

            var lbl = new Label { Text = label, Location = new Point(20, y), Width = 100 };
            var txt = new TextBox { Text = defaultValue, Location = new Point(120, y), Width = 150 };

            controls.Add(lbl);
            controls.Add(txt);
        }
        public void AddComboBox(string label, string[] items, string selected = null)
        {
            var y = 20 + controls.Count * 30;
            var lbl = new Label { Text = label, Location = new Point(20, y), Width = 100 };
            var cmb = new ComboBox { Location = new Point(120, y), Width = 150 };
            cmb.Items.AddRange(items);
            if (selected != null) cmb.Text = selected;
            else if (items.Length > 0) cmb.SelectedIndex = 0;
            controls.Add(lbl);
            controls.Add(cmb);
        }
        public List<string> GetValues()
        {
            return values;
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            foreach (var control in controls)
            {
                this.Controls.Add(control);
            }
            var btnOK = new Button { Text = "OK", Location = new Point(120, 40 + controls.Count * 30), Width = 80, DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "Отмена", Location = new Point(210, 40 + controls.Count * 30), Width = 80, DialogResult = DialogResult.Cancel };
            btnOK.Click += (s, ev) =>
            {
                values.Clear();
                foreach (var control in controls)
                {
                    if (control is TextBox txt) values.Add(txt.Text);
                    if (control is ComboBox cmb) values.Add(cmb.Text);
                }
            };
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
    }
}