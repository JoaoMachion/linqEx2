using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;

public class Aluno
{
    public string Nome { get; set; }
    public int Idade { get; set; }
    public double Nota { get; set; }
}

class Program
{
    static void Main()
    {
        // Definindo a string de conexão para SQLite
        string connStr = "Data Source=escola.db";
        List<Aluno> alunos = new List<Aluno>();

        using (SqliteConnection conn = new SqliteConnection(connStr))
        {
            conn.Open();
            
            string createTableSql = @"
                CREATE TABLE IF NOT EXISTS alunos (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    nome VARCHAR(100),
                    idade INT,
                    nota DOUBLE
                );";
            using (SqliteCommand cmdCreate = new SqliteCommand(createTableSql, conn))
            {
                cmdCreate.ExecuteNonQuery();
            }

            // Limpa a tabela para não duplicar os dados se rodar mais de uma vez
            string clearTableSql = "DELETE FROM alunos;";
            using (SqliteCommand cmdClear = new SqliteCommand(clearTableSql, conn))
            {
                cmdClear.ExecuteNonQuery();
            }

            string insertSql = @"
                INSERT INTO alunos (nome, idade, nota) VALUES
                ('João', 20, 8.0),
                ('Maria', 22, 9.5),
                ('Ana', 19, 7.0),
                ('Pedro', 23, 6.7);";
            using (SqliteCommand cmdInsert = new SqliteCommand(insertSql, conn))
            {
                cmdInsert.ExecuteNonQuery();
            }

            // ---------------------------------------------------------
            // Parte 2 do Exemplo 2: Lendo os dados com C#
            // ---------------------------------------------------------
            
            string sql = "SELECT nome, idade, nota FROM alunos";
            SqliteCommand cmd = new SqliteCommand(sql, conn);

            using (SqliteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Aluno aluno = new Aluno
                    {
                        Nome = reader.GetString(reader.GetOrdinal("nome")),
                        Idade = reader.GetInt32(reader.GetOrdinal("idade")),
                        Nota = reader.GetDouble(reader.GetOrdinal("nota"))
                    };
                    alunos.Add(aluno);
                }
            }
        }

        // LINQ: selecionando alunos com nota acima de 7, ordenando por nota decrescente
        var aprovados = from aluno in alunos
                        where aluno.Nota > 7
                        orderby aluno.Nota descending
                        select aluno;

        Console.WriteLine("Alunos aprovados:");
        foreach (var aluno in aprovados)
        {
            Console.WriteLine($"{aluno.Nome} - Nota: {aluno.Nota}");
        }
    }
}
