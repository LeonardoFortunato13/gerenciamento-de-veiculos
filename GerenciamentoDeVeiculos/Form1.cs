using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GerenciamentoDeVeiculos
{
    public partial class Form1 : Form
    {
        string regiaoAtual;
        string[] estados = { };

        public Form1()
        {
            InitializeComponent();
            dgv_Exibir.DataSource = veiculos;
            comboBox1.Items.Add("Todas");
            comboBox1.Items.Add("Sul");
            comboBox1.Items.Add("Nordeste");
            comboBox1.Items.Add("Norte");
            comboBox1.Items.Add("Centro-Oeste");
            comboBox1.Items.Add("Sudeste");
            comboBox1.SelectedIndex = 0;
               regiaoAtual = comboBox1.Text.ToLower();

            comboBoxOpcoesFiltro.Items.Add("Calcular imposto");
            comboBoxOpcoesFiltro.Items.Add("Valor médio");
            comboBoxOpcoesFiltro.Items.Add("Consultar emplacamento");
            comboBoxOpcoesFiltro.SelectedIndex = 0;

            //poderia ser uma lista?  Sim , mas é oq temos #fé

            Anos.Items.Add("2000");
            Anos.Items.Add("2001");
            Anos.Items.Add("2002");
            Anos.Items.Add("2003");
            Anos.Items.Add("2004");
            Anos.Items.Add("2005");
            Anos.Items.Add("2006");
            Anos.Items.Add("2007");
            Anos.Items.Add("2008");
            Anos.Items.Add("2009");
            Anos.Items.Add("2010");
            Anos.Items.Add("2011");
            Anos.Items.Add("2012");
            Anos.Items.Add("2013");
            Anos.Items.Add("2014");
            Anos.Items.Add("2015");
            Anos.Items.Add("2016");
            Anos.Items.Add("2017");
            Anos.Items.Add("2018");
            Anos.Items.Add("2019");
            Anos.Items.Add("2020");
            Anos.Items.Add("2021");
            Anos.Items.Add("2022");
            Anos.Items.Add("2023");
            Anos.Items.Add("2024");
            Anos.Items.Add("2025");
            Anos.Items.Add("2026");
            Anos.SelectedIndex = 0;

        }

        List<Veiculo> veiculos = new List<Veiculo> {
                new Veiculo { Proprietario = "Daniel Garcia Felicione", Uf = "PR", Placa = "KSR4186", Ano = 2009, Valor = 38981.25m },
                new Veiculo { Proprietario = "Diogo Alvaro Moncorvo", Uf = "PA", Placa = "TTJ4272", Ano = 2020, Valor = 46706.84m },
                new Veiculo { Proprietario = "Margarida Viola", Uf = "SE", Placa = "VVP8541", Ano = 2020, Valor = 66619.84m },
                new Veiculo { Proprietario = "Juca Tabulante", Uf = "AL", Placa = "WAZ6638", Ano = 2014, Valor = 81805.14m },
                new Veiculo { Proprietario = "Rozalino Ritalino", Uf = "PA", Placa = "SOL8907", Ano = 2019, Valor = 87341.75m },
                new Veiculo { Proprietario = "Fizema Igarro", Uf = "AM", Placa = "TPM0299", Ano = 2008, Valor = 92779.49m },
                new Veiculo { Proprietario = "Luan Barros Cardoso", Uf = "AC", Placa = "TXX9773", Ano = 2007, Valor = 90532.24m },
                new Veiculo { Proprietario = "Vitor Santos Cunha", Uf = "PR", Placa = "GUJ7908", Ano = 2015, Valor = 29602.10m },
                new Veiculo { Proprietario = "Pragilda Lunataque", Uf = "CE", Placa = "WQE5478", Ano = 2025, Valor = 25309.94m },
                new Veiculo { Proprietario = "Isabela Correia Tavares", Uf = "RN", Placa = "YIE1472", Ano = 2010, Valor = 55688.43m },
                new Veiculo { Proprietario = "Juvenal Mosquera", Uf = "SC", Placa = "KZR8409", Ano = 2025, Valor = 33623.94m },
                new Veiculo { Proprietario = "Beatrice Araujo Oliveira", Uf = "PA", Placa = "TIX7965", Ano = 2016, Valor = 64637.62m },
                new Veiculo { Proprietario = "Felizbino Roncato", Uf = "MG", Placa = "BZA8226", Ano = 2019, Valor = 23297.58m },
                new Veiculo { Proprietario = "Filipe Cavaleiro Macedo", Uf = "AM", Placa = "PCB5870", Ano = 2024, Valor = 52244.92m },
                new Veiculo { Proprietario = "Gatunilda Amiuna", Uf = "SP", Placa = "AJC5158", Ano = 2021, Valor = 47959.39m },
                new Veiculo { Proprietario = "Piangela Alvira", Uf = "MS", Placa = "OOT6543", Ano = 2006, Valor = 11656.51m },
                new Veiculo { Proprietario = "Miguelito Fintara", Uf = "RO", Placa = "TOC2018", Ano = 2022, Valor = 86016.65m },
                new Veiculo { Proprietario = "Anna Dias Alves Botafogo", Uf = "PB", Placa = "YTH9800", Ano = 2006, Valor = 22061.91m },
                new Veiculo { Proprietario = "Patasquio Pataqua", Uf = "GO", Placa = "MGE3642", Ano = 2026, Valor = 67491.68m },
                new Veiculo { Proprietario = "Lartina Dumante", Uf = "SC", Placa = "KIY4682", Ano = 2024, Valor = 32851.45m },
                new Veiculo { Proprietario = "Faganeto Rogueti", Uf = "MT", Placa = "OVQ6787", Ano = 2010, Valor = 41499.14m },
                new Veiculo { Proprietario = "Rizonaldo Bino Aguado", Uf = "CE", Placa = "ZRY5626", Ano = 2011, Valor = 61699.43m },
                new Veiculo { Proprietario = "Jubiscleudo Longrazo", Uf = "AM", Placa = "RTL4580", Ano = 2019, Valor = 79872.36m },
                new Veiculo { Proprietario = "Bibiana Fitipalda", Uf = "AC", Placa = "REN2288", Ano = 2007, Valor = 41977.22m },
                new Veiculo { Proprietario = "Eudoxia Cangibrina", Uf = "PI", Placa = "WWB3905", Ano = 2024, Valor = 38437.98m },
                new Veiculo { Proprietario = "Astrogildo Samanco Castrol", Uf = "RN", Placa = "YLS7480", Ano = 2014, Valor = 19429.67m },
                new Veiculo { Proprietario = "Rizonaldo Demonte", Uf = "CE", Placa = "YOE8732", Ano = 2006, Valor = 60039.36m },
                new Veiculo { Proprietario = "Ariadne Vieira Nogueira", Uf = "SE", Placa = "ZXP1200", Ano = 2007, Valor = 49648.15m },
                new Veiculo { Proprietario = "Raquelina Albra", Uf = "BA", Placa = "WSK2124", Ano = 2025, Valor = 64235.53m },
                new Veiculo { Proprietario = "Julieta Costa Rocha", Uf = "PE", Placa = "YST2222", Ano = 2011, Valor = 19541.17m },
                new Veiculo { Proprietario = "Tebaldo Vilcar", Uf = "AC", Placa = "QEG9518", Ano = 2008, Valor = 13770.63m },
                new Veiculo { Proprietario = "Stenico Santana Garcia", Uf = "GO", Placa = "NUN6424", Ano = 2015, Valor = 42699.92m },
                new Veiculo { Proprietario = "Mayra Corrêa Agumari", Uf = "MG", Placa = "DXE8611", Ano = 2020, Valor = 56789.01m },
                new Veiculo { Proprietario = "Leticia Ramos Queiroz", Uf = "ES", Placa = "AJE9752", Ano = 2012, Valor = 43958.19m },
                new Veiculo { Proprietario = "Ademar Terentino", Uf = "BA", Placa = "XFM3032", Ano = 2014, Valor = 88373.20m },
                new Veiculo { Proprietario = "Bartina Lagame", Uf = "DF", Placa = "NEF3603", Ano = 2020, Valor = 58386.87m },
                new Veiculo { Proprietario = "Cleriton Savio Santos", Uf = "SP", Placa = "FJY3261", Ano = 2025, Valor = 15596.22m },
                new Veiculo { Proprietario = "Raquel Gusmão Pacheco", Uf = "PI", Placa = "VZP3501", Ano = 2025, Valor = 74463.85m },
                new Veiculo { Proprietario = "Alairton Masquero", Uf = "AC", Placa = "QTK5008", Ano = 2017, Valor = 48345.35m },
                new Veiculo { Proprietario = "Matusalem Giodize", Uf = "TO", Placa = "RNA6444", Ano = 2019, Valor = 61682.70m },
                new Veiculo { Proprietario = "Ursula Cavasca", Uf = "MA", Placa = "YBX1772", Ano = 2016, Valor = 88119.25m },
                new Veiculo { Proprietario = "Chica da Silva Mirante", Uf = "RR", Placa = "TJH4612", Ano = 2006, Valor = 35186.89m },
                new Veiculo { Proprietario = "Marcos Barbosa Castro Neves", Uf = "SC", Placa = "KSM9215", Ano = 2017, Valor = 88596.91m },
                new Veiculo { Proprietario = "Felizberto Dalemar", Uf = "MS", Placa = "LAC6742", Ano = 2025, Valor = 26075.74m },
                new Veiculo { Proprietario = "Sulivan Mastroiane", Uf = "AC", Placa = "SUK7109", Ano = 2009, Valor = 43299.32m },
                new Veiculo { Proprietario = "Tiburcio Coiote", Uf = "RJ", Placa = "EHI2736", Ano = 2021, Valor = 88986.91m },
                new Veiculo { Proprietario = "Melissa Alessandra Barros", Uf = "GO", Placa = "LOF4192", Ano = 2019, Valor = 66469.54m },
                new Veiculo { Proprietario = "Eleni Magalhães Peres", Uf = "PE", Placa = "WNU6726", Ano = 2010, Valor = 71582.34m },
                new Veiculo { Proprietario = "Tormentina Mianto", Uf = "MA", Placa = "TSN0581", Ano = 2008, Valor = 83955.95m },
                new Veiculo { Proprietario = "Idalino Tobiara", Uf = "AP", Placa = "QAQ7005", Ano = 2017, Valor = 94383.44m },
                new Veiculo { Proprietario = "Marcio Da Costa Batista", Uf = "CE", Placa = "UTN2372", Ano = 2011, Valor = 95936.65m },
                new Veiculo { Proprietario = "Sara Casagrande Barichelo", Uf = "AC", Placa = "SRY3150", Ano = 2008, Valor = 20743.74m },
                new Veiculo { Proprietario = "Rodrigo de Paula Benito", Uf = "RR", Placa = "QEZ1450", Ano = 2010, Valor = 38045.14m },
                new Veiculo { Proprietario = "Nelson Pascoal Aguiar", Uf = "RN", Placa = "WZW8707", Ano = 2020, Valor = 80291.94m },
                new Veiculo { Proprietario = "Agenor Apolinario Dantas", Uf = "RS", Placa = "IMN9818", Ano = 2025, Valor = 62075.20m },
                new Veiculo { Proprietario = "Dafra Topata", Uf = "RN", Placa = "ZXU9197", Ano = 2021, Valor = 79692.24m },
                new Veiculo { Proprietario = "Napoleão Bolivar", Uf = "DF", Placa = "LRY6686", Ano = 2011, Valor = 36480.61m },
                new Veiculo { Proprietario = "Cremilda Tutibona", Uf = "BA", Placa = "XNY1028", Ano = 2021, Valor = 89792.33m },
                new Veiculo { Proprietario = "Reginaldo Antenor TerrAnobre", Uf = "RO", Placa = "RCG4009", Ano = 2019, Valor = 21246.64m }
        };

        private void FiltrarPorAno(object sender, EventArgs e)
        {
            if (Anos.SelectedItem == null)
            {
                MessageBox.Show("Selecione um ano para filtrar.");
                return;
            }


            int anoSelecionado = int.Parse(Anos.SelectedItem.ToString());
            List<Veiculo> veiculosFiltrados = veiculos.FindAll(i => i.Ano == anoSelecionado);
            dgv_Exibir.DataSource = veiculosFiltrados;
        }



        private string[] ObterEstadosPorRegiao(string regiao)
        {
            switch (regiao.ToLowerInvariant())
            {
                case "todas":
                    return new[] { "AC", "AP", "AM", "PA", "RO", "RR", "TO", "AC", "AP", "AM", "PA", "RO", "RR", "TO", "AL", "BA", "CE", "MA", "PB", "PE", "PI", "RN", "SE", "DF", "GO", "MT", "MS", "ES", "MG", "RJ", "SP", "PR", "SC", "RS" };
                case "norte":
                    return new[] { "AC", "AP", "AM", "PA", "RO", "RR", "TO" };
                case "nordeste":
                    return new[] { "AL", "BA", "CE", "MA", "PB", "PE", "PI", "RN", "SE" };
                case "centro-oeste":
                    return new[] { "DF", "GO", "MT", "MS" };
                case "sudeste":
                    return new[] { "ES", "MG", "RJ", "SP" };
                case "sul":
                    return new[] { "PR", "SC", "RS" };
                default:
                    return Array.Empty<string>();
            }
        }

        private string ObterRegiaoPorUf(string uf)
        {
            if (new[] { "PR", "SC", "RS" }.Contains(uf)) return "Sul";
            if (new[] { "ES", "MG", "RJ", "SP" }.Contains(uf)) return "Sudeste";
            if (new[] { "DF", "GO", "MT", "MS" }.Contains(uf)) return "Centro-Oeste";
            if (new[] { "AC", "AP", "AM", "PA", "RO", "RR", "TO" }.Contains(uf)) return "Norte";
            if (new[] { "AL", "BA", "CE", "MA", "PB", "PE", "PI", "RN", "SE" }.Contains(uf)) return "Nordeste";
            return "Outra";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
                return;

            regiaoAtual = comboBox1.SelectedItem.ToString().ToLower();
            estados = ObterEstadosPorRegiao(regiaoAtual);
        
        }

        private void comboBoxOpcoesFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            string opcao = comboBoxOpcoesFiltro.SelectedItem.ToString();
        }

        //recebe os estados -> filtra -> exibe no gridview
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public void FiltrarRegiao(string regiao)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma região para filtrar.");
                return;
            }


            estados = ObterEstadosPorRegiao(regiao);

            if (estados.Length == 0)
            {
                MessageBox.Show("Região inválida!");
                return;
            }

            var veiculosFiltrados = veiculos.Where(i => estados.Contains(i.Uf)).ToList();
            dgv_Exibir.DataSource = veiculosFiltrados;
        }


        public void ConsultarEmplacamento(string regiao)
        {
            var inicialPlaca = new Dictionary<string, string[]>
    {
        { "sul", new[] { "G", "H", "I", "J", "K" } },
        { "sudeste", new[] { "A", "B", "C", "D", "E", "F" } },
        { "centro-oeste", new[] { "L", "M", "N", "O" } },
        { "norte", new[] { "P", "Q", "R", "S", "T" } },
        { "nordeste", new[] { "U", "V", "W", "X", "Y", "Z" } }
    };

            var resultado = veiculos.Select(v =>
            {
                string regiaoVeiculo = ObterRegiaoPorUf(v.Uf).ToLower();

                bool regular = false;

                if (inicialPlaca.ContainsKey(regiaoVeiculo) &&
                    !string.IsNullOrWhiteSpace(v.Placa))
                {
                    string primeiraLetra = v.Placa.Substring(0, 1).ToUpper();

                    regular = inicialPlaca[regiaoVeiculo]
                        .Contains(primeiraLetra);
                }

                return new
                {
                    Proprietario = v.Proprietario,
                    Estado = v.Uf,
                    Regiao = regiaoVeiculo,
                    Placa = v.Placa,
                    AnoFabricacao = v.Ano,
                    Valor = v.Valor,
                    Situacao = regular ? "Regular" : "Irregular"
                };

            }).ToList();

            dgv_Exibir.DataSource = null;
            dgv_Exibir.AutoGenerateColumns = true;
            dgv_Exibir.DataSource = resultado;

            dgv_Exibir.Refresh();

            int quantidadeRegular = resultado.Count(v => v.Situacao == "Regular");
            int quantidadeIrregular = resultado.Count(v => v.Situacao == "Irregular");

            MessageBox.Show(
                "Consulta de emplacamento concluída!\n\n" +
                "Veículos regulares: " + quantidadeRegular + "\n" +
                "Veículos irregulares: " + quantidadeIrregular + "\n" +
                "Total de veículos: " + resultado.Count
            );
        }
        public void FiltrarPorValorMedio(string regiao)
        {
            if (comboBox1.SelectedItem == null)
                return;

            string regiaoSelecionada = comboBox1.SelectedItem.ToString();

            var mediaGeral = veiculos.Average(v => v.Valor);

            var mediaPorRegiao = veiculos
                .GroupBy(v => ObterRegiaoPorUf(v.Uf))
                .Select(g => new
                {
                    Regiao = g.Key,
                    ValorMedio = g.Average(v => v.Valor)
                })
                .ToList();

            var resultado = new List<object>();

            resultado.Add(new
            {
                Regiao = "Todas",
                ValorMedio = mediaGeral
            });

            foreach (var item in mediaPorRegiao)
            {
                resultado.Add(new
                {
                    Regiao = item.Regiao,
                    ValorMedio = item.ValorMedio
                });
            }

            dgv_Exibir.DataSource = resultado
                .Select(x => new
                {
                    Regiao = x.GetType().GetProperty("Regiao").GetValue(x),
                    ValorMedio = ((decimal)x.GetType().GetProperty("ValorMedio").GetValue(x)).ToString("C2", new CultureInfo("pt-BR"))
                })
                .ToList();
        }

        public void CalcularImposto(string regiao)
        {

            var resultadoComImposto = veiculos.Where(v => estados.Contains(v.Uf)).Select(v => {
                decimal percentual = 0;
                int idadeLimite = 0;

                DateTime data = DateTime.Now;
                int anoAtual = data.Year;
                int idade = anoAtual - v.Ano;
                estados = ObterEstadosPorRegiao(regiao);


                if (estados.Contains(v.Uf))
                {
                    percentual = 0.035m; // Sul (3,5%)
                    idadeLimite = 12;
                }
                else if (estados.Contains(v.Uf))
                {
                    percentual = 0.045m; // Sudeste (4,5%)
                    idadeLimite = 14;
                }
                else if (estados.Contains(v.Uf))
                {
                    percentual = 0.052m; // Centro-Oeste (5,2%)
                    idadeLimite = 16;
                }
                else if (estados.Contains(v.Uf))
                {
                    percentual = 0.048m; // Norte (4,8%)
                    idadeLimite = 11;
                }
                else if (estados.Contains(v.Uf))
                {
                    percentual = 0.049m; // Nordeste (4,9%)
                    idadeLimite = 15;
                }

                decimal valorImposto = v.Valor * percentual;

                return new
                {
                    v.Proprietario,
                    v.Uf,
                    v.Placa,
                    v.Ano,
                    v.Valor,
                    Imposto = v.Valor <= 20000 ? "Isento" : idade >= idadeLimite ? "Insento" : (valorImposto).ToString("C2", new CultureInfo("pt-BR"))
                };
            }).ToList();



            dgv_Exibir.DataSource = resultadoComImposto;
        }

        private void ExibirDados(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_calcularImposto(object sender, EventArgs e)
        {

   

        }

       



        private void label1_Click(object sender, EventArgs e)

        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Anos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btn_filtrarPorAno_Click(object sender, EventArgs e)
        {

        }

        private void GerarRelatorioFrequencia(object sender, EventArgs e)
        {

            var carrosPorAno = veiculos.GroupBy(c => c.Ano).Select(v =>
            {
                var qtdAno = veiculos.FindAll(c => c.Ano == v.Key);
              

                return new
                {
                    CarrosFabricados = qtdAno.Count,
                    Ano = v.Key

                };
            }).OrderBy(c => c.Ano).ToList();

            dgv_Exibir.DataSource = carrosPorAno;
            


        }

        private void BuscarVeiculos(object sender, EventArgs e)
        {
            
                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Selecione uma região.");
                    return;
                }

                string regiao = comboBox1.SelectedItem.ToString();

            switch (comboBoxOpcoesFiltro.SelectedItem?.ToString())
            {
                case "Calcular imposto":
                    CalcularImposto(regiao);
                    break;

                case "Valor médio":
                    FiltrarPorValorMedio(regiao);
                    break;

                case "Por Regiões":
                    FiltrarRegiao(regiao);
                    break;
                case "Consultar emplacamento":
                    ConsultarEmplacamento(regiao);
                    break;
            }

        }

        private void btn_FiltrarRegiao(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void CalcularAmplitude(object sender, EventArgs e)
        {
            var mBarato = veiculos.Min(c => c.Valor);
            var mCaro = veiculos.Max(c => c.Valor);

            var listMaisBarato = veiculos.Find(v => v.Valor == mBarato);
            Console.WriteLine(listMaisBarato.Ano);
            Console.WriteLine(listMaisBarato.Valor);
            Console.WriteLine(listMaisBarato.Placa);

            var listMaisCaro = veiculos.Find(v => v.Valor == mCaro);

            var slaMan = new List<Veiculo>();
            slaMan.Add(new Veiculo { Proprietario = "Amplitude", Uf = "diferença", Placa = "de", Ano = 0, Valor = mCaro - mBarato });

            var listFinal = new List<Veiculo>();
            listFinal.Add(listMaisBarato);
            listFinal.Add(listMaisCaro);
            listFinal.Add(slaMan[0]);

            dgv_Exibir.DataSource =  listFinal ;




        }
    }


}
