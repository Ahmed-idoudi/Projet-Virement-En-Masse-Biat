using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProjetBiat
{
    public partial class ColumnMappingForm : Form
    {
        public Dictionary<string, int> ColumnMapping { get; private set; }
        public ColumnMappingForm(List<string> columnNames)
        {
            InitializeComponent();
            // Populate combo boxes with column names
            foreach (var name in columnNames)
            {
                cmbRibBenef.Items.Add(name);
                cmbMontant.Items.Add(name);
                cmbNom.Items.Add(name);
                cmbPrenom.Items.Add(name);
                cmbReference.Items.Add(name);
                cmbMois.Items.Add(name);
                cmbAnnee.Items.Add(name);
            }
            if (columnNames.Count > 0)
            {
                cmbRibBenef.SelectedIndex = 0;
                cmbMontant.SelectedIndex = 0;
                cmbNom.SelectedIndex = 0;
                cmbPrenom.SelectedIndex = 0;
                cmbReference.SelectedIndex = 0;
                cmbMois.SelectedIndex = 0;
                cmbAnnee.SelectedIndex = 0;
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            ColumnMapping = new Dictionary<string, int>
            {
                { "RIB", cmbRibBenef.SelectedIndex },
                { "Montant", cmbMontant.SelectedIndex },
                { "Nom", cmbNom.SelectedIndex },
                { "Prenom", cmbPrenom.SelectedIndex },
                { "Reference", cmbReference.SelectedIndex },
                { "Mois", cmbMois.SelectedIndex },
                { "Annee", cmbAnnee.SelectedIndex }
            };
            DialogResult = DialogResult.OK;
            Close();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}