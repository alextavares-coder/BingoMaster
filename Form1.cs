using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BingoMaster
{
    public partial class Form1 : Form
    {
        // Lista que armazena os números que ainda não foram sorteados
        private List<int> globoDeNumeros = new List<int>();
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
            ConfigurarNovoJogo();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // Método para resetar o jogo ou iniciar um novo
        private void ConfigurarNovoJogo()
        {
            globoDeNumeros.Clear();
            for (int i = 1; i <= 75; i++)
            {
                globoDeNumeros.Add(i);
            }

            lstHistorico.Items.Clear();
            lblNumeroGrande.Text = "--";
            btnSortear.Enabled = true;
        }

        private void btnSortear_Click(object sender, EventArgs e)
        {
            if (globoDeNumeros.Count > 0)
            {
                // 1. Escolhe um índice aleatório dentro do que sobrou na lista
                int indiceSorteado = random.Next(globoDeNumeros.Count);

                // 2. Pega o número que está naquele índice
                int numeroSorteado = globoDeNumeros[indiceSorteado];

                // 3. Atualiza a tela
                lblNumeroGrande.Text = numeroSorteado.ToString("D2");
                lstHistorico.Items.Insert(0, $"N° {numeroSorteado}"); // Insere no topo da lista

                // 4. REMOVE o número da lista para ele não ser sorteado de novo
                globoDeNumeros.Remove(indiceSorteado);
            }
            else
            {
                btnSortear.Enabled = false;
                MessageBox.Show("Fim do Bingo! Todos os 75 números foram sorteados.");
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            ConfigurarNovoJogo();
        }
    }
}
