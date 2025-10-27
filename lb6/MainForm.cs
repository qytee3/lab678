using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace lb6
{
    public partial class MainForm : Form
    {
        private List<Student> students = new();
        private List<Teacher> teachers = new();
        private List<Subject> subjects = new();

        private DataGridView dataGridStudents, dataGridTeachers, dataGridSubjects;
        private ComboBox comboSubjects, comboYear, comboSort, comboTeacherSubject, comboSortTeacher, comboSortSubject;
        private TextBox textName, textGrade, textSearch, textTeacherName, textSubjectName, textSearchTeacher, textSearchSubject;
        private Button btnAddStudent, btnEditStudent, btnDeleteStudent, btnSearch, btnSort;
        private Button btnAddTeacher, btnEditTeacher, btnDeleteTeacher, btnSearchTeacher, btnSortTeacher;
        private Button btnAddSubject, btnDeleteSubject, btnSearchSubject, btnSortSubject;

        private readonly string dataFile = "data.json";

        public MainForm()
        {
            InitializeComponent();
            LoadData();
            LoadSubjectsToCombo();
            LoadStudentsToGrid();
            LoadTeachersToGrid();
            LoadSubjectsToGrid();
        }

private void InitializeComponent()
{
    this.Text = "Деканат - Учёт студентов, преподавателей и предметов";
    this.Size = new Size(900, 650);
    this.StartPosition = FormStartPosition.CenterScreen;

    TabControl tabControl = new() { Dock = DockStyle.Fill };
    this.Controls.Add(tabControl);

    // === ТАБЛИЦА СТУДЕНТОВ ===
    TabPage tabStudents = new("Студенты");
    tabControl.TabPages.Add(tabStudents);

    dataGridStudents = new() { Location = new Point(10, 10), Size = new Size(850, 250) };
    dataGridStudents.SelectionChanged += DataGridStudents_SelectionChanged;
    tabStudents.Controls.Add(dataGridStudents);

    int left = 20, top = 280;

    tabStudents.Controls.Add(new Label() { Text = "ФИО:", Location = new Point(left, top), Width = 60 });
    textName = new() { Location = new Point(left + 70, top), Width = 200 };
    tabStudents.Controls.Add(textName);

    tabStudents.Controls.Add(new Label() { Text = "Предмет:", Location = new Point(left, top + 35), Width = 70 });
    comboSubjects = new() { Location = new Point(left + 70, top + 35), Width = 200 };
    tabStudents.Controls.Add(comboSubjects);

    tabStudents.Controls.Add(new Label() { Text = "Курс:", Location = new Point(left, top + 70), Width = 60 });
    comboYear = new() { Location = new Point(left + 70, top + 70), Width = 200 };
    comboYear.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
    comboYear.SelectedIndex = 0;
    tabStudents.Controls.Add(comboYear);

    tabStudents.Controls.Add(new Label() { Text = "Оценка:", Location = new Point(left, top + 105), Width = 60 });
    textGrade = new() { Location = new Point(left + 70, top + 105), Width = 60 };
    tabStudents.Controls.Add(textGrade);

    // Поиск и сортировка
    tabStudents.Controls.Add(new Label() { Text = "Поиск:", Location = new Point(320, top), Width = 50 });
    textSearch = new() { Location = new Point(380, top), Width = 200 };
    btnSearch = new() { Text = "Найти", Location = new Point(590, top - 2) };
    btnSearch.Click += BtnSearch_Click;
    tabStudents.Controls.Add(textSearch);
    tabStudents.Controls.Add(btnSearch);

    // ← сдвигаем "Сортировка" чуть выше и левее
    tabStudents.Controls.Add(new Label() { Text = "Сортировка:", Location = new Point(310, top + 30), Width = 90 });
    comboSort = new() { Location = new Point(410, top + 33), Width = 170 };
    comboSort.Items.AddRange(new string[] { "ФИО", "Курс", "Оценка" });
    comboSort.SelectedIndex = 0;
    btnSort = new() { Text = "Сортировать", Location = new Point(590, top + 33) };
    btnSort.Click += BtnSort_Click;
    tabStudents.Controls.Add(comboSort);
    tabStudents.Controls.Add(btnSort);

    btnAddStudent = new() { Text = "Добавить", Location = new Point(320, top + 80) };
    btnEditStudent = new() { Text = "Изменить", Location = new Point(420, top + 80) };
    btnDeleteStudent = new() { Text = "Удалить", Location = new Point(520, top + 80) };
    btnAddStudent.Click += BtnAddStudent_Click;
    btnEditStudent.Click += BtnEditStudent_Click;
    btnDeleteStudent.Click += BtnDeleteStudent_Click;
    tabStudents.Controls.Add(btnAddStudent);
    tabStudents.Controls.Add(btnEditStudent);
    tabStudents.Controls.Add(btnDeleteStudent);

    InitializeStudentGrid();

    // === ТАБЛИЦА ПРЕПОДАВАТЕЛЕЙ ===
    TabPage tabTeachers = new("Преподаватели");
    tabControl.TabPages.Add(tabTeachers);

    dataGridTeachers = new() { Location = new Point(10, 10), Size = new Size(850, 250) };
    dataGridTeachers.SelectionChanged += DataGridTeachers_SelectionChanged;
    tabTeachers.Controls.Add(dataGridTeachers);

    top = 280;

    tabTeachers.Controls.Add(new Label() { Text = "ФИО:", Location = new Point(left, top), Width = 60 });
    textTeacherName = new() { Location = new Point(left + 70, top), Width = 200 };
    tabTeachers.Controls.Add(textTeacherName);

    tabTeachers.Controls.Add(new Label() { Text = "Предмет:", Location = new Point(left, top + 35), Width = 70 });
    comboTeacherSubject = new() { Location = new Point(left + 70, top + 35), Width = 200 };
    tabTeachers.Controls.Add(comboTeacherSubject);

    tabTeachers.Controls.Add(new Label() { Text = "Поиск:", Location = new Point(320, top), Width = 50 });
    textSearchTeacher = new() { Location = new Point(380, top), Width = 200 };
    btnSearchTeacher = new() { Text = "Найти", Location = new Point(590, top - 2) };
    btnSearchTeacher.Click += BtnSearchTeacher_Click;
    tabTeachers.Controls.Add(textSearchTeacher);
    tabTeachers.Controls.Add(btnSearchTeacher);

    tabTeachers.Controls.Add(new Label() { Text = "Сортировка:", Location = new Point(310, top + 30), Width = 90 });
    comboSortTeacher = new() { Location = new Point(410, top + 33), Width = 170 };
    comboSortTeacher.Items.AddRange(new string[] { "ФИО", "Предмет" });
    comboSortTeacher.SelectedIndex = 0;
    btnSortTeacher = new() { Text = "Сортировать", Location = new Point(590, top + 33) };
    btnSortTeacher.Click += BtnSortTeacher_Click;
    tabTeachers.Controls.Add(comboSortTeacher);
    tabTeachers.Controls.Add(btnSortTeacher);

    btnAddTeacher = new() { Text = "Добавить", Location = new Point(320, top + 80) };
    btnEditTeacher = new() { Text = "Изменить", Location = new Point(420, top + 80) };
    btnDeleteTeacher = new() { Text = "Удалить", Location = new Point(520, top + 80) };
    btnAddTeacher.Click += BtnAddTeacher_Click;
    btnEditTeacher.Click += BtnEditTeacher_Click;
    btnDeleteTeacher.Click += BtnDeleteTeacher_Click;
    tabTeachers.Controls.Add(btnAddTeacher);
    tabTeachers.Controls.Add(btnEditTeacher);
    tabTeachers.Controls.Add(btnDeleteTeacher);

    InitializeTeacherGrid();

    // === ТАБЛИЦА ПРЕДМЕТОВ ===
    TabPage tabSubjects = new("Предметы");
    tabControl.TabPages.Add(tabSubjects);

    dataGridSubjects = new() { Location = new Point(10, 10), Size = new Size(850, 250) };
    tabSubjects.Controls.Add(dataGridSubjects);

    top = 280;
    tabSubjects.Controls.Add(new Label() { Text = "Название:", Location = new Point(left, top), Width = 70 });
    textSubjectName = new() { Location = new Point(left + 80, top), Width = 200 };
    tabSubjects.Controls.Add(textSubjectName);

    btnAddSubject = new() { Text = "Добавить", Location = new Point(300, top - 2) };
    btnDeleteSubject = new() { Text = "Удалить", Location = new Point(400, top - 2) };
    btnAddSubject.Click += BtnAddSubject_Click;
    btnDeleteSubject.Click += BtnDeleteSubject_Click;
    tabSubjects.Controls.Add(btnAddSubject);
    tabSubjects.Controls.Add(btnDeleteSubject);

    tabSubjects.Controls.Add(new Label() { Text = "Поиск:", Location = new Point(500, top), Width = 50 });
    textSearchSubject = new() { Location = new Point(550, top), Width = 150 };
    btnSearchSubject = new() { Text = "Найти", Location = new Point(710, top - 2) };
    btnSearchSubject.Click += BtnSearchSubject_Click;
    tabSubjects.Controls.Add(textSearchSubject);
    tabSubjects.Controls.Add(btnSearchSubject);

    tabSubjects.Controls.Add(new Label() { Text = "Сортировка:", Location = new Point(490, top + 30), Width = 90 });
    comboSortSubject = new() { Location = new Point(590, top + 33), Width = 150 };
    comboSortSubject.Items.AddRange(new string[] { "Название (А-Я)", "Название (Я-А)" });
    comboSortSubject.SelectedIndex = 0;
    btnSortSubject = new() { Text = "Сортировать", Location = new Point(750, top + 33) };
    btnSortSubject.Click += BtnSortSubject_Click;
    tabSubjects.Controls.Add(comboSortSubject);
    tabSubjects.Controls.Add(btnSortSubject);

    InitializeSubjectGrid();
}


        // === ИНИЦИАЛИЗАЦИЯ ГРИДОВ ===
        private void InitializeStudentGrid()
        {
            dataGridStudents.Columns.Clear();
            dataGridStudents.Columns.Add("Id", "ID");
            dataGridStudents.Columns.Add("FullName", "ФИО");
            dataGridStudents.Columns.Add("SubjectName", "Предмет");
            dataGridStudents.Columns.Add("Year", "Курс");
            dataGridStudents.Columns.Add("Grade", "Оценка");
            dataGridStudents.Columns["Id"].Visible = false;
        }

        private void InitializeTeacherGrid()
        {
            dataGridTeachers.Columns.Clear();
            dataGridTeachers.Columns.Add("Id", "ID");
            dataGridTeachers.Columns.Add("FullName", "ФИО");
            dataGridTeachers.Columns.Add("SubjectName", "Предмет");
            dataGridTeachers.Columns["Id"].Visible = false;
        }

        private void InitializeSubjectGrid()
        {
            dataGridSubjects.Columns.Clear();
            dataGridSubjects.Columns.Add("Id", "ID");
            dataGridSubjects.Columns.Add("Name", "Название предмета");
            dataGridSubjects.Columns["Id"].Visible = false;
        }

        // === НАСТРОЙКА КОМБОБОКСОВ ===
        private void LoadSubjectsToCombo()
        {
            if (subjects.Count == 0)
            {
                subjects.Add(new Subject { Id = 1, Name = "Математика" });
                subjects.Add(new Subject { Id = 2, Name = "Физика" });
                subjects.Add(new Subject { Id = 3, Name = "Информатика" });
            }

            comboSubjects.Items.Clear();
            comboTeacherSubject.Items.Clear();
            foreach (var s in subjects)
            {
                comboSubjects.Items.Add(s);
                comboTeacherSubject.Items.Add(s);
            }

            comboSubjects.DisplayMember = "Name";
            comboTeacherSubject.DisplayMember = "Name";

            if (comboSubjects.Items.Count > 0) comboSubjects.SelectedIndex = 0;
            if (comboTeacherSubject.Items.Count > 0) comboTeacherSubject.SelectedIndex = 0;
        }

        // === ЗАГРУЗКА В ГРИДЫ ===
        private void LoadStudentsToGrid()
        {
            dataGridStudents.Rows.Clear();
            foreach (var s in students)
                dataGridStudents.Rows.Add(s.Id, s.FullName, s.SubjectName, s.Year, s.Grade);
        }

        private void LoadTeachersToGrid()
        {
            dataGridTeachers.Rows.Clear();
            foreach (var t in teachers)
                dataGridTeachers.Rows.Add(t.Id, t.FullName, t.SubjectName);
        }

        private void LoadSubjectsToGrid()
        {
            dataGridSubjects.Rows.Clear();
            foreach (var s in subjects)
                dataGridSubjects.Rows.Add(s.Id, s.Name);
        }

        // === УПРАВЛЕНИЕ СТУДЕНТАМИ ===
        private void BtnAddStudent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textName.Text)) { MessageBox.Show("Введите ФИО!"); return; }

            int newId = students.Count > 0 ? students.Max(x => x.Id) + 1 : 1;
            int grade = int.TryParse(textGrade.Text, out int g) ? g : 0;
            int year = int.Parse(comboYear.SelectedItem.ToString());
            Subject subj = (Subject)comboSubjects.SelectedItem;

            students.Add(new Student
            {
                Id = newId,
                FullName = textName.Text,
                SubjectName = subj.Name,
                Year = year,
                Grade = grade
            });

            SaveAllData();
            LoadStudentsToGrid();
        }

        private void BtnEditStudent_Click(object sender, EventArgs e)
        {
            if (dataGridStudents.CurrentRow == null) return;
            int id = (int)dataGridStudents.CurrentRow.Cells["Id"].Value;
            var st = students.FirstOrDefault(x => x.Id == id);
            if (st == null) return;

            st.FullName = textName.Text;
            st.SubjectName = ((Subject)comboSubjects.SelectedItem).Name;
            st.Year = int.Parse(comboYear.SelectedItem.ToString());
            st.Grade = int.TryParse(textGrade.Text, out int g) ? g : 0;

            SaveAllData();
            LoadStudentsToGrid();
        }

        private void BtnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (dataGridStudents.CurrentRow == null) return;
            int id = (int)dataGridStudents.CurrentRow.Cells["Id"].Value;
            students.RemoveAll(x => x.Id == id);

            SaveAllData();
            LoadStudentsToGrid();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string query = textSearch.Text.ToLower();
            var results = students
                .Where(s => s.FullName.ToLower().Contains(query) || s.SubjectName.ToLower().Contains(query))
                .ToList();

            dataGridStudents.Rows.Clear();
            foreach (var s in results)
                dataGridStudents.Rows.Add(s.Id, s.FullName, s.SubjectName, s.Year, s.Grade);
        }

        private void BtnSort_Click(object sender, EventArgs e)
        {
            string sortBy = comboSort.SelectedItem.ToString();
            students = sortBy switch
            {
                "ФИО" => students.OrderBy(s => s.FullName).ToList(),
                "Курс" => students.OrderBy(s => s.Year).ToList(),
                "Оценка" => students.OrderByDescending(s => s.Grade).ToList(),
                _ => students
            };
            LoadStudentsToGrid();
        }

        private void DataGridStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridStudents.CurrentRow == null) return;
            textName.Text = dataGridStudents.CurrentRow.Cells["FullName"].Value?.ToString() ?? "";
            textGrade.Text = dataGridStudents.CurrentRow.Cells["Grade"].Value?.ToString() ?? "";
            string subjectName = dataGridStudents.CurrentRow.Cells["SubjectName"].Value?.ToString();
            foreach (Subject s in comboSubjects.Items)
                if (s.Name == subjectName) comboSubjects.SelectedItem = s;
            comboYear.SelectedItem = dataGridStudents.CurrentRow.Cells["Year"].Value?.ToString();
        }

        // === УПРАВЛЕНИЕ ПРЕПОДАВАТЕЛЯМИ ===
        private void BtnAddTeacher_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textTeacherName.Text)) { MessageBox.Show("Введите ФИО!"); return; }

            int newId = teachers.Count > 0 ? teachers.Max(x => x.Id) + 1 : 1;
            Subject subj = (Subject)comboTeacherSubject.SelectedItem;

            teachers.Add(new Teacher { Id = newId, FullName = textTeacherName.Text, SubjectName = subj.Name });
            SaveAllData();
            LoadTeachersToGrid();
        }

        private void BtnEditTeacher_Click(object sender, EventArgs e)
        {
            if (dataGridTeachers.CurrentRow == null) return;
            int id = (int)dataGridTeachers.CurrentRow.Cells["Id"].Value;
            var t = teachers.FirstOrDefault(x => x.Id == id);
            if (t == null) return;

            t.FullName = textTeacherName.Text;
            t.SubjectName = ((Subject)comboTeacherSubject.SelectedItem).Name;

            SaveAllData();
            LoadTeachersToGrid();
        }

        private void BtnDeleteTeacher_Click(object sender, EventArgs e)
        {
            if (dataGridTeachers.CurrentRow == null) return;
            int id = (int)dataGridTeachers.CurrentRow.Cells["Id"].Value;
            teachers.RemoveAll(x => x.Id == id);
            SaveAllData();
            LoadTeachersToGrid();
        }

        private void BtnSearchTeacher_Click(object sender, EventArgs e)
        {
            string q = textSearchTeacher.Text.ToLower();
            var results = teachers.Where(t => t.FullName.ToLower().Contains(q) || t.SubjectName.ToLower().Contains(q)).ToList();
            dataGridTeachers.Rows.Clear();
            foreach (var t in results)
                dataGridTeachers.Rows.Add(t.Id, t.FullName, t.SubjectName);
        }

        private void BtnSortTeacher_Click(object sender, EventArgs e)
        {
            string s = comboSortTeacher.SelectedItem.ToString();
            teachers = s switch
            {
                "ФИО" => teachers.OrderBy(x => x.FullName).ToList(),
                "Предмет" => teachers.OrderBy(x => x.SubjectName).ToList(),
                _ => teachers
            };
            LoadTeachersToGrid();
        }

        private void DataGridTeachers_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridTeachers.CurrentRow == null) return;
            textTeacherName.Text = dataGridTeachers.CurrentRow.Cells["FullName"].Value?.ToString() ?? "";
            string subjName = dataGridTeachers.CurrentRow.Cells["SubjectName"].Value?.ToString();
            foreach (Subject s in comboTeacherSubject.Items)
                if (s.Name == subjName) comboTeacherSubject.SelectedItem = s;
        }

        // === УПРАВЛЕНИЕ ПРЕДМЕТАМИ ===
        private void BtnAddSubject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textSubjectName.Text)) { MessageBox.Show("Введите название!"); return; }
            int newId = subjects.Count > 0 ? subjects.Max(x => x.Id) + 1 : 1;
            subjects.Add(new Subject { Id = newId, Name = textSubjectName.Text });
            SaveAllData();
            LoadSubjectsToGrid();
            LoadSubjectsToCombo();
        }

        private void BtnDeleteSubject_Click(object sender, EventArgs e)
        {
            if (dataGridSubjects.CurrentRow == null) return;
            int id = (int)dataGridSubjects.CurrentRow.Cells["Id"].Value;
            subjects.RemoveAll(x => x.Id == id);
            SaveAllData();
            LoadSubjectsToGrid();
            LoadSubjectsToCombo();
        }

        private void BtnSearchSubject_Click(object sender, EventArgs e)
        {
            string q = textSearchSubject.Text.ToLower();
            var res = subjects.Where(s => s.Name.ToLower().Contains(q)).ToList();
            dataGridSubjects.Rows.Clear();
            foreach (var s in res)
                dataGridSubjects.Rows.Add(s.Id, s.Name);
        }

        private void BtnSortSubject_Click(object sender, EventArgs e)
        {
            if (comboSortSubject.SelectedIndex == 0)
                subjects = subjects.OrderBy(x => x.Name).ToList();
            else
                subjects = subjects.OrderByDescending(x => x.Name).ToList();
            LoadSubjectsToGrid();
        }

        // === СОХРАНЕНИЕ ===
        private void SaveAllData()
        {
            var all = new { students, teachers, subjects };
            File.WriteAllText(dataFile, JsonSerializer.Serialize(all, new JsonSerializerOptions { WriteIndented = true }));
        }

        private void LoadData()
        {
            if (!File.Exists(dataFile)) return;
            string json = File.ReadAllText(dataFile);
            try
            {
                var data = JsonSerializer.Deserialize<SaveDataModel>(json);
                students = data?.students ?? new();
                teachers = data?.teachers ?? new();
                subjects = data?.subjects ?? new();
            }
            catch { }
        }
    }

    public class SaveDataModel
    {
        public List<Student> students { get; set; }
        public List<Teacher> teachers { get; set; }
        public List<Subject> subjects { get; set; }
    }
}
