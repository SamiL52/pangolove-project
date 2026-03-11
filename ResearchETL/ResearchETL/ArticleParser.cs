using System;
using System.Reflection;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace ResearchETL
{
	public class Article
	{
		public string JournalName { get; set; }
		public string Title { get; set; }
		public int Year { get; set; }
		public string Author { get; set; }
		public string Abstract { get; set; }
	}

	public class ArticleParser
	{
		public List<Article> ParseArticles(string inputText)
		{
			List<Article> result = new List<Article>();

            string[] articles = Regex.Split(inputText, @"\r?\n(?=\d+\.\s\S)");

            foreach (string articleText in articles)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(articleText))
                        continue;

                    List<string> lines = articleText.Split('\n')
                        .Select(l => l.Trim())
                        .ToList();

                    int index = 0;
                
                    Match yearMatch = Regex.Match(lines[0], @"\b(19|20)\d{2}\b");
                    int year = int.Parse(yearMatch.Success ? yearMatch.Value : "");

                    string journalName = "";
                    while (lines[index] != "")
                    {
                        journalName += lines[index++];
                    }
                    journalName = journalName.Substring(journalName.IndexOf(' ') + 1);
                    journalName = journalName.Trim();

                    // skip blank lines
                    while (index < lines.Count && (lines[index] == "\n" || lines[index] == ""))
                    {
                        index++;
                    }

                    string title = "";
                    while (lines[index] != "")
                    {
                        title += lines[index++];
                    }
                    title = title.Trim();

                    // skip blank lines and any foreign language comments
                    while (index < lines.Count && (lines[index] == "\n" || lines[index] == "" || lines[index].StartsWith("[Article in")))
                    {
                        index++;
                    }

                    string authors = "";
                    while (lines[index] != "")
                    {
                        authors += lines[index++];
                    }
                    authors = CleanAuthorNames(authors);

                    // consider all remaining paragraphs to be abstract
                    List<string> abstractParts = new List<string>();
                    List<string> paragraph = new List<string>();

                    for (; index < lines.Count; index++)
                    {
                        string line = lines[index];

                        if (string.IsNullOrWhiteSpace(line))
                        {
                            if (paragraph.Count > 0)
                            {
                                string p = string.Join(" ", paragraph).Trim();

                                if (!p.StartsWith("Author information:") &&
                                    !p.StartsWith("©") &&
                                    !p.StartsWith("DOI") &&
                                    !p.StartsWith("PMID") &&
                                    !p.StartsWith("PMCID"))
                                {
                                    abstractParts.Add(p);
                                }

                                paragraph.Clear();
                            }
                        }
                        else
                        {
                            if (!line.StartsWith("DOI") && !line.StartsWith("PMID") && !line.StartsWith("PMCID"))
                                paragraph.Add(line);
                        }
                    }

                    if (paragraph.Count > 0)
                    {
                        string p = string.Join(" ", paragraph).Trim();

                        if (!p.StartsWith("Author information:") &&
                            !p.StartsWith("©"))
                        {
                            abstractParts.Add(p);
                        }
                    }

                    result.Add(new Article
                    {
                        JournalName = journalName,
                        Title = title,
                        Year = year,
                        Author = authors,
                        Abstract = string.Join("\n\n", abstractParts)
                    });
                }
                catch
                {
                    continue;
                }
            }

            return result;
		}

        public string CleanAuthorNames(string input)
        {
            string result = Regex.Replace(input, @"\([^)]*\)", "");
            result = Regex.Replace(result, @"\.\s*$", "");

            return result.Trim();
        }
	}
}
