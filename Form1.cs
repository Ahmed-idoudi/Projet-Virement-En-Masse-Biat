using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;

namespace ProjetBiat
{
    public partial class Form1 : Form
    {
        private string selectedExcelFile = "";
        private List<string[]> excelData = null;
        private DatabaseService databaseService;
        private Company currentCompany;
        private bool isNewCompany = false;
        private Dictionary<string, int> columnMapping = null;

        public Form1()
        {
            InitializeComponent();
            // EPPlus 4.5.3.3 doesn't require explicit licensing
            this.Resize += Form1_Resize;
            Form1_Resize(this, EventArgs.Empty);

            // Load logos
            LoadLogos();

            // Bring close button to front
            if (btnClose3 != null)
            {
                btnClose3.BringToFront();
            }

            // Initialize database service
            databaseService = new DatabaseService();

            // Load companies into combo box
            LoadCompanies();

            // Set up event handlers
            SetupEventHandlers();

            // Wire up new button events
            button2.Click += btnClear_Click;
            button3.Click += btnGenerateText_Click;
            button1.Click += btnViewLog_Click;
        }

        private void LoadLogos()
        {
            try
            {
                string debugPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory);

                // Load Softway logo
                string softwayLogoPath = Path.Combine(debugPath, "softway logo.png");
                if (File.Exists(softwayLogoPath))
                {
                    pictureBoxSoftway.Image = Image.FromFile(softwayLogoPath);
                }

                // Load Sage Partner logo
                string sagePartnerLogoPath = Path.Combine(debugPath, "SagePartnerLogo.png");
                if (File.Exists(sagePartnerLogoPath))
                {
                    pictureBoxSagePartner.Image = Image.FromFile(sagePartnerLogoPath);
                }
            }
            catch (Exception ex)
            {
                // Log error but don't crash the application
                System.Diagnostics.Debug.WriteLine($"Error loading logos: {ex.Message}");
            }
        }

        private void btnClose3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (btnClose3 != null)
            {
                btnClose3.Location = new System.Drawing.Point(this.Width - btnClose3.Width - 10, 10);
                btnClose3.BringToFront();
            }

            // Reposition Sage Partner logo to stay on the right
            if (pictureBoxSagePartner != null)
            {
                pictureBoxSagePartner.Location = new System.Drawing.Point(this.Width - pictureBoxSagePartner.Width - 40, 10);
            }

