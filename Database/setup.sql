DROP TABLE IF EXISTS article_author
DROP TABLE IF EXISTS article
DROP TABLE IF EXISTS author
DROP TABLE IF EXISTS journal

CREATE TABLE author (
	author_id INT IDENTITY(1,1) PRIMARY KEY,
	author_name NVARCHAR(100) NOT NULL
)

CREATE TABLE journal (
	journal_id INT IDENTITY(1,1) PRIMARY KEY,
	journal_name NVARCHAR(500) NOT NULL
)

CREATE TABLE article (
	article_id INT IDENTITY(1,1) PRIMARY KEY,
	article_title NVARCHAR(500) NOT NULL,
	article_year INT NOT NULL,
	article_abstract NVARCHAR(MAX),
	journal_id INT NOT NULL,
	FOREIGN KEY (journal_id) REFERENCES journal(journal_id)
)

CREATE TABLE article_author (
	article_author_id INT IDENTITY(1,1) PRIMARY KEY,
	article_id INT,
	author_id INT,
	FOREIGN KEY (article_id) REFERENCES article(article_id),
	FOREIGN KEY (author_id) REFERENCES author(author_id),
	UNIQUE(article_id, author_id)
)