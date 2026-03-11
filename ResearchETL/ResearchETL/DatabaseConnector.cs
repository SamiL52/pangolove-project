using System;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json.Serialization;

namespace ResearchETL
{
	public class DatabaseConnector
	{
		private readonly string _connectionString;
		public DatabaseConnector()
		{
			_connectionString = Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING");
		}

		public async Task uploadJsonToDatabaseAsync(string json)
		{
			string sql = """
				DECLARE @Articles TABLE (
					JournalName NVARCHAR(500),
					Title NVARCHAR(500),
					Year INT,
					AuthorList NVARCHAR(MAX),
					Abstract NVARCHAR(MAX)
				);

				INSERT INTO @Articles
				SELECT JournalName, Title, Year, Author, Abstract
				FROM OPENJSON(@json)
				WITH (
					JournalName NVARCHAR(500),
					Title NVARCHAR(500),
					Year INT,
					Author NVARCHAR(MAX),
					Abstract NVARCHAR(MAX)
				);

				INSERT INTO journal (journal_name)
				SELECT DISTINCT TRIM(JournalName)
				FROM @Articles a
				WHERE NOT EXISTS (
					SELECT 1 FROM journal j WHERE j.journal_name = TRIM(a.JournalName)
				);

				INSERT INTO author (author_name)
				SELECT DISTINCT TRIM(value)
				FROM @Articles
				CROSS APPLY STRING_SPLIT(AuthorList, ',')
				WHERE NOT EXISTS (
					SELECT 1 FROM author a WHERE a.author_name = TRIM(value)
				);

				INSERT INTO article (article_title, article_year, article_abstract, journal_id)
				SELECT
					a.Title,
					a.Year,
					a.Abstract,
					j.journal_id
				FROM @Articles a
				JOIN Journal j
				ON j.journal_name = a.JournalName;

				INSERT INTO article_author (author_id, article_id)
				SELECT
					au.author_id,
					ar.article_id
				FROM @Articles a
				JOIN article ar
					ON ar.article_title = a.Title
				JOIN journal j
					ON j.journal_name = a.JournalName
				CROSS APPLY STRING_SPLIT(a.AuthorList, ',') s
				JOIN author au
					ON au.author_name = TRIM(s.value);
				""";

			await using SqlConnection conn = new SqlConnection(_connectionString);
			await conn.OpenAsync();

			using SqlCommand cmd = new SqlCommand(sql, conn);

			cmd.Parameters.Add("@json", System.Data.SqlDbType.NVarChar, -1).Value = json;
			await cmd.ExecuteNonQueryAsync();
		}
	}
}
