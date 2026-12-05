using Microsoft.EntityFrameworkCore;

namespace InstaFakeAnalyzer.Data;

internal static class NoticiasSqliteUpgrade
{
    public static void Aplicar(AppDbContext db)
    {
        using var transacao = db.Database.BeginTransaction();
        var tabelaLegadaExiste = db.Database.SqlQueryRaw<int>("""
            SELECT COUNT(*) AS Value FROM pragma_table_info('Noticia')
            WHERE name = 'snAnalizada' COLLATE NOCASE
            """).Single() > 0;
        if (tabelaLegadaExiste)
            db.Database.ExecuteSqlRaw("ALTER TABLE Noticia RENAME TO NoticiaLegada");

        var tabelaPluralExiste = db.Database.SqlQueryRaw<int>("""
            SELECT COUNT(*) AS Value FROM sqlite_master
            WHERE type = 'table' AND name = 'noticias' COLLATE NOCASE
            """).Single() > 0;

        var tabelaAtualExiste = db.Database.SqlQueryRaw<int>("""
            SELECT COUNT(*) AS Value FROM sqlite_master
            WHERE type = 'table' AND name = 'Noticia' COLLATE NOCASE
            """).Single() > 0;
        if (!tabelaAtualExiste && tabelaPluralExiste)
        {
            db.Database.ExecuteSqlRaw("ALTER TABLE noticias RENAME TO Noticia");
        }
        else if (tabelaLegadaExiste)
        {
            db.Database.ExecuteSqlRaw("""
                CREATE TABLE Noticia (
                    noticia_id INTEGER PRIMARY KEY AUTOINCREMENT,
                    titulo TEXT NOT NULL,
                    texto TEXT NOT NULL,
                    imagem TEXT,
                    categoria_id INTEGER,
                    hash_conteudo TEXT,
                    cadastrado_por INTEGER,
                    visualizacoes INTEGER NOT NULL DEFAULT 0,
                    verdadeiro_ia INTEGER,
                    justificativa TEXT,
                    modelo_ia TEXT,
                    confianca_ia TEXT,
                    data_classificacao_ia TEXT,
                    verdadeiro_final INTEGER,
                    verificado INTEGER NOT NULL DEFAULT 0,
                    verificado_por INTEGER,
                    data_verificacao TEXT,
                    embedding TEXT
                )
                """);

            db.Database.ExecuteSqlRaw("""
                INSERT INTO Noticia (
                    noticia_id, titulo, texto, justificativa, verdadeiro_ia, data_classificacao_ia
                )
                SELECT Id, COALESCE(NULLIF(substr(trim(Conteudo), 1, 120), ''), 'Notícia sem título'),
                       COALESCE(Conteudo, ''), Justificativa,
                       CASE WHEN snAnalizada = 1 AND snFalsa IS NOT NULL THEN NOT snFalsa END,
                       CASE WHEN snAnalizada = 1 AND snFalsa IS NOT NULL THEN DataCadastro END
                FROM NoticiaLegada
                """);
        }

        transacao.Commit();
    }
}
