using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace OrionWinForms
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
            this.MaximumSize = this.Size;
            this.MinimumSize = this.Size;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }
        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

            dtpDataNascimento.Value = DateTime.Now.Date;
            dtpDataAdmissao.Value = DateTime.Now.Date;
            dtpDataBatismo.Value = DateTime.Now.Date;
            LoadData();

        }

        private void PreencherCombo<T>(ComboBox comboBox, List<T> items, string displayMember, string valueMember)
        {
            comboBox.DataSource = items.ToList();
            comboBox.DisplayMember = displayMember;
            comboBox.ValueMember = valueMember;
            if (limparSelecao)
                comboBox.SelectedIndex = -1;
        }

        private void LoadData()
        {
            try
            {
                using (var db = new OrionDBContext())
                {
                    var ufs = db.UF.OrderBy(u => u.Sigla).ToList();
                    PreencherCombo(cbxUFNascimento, ufs, "Sigla", "Id", true);
                    PreencherCombo(cbxUFAddress, ufs, "Sigla", "Id", true);

                    PreencherCombo(cbxGenero, db.Gender.OrderBy(g => g.Name).ToList(), "Name", "Id", true);

                    var setores = db.Sector.OrderBy(s => s.Number).ToList();
                    PreencherCombo(cbxSetorAnterior, setores, "Name", "Id", true);
                    PreencherCombo(cbxSetorAtual, setores, "Name", "Id", true);

                    var igrejas = db.Church.OrderBy(c => c.Name).ToList();
                    PreencherCombo(cbxCongregacaoAnterior, igrejas, "Name", "Id", true);
                    PreencherCombo(cbxCongregacaoAtual, igrejas, "Name", "Id", true);
                    PreencherCombo(cbxIgrejaDeBatismo, igrejas, "Name", "Id", true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Alerta de Erro de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
