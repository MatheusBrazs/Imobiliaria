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

        public static ErrorCatalogEntry IdInvalido =>
            ("APARTAMENTO-COMMAND-01", "[id] inválido");

        public static ErrorCatalogEntry NumeroInvalido =>
            ("APARTAMENTO-COMMAND-02", "[numero] inválido");

        public static ErrorCatalogEntry BlocoInvalido =>
            ("APARTAMENTO-COMMAND-03", "[bloco] inválido");

        #endregion Command
    }

    public static class Cliente
    {
        #region Base

        public static ErrorCatalogEntry RequestInvalida =>
            ("CLIENTE-BASE-01", "Request inválida");

        #endregion Base

        #region Obter

        public static ErrorCatalogEntry IdNaoEncontrado =>
            ("CLIENTE-OBTER-01", "[id] não encontrado");

        #endregion Obter

        #region Command

        public static ErrorCatalogEntry IdInvalido =>
            ("CLIENTE-COMMAND-01", "[id] inválido");

        public static ErrorCatalogEntry NomeInvalido =>
            ("CLIENTE-COMMAND-02", "[nome] inválido");

        public static ErrorCatalogEntry EmailInvalido =>
            ("CLIENTE-COMMAND-03", "[email] inválido");

        public static ErrorCatalogEntry CpfInvalido =>
            ("CLIENTE-COMMAND-04", "[cpf] inválido");

        public static ErrorCatalogEntry CpfJaCadastrado =>
            ("CLIENTE-COMMAND-05", "[cpf] já cadastrado");

        #endregion Command
    }

    public static class Reserva
    {
        #region Obter

        public static ErrorCatalogEntry IdNaoEncontrado =>
            ("RESERVA-OBTER-01", "[id] não encontrado");

        #endregion Obter
    }

    public static class Venda
    {
        #region Obter

        public static ErrorCatalogEntry IdNaoEncontrado =>
            ("VENDA-OBTER-01", "[id] não encontrado");

        #endregion Obter
    }
}
