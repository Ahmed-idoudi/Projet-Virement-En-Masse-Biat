using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace ProjetBiat
{
    public class DatabaseService
    {
        private readonly string _connectionString;
        private readonly string _dbPath = "companies.db";

        public DatabaseService()
        {
            _connectionString = $"Data Source={_dbPath};Version=3;";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(_dbPath))
            {
                SQLiteConnection.CreateFile(_dbPath);
            }

            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Companies (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        RaisonSociale TEXT NOT NULL,
                        Adresse TEXT,
                        Activite TEXT,
                        RibSociete TEXT,
                        MatriculeFiscal TEXT,
                        Categorie TEXT,
                        DateCreated TEXT NOT NULL,
                        DateModified TEXT NOT NULL
                    )";

                using (var command = new SQLiteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Company> GetAllCompanies()
        {
            var companies = new List<Company>();

            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Companies ORDER BY RaisonSociale";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        companies.Add(new Company
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            RaisonSociale = reader["RaisonSociale"].ToString(),
                            Adresse = reader["Adresse"].ToString(),
                            Activite = reader["Activite"].ToString(),
                            RibSociete = reader["RibSociete"].ToString(),
                            MatriculeFiscal = reader["MatriculeFiscal"].ToString(),
                            Categorie = reader["Categorie"].ToString(),
                            DateCreated = DateTime.Parse(reader["DateCreated"].ToString()),
                            DateModified = DateTime.Parse(reader["DateModified"].ToString())
                        });
                    }
                }
            }

            return companies;
        }

        public Company GetCompanyById(int id)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Companies WHERE Id = @Id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Company
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                RaisonSociale = reader["RaisonSociale"].ToString(),
                                Adresse = reader["Adresse"].ToString(),
                                Activite = reader["Activite"].ToString(),
                                RibSociete = reader["RibSociete"].ToString(),
                                MatriculeFiscal = reader["MatriculeFiscal"].ToString(),
                                Categorie = reader["Categorie"].ToString(),
                                DateCreated = DateTime.Parse(reader["DateCreated"].ToString()),
                                DateModified = DateTime.Parse(reader["DateModified"].ToString())
                            };
                        }
                    }
                }
            }

            return null;
        }

        public int SaveCompany(Company company)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                if (company.Id == 0)
                {
                    // Insert new company
                    string query = @"
                        INSERT INTO Companies (RaisonSociale, Adresse, Activite, RibSociete, MatriculeFiscal, Categorie, DateCreated, DateModified)
                        VALUES (@RaisonSociale, @Adresse, @Activite, @RibSociete, @MatriculeFiscal, @Categorie, @DateCreated, @DateModified);
                        SELECT last_insert_rowid();";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@RaisonSociale", company.RaisonSociale ?? "");
                        command.Parameters.AddWithValue("@Adresse", company.Adresse ?? "");
                        command.Parameters.AddWithValue("@Activite", company.Activite ?? "");
                        command.Parameters.AddWithValue("@RibSociete", company.RibSociete ?? "");
                        command.Parameters.AddWithValue("@MatriculeFiscal", company.MatriculeFiscal ?? "");
                        command.Parameters.AddWithValue("@Categorie", company.Categorie ?? "");
                        command.Parameters.AddWithValue("@DateCreated", company.DateCreated.ToString("yyyy-MM-dd HH:mm:ss"));
                        command.Parameters.AddWithValue("@DateModified", company.DateModified.ToString("yyyy-MM-dd HH:mm:ss"));

                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
                else
                {
                    // Update existing company
                    string query = @"
                        UPDATE Companies 
                        SET RaisonSociale = @RaisonSociale, Adresse = @Adresse, Activite = @Activite, 
                            RibSociete = @RibSociete, MatriculeFiscal = @MatriculeFiscal, Categorie = @Categorie, 
                            DateModified = @DateModified
                        WHERE Id = @Id";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", company.Id);
                        command.Parameters.AddWithValue("@RaisonSociale", company.RaisonSociale ?? "");
                        command.Parameters.AddWithValue("@Adresse", company.Adresse ?? "");
                        command.Parameters.AddWithValue("@Activite", company.Activite ?? "");
                        command.Parameters.AddWithValue("@RibSociete", company.RibSociete ?? "");
                        command.Parameters.AddWithValue("@MatriculeFiscal", company.MatriculeFiscal ?? "");
                        command.Parameters.AddWithValue("@Categorie", company.Categorie ?? "");
                        command.Parameters.AddWithValue("@DateModified", company.DateModified.ToString("yyyy-MM-dd HH:mm:ss"));

                        command.ExecuteNonQuery();
                        return company.Id;
                    }
                }
            }
        }

        public bool DeleteCompany(int id)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Companies WHERE Id = @Id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}