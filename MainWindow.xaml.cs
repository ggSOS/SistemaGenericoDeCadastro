using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SistemaGenericoDeCadastro
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Cadastro<Pessoa> cadastro = new Cadastro<Pessoa>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click_Adicionar(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(EntradaID.Text, out int id))
            {
                MessageBox.Show("Insira um ID valido.");
                return;
            }
            if (string.IsNullOrWhiteSpace(EntradaNome.Text))
            {
                MessageBox.Show("Insira um Nome valido.");
                return;
            }
            if(cadastro.Adicionar(id, new Pessoa(EntradaNome.Text)))
            {
                MessageBox.Show("Usuario cadastrado com sucesso.");
                // todo listar
                return;
            }
            MessageBox.Show("Insira um ID nao registrado.");
        }

        private void Button_Click_Listar(object sender, RoutedEventArgs e)
        {
            if(cadastro.Listar() is null)
            {
                MessageBox.Show("Banco de Dados sem registros.");
                return;
            }
            myGrid.ItemsSource = cadastro.Listar().Select(x => new
            {
                Id = x.Key,
                Nome = x.Value.Nome,
                Ativo = x.Value.Ativo
            }).ToList();
        }

        private void Button_Click_Remover(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(EntradaID.Text, out int id))
            {
                MessageBox.Show("Insira um ID valido.");
                return;
            }
            if (cadastro.RemoverPessoa(id))
            {
                MessageBox.Show("Usuario removido com sucesso.");
                // todo listar
                return;
            }
            MessageBox.Show("Insira um ID registrado.");
        }

        private void Button_Click_Limpar(object sender, RoutedEventArgs e)
        {
            EntradaID.ClearValue(TextBox.TextProperty);
            EntradaNome.ClearValue(TextBox.TextProperty);
            EntradaBuscarID.ClearValue(TextBox.TextProperty);
        }

        private void Button_Click_Buscar(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(EntradaBuscarID.Text, out int id))
            {
                MessageBox.Show("Insira um ID valido.");
                return;
            }

            if (cadastro.Buscar(id) is null)
            {
                MessageBox.Show("ID nao registrado.");
                return;
            }
            myGrid.ItemsSource = cadastro.Buscar(id).Select(x => new
            {
                Id = x.Key,
                Nome = x.Value.Nome,
                Ativo = x.Value.Ativo
            }).ToList();
        }

        private void EntradaID_TextChanged(object sender, TextChangedEventArgs e)
        {
            EntradaID.Focus();
        }

        private void EntradaNome_TextChanged(object sender, TextChangedEventArgs e)
        {
            EntradaNome.Focus();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            EntradaBuscarID.Focus();
        }
    }
}