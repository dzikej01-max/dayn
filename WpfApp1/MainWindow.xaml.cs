using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CharacterCreator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                // Более современный MessageBox не сделать без кастомного окна, 
                // но стандартный тоже работает.
                MessageBox.Show("Пожалуйста, введите имя героя.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string characterClass = GetSelectedClass();
            List<string> skills = GetSelectedSkills();

            // Формируем более "чистый" вывод
            string result = $"ИМЯ:\n{name.ToUpper()}\n\n";
            result += $"КЛАСС:\n{characterClass}\n\n";

            result += "НАВЫКИ:\n";
            if (skills.Count > 0)
            {
                foreach (string skill in skills)
                {
                    result += $"✅ {skill}\n";
                }
            }
            else
            {
                result += "— Нет навыков —\n";
            }

            // Добавим немного "флейвора" (описания) в зависимости от класса
            result += $"\nСТАТУС:\nГотов к приключениям!";

            ResultTextBlock.Text = result;

            // Меняем цвет текста на белый (если он был серым "по умолчанию")
            ResultTextBlock.Foreground = System.Windows.Media.Brushes.White;
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            NameTextBox.Text = string.Empty;
            WarriorRadio.IsChecked = true;

            SmithingCheck.IsChecked = false;
            AlchemyCheck.IsChecked = false;
            PotionCheck.IsChecked = false;
            LockpickCheck.IsChecked = false;
            StealthCheck.IsChecked = false;

            ResultTextBlock.Text = "Персонаж еще не создан...";
            ResultTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(204, 204, 204)); // Серый цвет
        }

        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();

            string[] names = { "Артур", "Членорук", "Маркиз де Генерат", "Блядомир", "Дрочеслав", "Никита", "Водолаз", "Яфа Шист", "Матье Балл" };
            NameTextBox.Text = names[random.Next(names.Length)];

            RadioButton[] classRadios = { WarriorRadio, MageRadio, ArcherRadio, RogueRadio };
            classRadios[random.Next(classRadios.Length)].IsChecked = true;

            CheckBox[] skillChecks = { SmithingCheck, AlchemyCheck, PotionCheck, LockpickCheck, StealthCheck };

            foreach (var check in skillChecks)
                check.IsChecked = false;

            int skillCount = random.Next(1, 4);
            var shuffled = skillChecks.OrderBy(x => random.Next()).Take(skillCount);

            foreach (var check in shuffled)
                check.IsChecked = true;

            CreateButton_Click(sender, e);
        }

        private string GetSelectedClass()
        {
            if (WarriorRadio.IsChecked == true) return "Воин ⚔️";
            if (MageRadio.IsChecked == true) return "Маг 🔮";
            if (ArcherRadio.IsChecked == true) return "Лучник 🏹";
            if (RogueRadio.IsChecked == true) return "Вор 🗡️";
            return "Не выбран";
        }

        private List<string> GetSelectedSkills()
        {
            List<string> skills = new List<string>();
            if (SmithingCheck.IsChecked == true) skills.Add("Кузнечное дело");
            if (AlchemyCheck.IsChecked == true) skills.Add("Алхимия");
            if (PotionCheck.IsChecked == true) skills.Add("Зельеварение");
            if (LockpickCheck.IsChecked == true) skills.Add("Взлом замков");
            if (StealthCheck.IsChecked == true) skills.Add("Скрытность");
            return skills;
        }
    }
}