namespace Imobiliaria.Domain.Base
{
    public class Paginacao<T> where T : class
    {
        private readonly int TamanhoPaginaPadrao;

        public int TamanhoPagina { get; set; }
        public int NumeroPagina { get; set; }
        public long TotalItens { get; set; }
        public long TotalPaginas { get; set; }
        public IEnumerable<T> PaginacaoData { get; set; }

        public Paginacao(int tamanhoPadrao = 10)
        {
            TamanhoPagina = tamanhoPadrao;
            NumeroPagina = 1;
            PaginacaoData = new List<T>();
            TamanhoPaginaPadrao = tamanhoPadrao;
        }

        public Paginacao(int tamanhoPagina,
            int numeroPagina,
            long totalItens,
            long totalPagina)
        {
            TamanhoPagina = tamanhoPagina;
            NumeroPagina = numeroPagina;
            TotalItens = totalItens;
            TotalPaginas = totalPagina;
        }

        public int GetSkip()
        {
            return (NumeroPagina - 1) * TamanhoPagina;
        }

        public long GetTotalPaginas()
        {
            var totalPages = (double)TotalItens / TamanhoPagina;
            var roundedTotalPages = (long)Math.Ceiling(totalPages);

            return roundedTotalPages;
        }
    }
}
