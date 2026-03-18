using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using DefaultJSON;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Text.Json.Serialization;

namespace TranslitApp
{
    public partial class MainWindow : Window
    {
        private Dictionary<string, string>? TranslitTableToTranslit = new Dictionary<string, string>();
        private Dictionary<string, string>? TranslitTableToOriginal = new Dictionary<string, string>();
        private const string ConfigPath = "config.json";

        public void ChangeTable(string orig, string translit)
        {
            TranslitTableToTranslit[orig] = translit;
            TranslitTableToOriginal[translit] = orig;
            SaveConfig();
            UpdateTable();
        }
        public void UpdateTable()
        {
            TranslitTable.ItemsSource = TranslitTableToTranslit;
            CollectionViewSource.GetDefaultView(TranslitTable.ItemsSource).Refresh();
        }
        private void LoadConfig()
        {
            FileInfo configInfo = new FileInfo(ConfigPath);
            if (configInfo.Exists)
            {
                using (FileStream configReader = new FileStream(ConfigPath, FileMode.Open))
                {
                    TranslitTableToTranslit = JsonSerializer.Deserialize<Dictionary<string, string>>(configReader);
                    foreach(var pair in TranslitTableToTranslit)
                    {
                        TranslitTableToOriginal[pair.Value] = pair.Key;
                    }
                }
            }
            else
            {
                using (StreamWriter configWriter = new StreamWriter(ConfigPath)) 
                {
                    configWriter.Write(JsonCreator.GetJson());
                }
                LoadConfig();
            }
        }
        public MainWindow()
        {
            LoadConfig();
            InitializeComponent();
            TranslitTable.ItemsSource = TranslitTableToTranslit;
            
        }

        private void ButtonTranslateToTranslit_Click(object sender, RoutedEventArgs e)
        {
            string textOriginal = TextBoxOriginal.Text;
            StringBuilder result = new StringBuilder();
            foreach (char c in textOriginal)
            {
                if (TranslitTableToTranslit.ContainsKey(c.ToString()))
                {
                    result.Append(TranslitTableToTranslit[c.ToString()]);
                }
                else
                {
                    result.Append(c);
                }
            }
            TextBoxTranslit.Text = result.ToString();
        }

        private void ButtonTranslateToOriginal_Click(object sender, RoutedEventArgs e)
        {
            string textTranslit = TextBoxTranslit.Text;
            StringBuilder result = new StringBuilder();
            foreach (char c in textTranslit)
            {
                if (TranslitTableToOriginal.ContainsKey(c.ToString()))
                {
                    result.Append(TranslitTableToOriginal[c.ToString()]);
                }
                else
                {
                    result.Append(c);
                }
            }
            TextBoxOriginal.Text = result.ToString();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            ChangeAdd changeAdd = new ChangeAdd();
            changeAdd.Owner = this;
            changeAdd.Show();
        }

        private void SaveConfig()
        {
            using (StreamWriter configWriter = new StreamWriter(ConfigPath))
            {
                configWriter.Write(JsonSerializer.Serialize(TranslitTableToTranslit));
            }
        }
    }
}