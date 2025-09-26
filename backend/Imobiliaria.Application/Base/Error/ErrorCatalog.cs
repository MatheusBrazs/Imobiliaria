using System.Diagnostics.CodeAnalysis;

namespace Imobiliaria.Application.Base.Error;

[ExcludeFromCodeCoverage]
public static class ErrorCatalog
{
    [ExcludeFromCodeCoverage]
    public static class Apartamento
    {
        #region Base

        public static ErrorCatalogEntry RequestInvalida =>
            ("APARTAMENTO-BASE-01", "Request inválida");

        #endregion Base

        #region Obter

        public static ErrorCatalogEntry IdNaoEncontrado =>
            ("APARTAMENTO-OBTER-01", "[id] não encontrado");

        #endregion Obter

        #region Command

        public static ErrorCatalogEntry NumeroIsNullOrEmpty =>
            ("APARTAMENTO-COMMAND-01", "[numero] obrigatório");

        public static ErrorCatalogEntry BlocoIsNullOrEmpty =>
            ("APARTAMENTO-COMMAND-02", "[bloco] obrigatório");

        #endregion Command
    }
}