            // Center the subtitle text
            if (lblSubtitle != null)
            {
                int centerX = (this.Width - lblSubtitle.Width) / 2;
                lblSubtitle.Location = new System.Drawing.Point(centerX, 20);
            }
        }

        private void btnSelectExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Excel files (*.xlsx;*.xls)|*.xlsx;*.xls|All files (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedExcelFile = openFileDialog.FileName;
                    txtExcelPath.Text = selectedExcelFile;
                    LoadExcelData();
                }
            }
        }

        // Comment out the btnMapColumns_Click event handler and any code that references btnMapColumns
        // private void btnMapColumns_Click(object sender, EventArgs e)
        // {
        //     if (excelData == null || excelData.Count == 0)
        //     {
        //         MessageBox.Show("Veuillez d'abord charger un fichier Excel.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //         return;
        //     }
        //     // Get column names from DataGridView or default names
        //     List<string> columnNames = new List<string>();
        //     if (dataGridView1.DataSource is DataTable dt)
        //     {
        //         foreach (DataColumn col in dt.Columns)
        //             columnNames.Add(col.ColumnName);
        //     }
        //     else if (excelData.Count > 0)
        //     {
        //         for (int i = 0; i < excelData[0].Length; i++)
        //             columnNames.Add($"Column{i + 1}");
        //     }
        //     using (var dlg = new ColumnMappingForm(columnNames))
        //     {
        //         if (dlg.ShowDialog() == DialogResult.OK)
        //         {
        //             columnMapping = dlg.ColumnMapping;
        //             MessageBox.Show("Mapping des colonnes enregistré.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //         }
        //     }
        // }

        private void LoadExcelData()
        {
            try
            {
                excelData = SimpleExcelProcessor.ReadExcelFile(selectedExcelFile);

                // Convert to DataTable for display
                DataTable dt = new DataTable();
                if (excelData.Count > 0)
                {
                    // Add columns
                    for (int i = 0; i < excelData[0].Length; i++)
                    {
                        dt.Columns.Add($"Column{i + 1}");
                    }

                    // Add rows
                    foreach (string[] row in excelData)
                    {
                        DataRow dataRow = dt.NewRow();
                        for (int i = 0; i < row.Length; i++)
                        {
                            dataRow[i] = row[i];
                        }
                        dt.Rows.Add(dataRow);
                    }
                }

                dataGridView1.DataSource = dt;
                label1.Text = $"Loaded {excelData.Count} rows from Excel file";
                // Reset mapping when new file is loaded
                columnMapping = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading Excel file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateAllFields(out List<int> invalidRows, out string errorMessages)
        {
            invalidRows = new List<int>();
            StringBuilder errors = new StringBuilder();
            // Validate company RIB
            string ribSociete = txtRibSociete.Text.Trim();
            if (ribSociete.Length != 20 || !ribSociete.All(char.IsDigit))
                errors.AppendLine("Le RIB de la société doit contenir exactement 20 chiffres.");
            // Validate company name
            if (string.IsNullOrWhiteSpace(txtRaisonSociale.Text) || txtRaisonSociale.Text.Length > 30)
                errors.AppendLine("La raison sociale est obligatoire et doit faire au maximum 30 caractères.");
            // Validate Excel data rows
            if (excelData != null)
            {
                for (int i = 0; i < excelData.Count; i++)
                {
                    var row = excelData[i];
                    bool rowInvalid = false;
                    // RIB bénéficiaire (col 3)
                    int ribIdx = columnMapping != null && columnMapping.ContainsKey("RIB") ? columnMapping["RIB"] : 3;
                    string rib = row.Length > ribIdx ? row[ribIdx].Trim() : "";
                    if (rib.Length != 20 || !rib.All(char.IsDigit))
                    {
                        errors.AppendLine($"Ligne {i + 1}: RIB bénéficiaire invalide (doit contenir 20 chiffres).");
                        rowInvalid = true;
                    }
                    // Montant (col 4)
                    int montantIdx = columnMapping != null && columnMapping.ContainsKey("Montant") ? columnMapping["Montant"] : 4;
                    string montant = row.Length > montantIdx ? row[montantIdx].Trim() : "";
                    if (!decimal.TryParse(montant, out decimal montantVal) || montantVal < 0)
                    {
                        errors.AppendLine($"Ligne {i + 1}: Montant invalide (doit être un nombre positif).");
                        rowInvalid = true;
                    }
                    // Nom Bénéficiaire (col 1 + 2)
                    int nomIdx = columnMapping != null && columnMapping.ContainsKey("Nom") ? columnMapping["Nom"] : 1;
                    int prenomIdx = columnMapping != null && columnMapping.ContainsKey("Prenom") ? columnMapping["Prenom"] : 2;
                    string nom = row.Length > nomIdx ? row[nomIdx].Trim() : "";
                    string prenom = row.Length > prenomIdx ? row[prenomIdx].Trim() : "";
                    string nomComplet = (nom + " " + prenom).Trim();
                    if (string.IsNullOrWhiteSpace(nomComplet) || nomComplet.Length > 30)
                    {
                        errors.AppendLine($"Ligne {i + 1}: Nom bénéficiaire invalide (obligatoire, max 30 caractères).");
                        rowInvalid = true;
                    }
                    // Référence Benef (col 0)
                    int refIdx = columnMapping != null && columnMapping.ContainsKey("Reference") ? columnMapping["Reference"] : 0;
                    string refBenef = row.Length > refIdx ? row[refIdx].Trim() : "";
                    if (string.IsNullOrWhiteSpace(refBenef) || refBenef.Length > 20)
                    {
                        errors.AppendLine($"Ligne {i + 1}: Référence bénéficiaire invalide (obligatoire, max 20 caractères).");
                        rowInvalid = true;
                    }
                    if (rowInvalid) invalidRows.Add(i);
                }
            }
            errorMessages = errors.ToString();
            return errorMessages.Length == 0;
        }

        private void btnGenerateText_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedExcelFile))
            {
                MessageBox.Show("Please select an Excel file first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (excelData == null || excelData.Count == 0)
            {
                MessageBox.Show("No data loaded from Excel file.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Validate all fields
            if (!ValidateAllFields(out List<int> invalidRows, out string errorMessages))
            {
                // Highlight invalid rows in DataGridView
                if (dataGridView1.DataSource is DataTable dt)
                {
                    foreach (DataGridViewRow dgRow in dataGridView1.Rows)
                    {
                        dgRow.DefaultCellStyle.BackColor = SystemColors.Window;
                    }
                    foreach (int idx in invalidRows)
                    {
                        if (idx < dataGridView1.Rows.Count)
                            dataGridView1.Rows[idx].DefaultCellStyle.BackColor = Color.LightPink;
                    }
                }
                MessageBox.Show("Erreurs de validation:\n" + errorMessages, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Clear highlights if all valid
            if (dataGridView1.DataSource is DataTable dt2)
            {
                foreach (DataGridViewRow dgRow in dataGridView1.Rows)
                {
                    dgRow.DefaultCellStyle.BackColor = SystemColors.Window;
                }
            }
            try
            {
                GenerateTextFile();
                MessageBox.Show("Text file generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating text file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateTextFile()
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.RestoreDirectory = true;
                saveFileDialog.FileName = "Generated_Output.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Create company info object
                    CompanyInfo companyInfo = new CompanyInfo
                    {
                        RaisonSociale = txtRaisonSociale.Text,
                        Adresse = txtAdresse.Text,
                        Activite = txtActivite.Text,
                        RibSociete = txtRibSociete.Text,
                        MatriculeFiscal = txtMatriculeFiscal.Text,
                        Categorie = txtCategorie.Text
                    };

                    // Generate the text file
                    SimpleExcelProcessor.GenerateTextFile(excelData, companyInfo, saveFileDialog.FileName);

                    // --- Logging and Audit Trail ---
                    try
                    {
                        string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "generation_log.txt");
                        string auditDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Audit");
                        if (!Directory.Exists(auditDir))
                            Directory.CreateDirectory(auditDir);
                        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        string auditFile = Path.Combine(auditDir, $"output_{timestamp}.txt");
                        File.Copy(saveFileDialog.FileName, auditFile, true);
                        string user = WindowsIdentity.GetCurrent()?.Name ?? "UnknownUser";
                        string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] User: {user}, File: {saveFileDialog.FileName}, AuditCopy: {auditFile}, Company: {companyInfo.RaisonSociale}, Records: {excelData?.Count ?? 0}" + Environment.NewLine;
                        File.AppendAllText(logPath, logEntry);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erreur lors de la journalisation: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    // --- End Logging ---
                }
            }
        }

        private void btnViewLog_Click(object sender, EventArgs e)
        {
            string logPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "generation_log.txt");
            if (System.IO.File.Exists(logPath))
            {
                System.Diagnostics.Process.Start("notepad.exe", logPath);
            }
            else
            {
                MessageBox.Show("Aucun journal trouvé.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all inputs
            txtExcelPath.Text = "";
            txtRaisonSociale.Text = "";
            txtAdresse.Text = "";
            txtActivite.Text = "";
            txtRibSociete.Text = "";
            txtMatriculeFiscal.Text = "";
            txtCategorie.Text = "";
            dataGridView1.DataSource = null;
            excelData = null;
            selectedExcelFile = "";
            label1.Text = "Ready";
        }

        #region Company Management

        private void SetupEventHandlers()
        {
            // Add text changed events to enable save button
            txtRaisonSociale.TextChanged += OnCompanyDataChanged;
            txtAdresse.TextChanged += OnCompanyDataChanged;
            txtActivite.TextChanged += OnCompanyDataChanged;
            txtRibSociete.TextChanged += OnCompanyDataChanged;
            txtMatriculeFiscal.TextChanged += OnCompanyDataChanged;
            txtCategorie.TextChanged += OnCompanyDataChanged;
        }

        private void LoadCompanies()
        {
            try
            {
                var companies = databaseService.GetAllCompanies();
                cboCompanies.Items.Clear();

                // Add "New Company" option
                cboCompanies.Items.Add(new Company { Id = 0, RaisonSociale = "Nouvelle Société" });

                // Add existing companies
                foreach (var company in companies)
                {
                    cboCompanies.Items.Add(company);
                }

                if (cboCompanies.Items.Count > 0)
                {
                    cboCompanies.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading companies: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboCompanies_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCompanies.SelectedItem is Company selectedCompany)
            {
                if (selectedCompany.Id == 0)
                {
                    // New company
                    ClearCompanyFields();
                    currentCompany = new Company();
                    isNewCompany = true;
                    btnSaveCompany.Text = "Créer";
                    btnDeleteCompany.Enabled = false;
                }
                else
                {
                    // Existing company
                    LoadCompanyData(selectedCompany);
                    currentCompany = selectedCompany;
                    isNewCompany = false;
                    btnSaveCompany.Text = "Sauvegarder";
                    btnDeleteCompany.Enabled = true;
                }
            }
        }

        private void btnNewCompany_Click(object sender, EventArgs e)
        {
            cboCompanies.SelectedIndex = 0; // Select "Nouvelle Société"
        }

        private void btnSaveCompany_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(txtRaisonSociale.Text))
                {
                    MessageBox.Show("Le nom de la société est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRaisonSociale.Focus();
                    return;
                }

                // Update current company with form data
                currentCompany.RaisonSociale = txtRaisonSociale.Text.Trim();
                currentCompany.Adresse = txtAdresse.Text.Trim();
                currentCompany.Activite = txtActivite.Text.Trim();
                currentCompany.RibSociete = txtRibSociete.Text.Trim();
                currentCompany.MatriculeFiscal = txtMatriculeFiscal.Text.Trim();
                currentCompany.Categorie = txtCategorie.Text.Trim();
                currentCompany.DateModified = DateTime.Now;

                // Save to database
                int savedId = databaseService.SaveCompany(currentCompany);

                if (isNewCompany)
                {
                    currentCompany.Id = savedId;
                    MessageBox.Show("Société créée avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Société mise à jour avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Reload companies and select the current one
                LoadCompanies();
                SelectCompanyById(savedId);

                // Disable save button
                btnSaveCompany.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la sauvegarde: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCompany_Click(object sender, EventArgs e)
        {
            if (currentCompany == null || currentCompany.Id == 0)
            {
                MessageBox.Show("Aucune société sélectionnée pour suppression.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer la société '{currentCompany.RaisonSociale}' ?",
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    databaseService.DeleteCompany(currentCompany.Id);
                    MessageBox.Show("Société supprimée avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reload companies and select first one
                    LoadCompanies();
                    if (cboCompanies.Items.Count > 0)
                    {
                        cboCompanies.SelectedIndex = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la suppression: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadCompanyData(Company company)
        {
            txtRaisonSociale.Text = company.RaisonSociale ?? "";
            txtAdresse.Text = company.Adresse ?? "";
            txtActivite.Text = company.Activite ?? "";
            txtRibSociete.Text = company.RibSociete ?? "";
            txtMatriculeFiscal.Text = company.MatriculeFiscal ?? "";
            txtCategorie.Text = company.Categorie ?? "";

            // Disable save button initially
            btnSaveCompany.Enabled = false;
        }

        private void ClearCompanyFields()
        {
            txtRaisonSociale.Text = "";
            txtAdresse.Text = "";
            txtActivite.Text = "";
            txtRibSociete.Text = "";
            txtMatriculeFiscal.Text = "";
            txtCategorie.Text = "";

            // Enable save button for new company
            btnSaveCompany.Enabled = true;
        }

        private void SelectCompanyById(int id)
        {
            for (int i = 0; i < cboCompanies.Items.Count; i++)
            {
                if (cboCompanies.Items[i] is Company company && company.Id == id)
                {
                    cboCompanies.SelectedIndex = i;
                    break;
                }
            }
        }

        private void OnCompanyDataChanged(object sender, EventArgs e)
        {
            // Enable save button when data changes
            if (currentCompany != null)
            {
                btnSaveCompany.Enabled = true;
            }
        }

        #endregion

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
