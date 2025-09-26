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
            ("TEMPLATE-STANDARD-01", "Request inválida");

        #endregion Base

        #region Obter

        public static ErrorCatalogEntry IdNaoEncontrado =>
            ("TEMPLATE-GETBYID-01", "[id] não encontrado");

        #endregion Obter

        #region Command

        public static ErrorCatalogEntry NumeroIsNullOrEmpty =>
            ("TEMPLATE-CREATE-01", "[numero] obrigatório");

        public static ErrorCatalogEntry BlocoIsNullOrEmpty =>
            ("TEMPLATE-CREATE-02", "[bloco] obrigatório");

        #endregion Command
    }
}
