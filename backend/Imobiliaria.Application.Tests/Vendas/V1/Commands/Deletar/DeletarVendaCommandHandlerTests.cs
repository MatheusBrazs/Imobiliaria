using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Imobiliaria.Application.Vendas.V1.Commands.Deletar;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Vendas;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Imobiliaria.Application.Tests.Vendas.V1.Commands.Deletar
{
    public class DeletarVendaCommandHandlerTests
    {
        private readonly Mock<IVendaRepository> _vendaRepositoryMock;
        private readonly Mock<IApartamentoRepository> _apartamentoRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<DeletarVendaCommandHandler>> _loggerMock;
        private readonly DeletarVendaCommandHandler _handler;

        public DeletarVendaCommandHandlerTests()
        {
            _vendaRepositoryMock = new Mock<IVendaRepository>();
            _apartamentoRepositoryMock = new Mock<IApartamentoRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<DeletarVendaCommandHandler>>();

            _handler = new DeletarVendaCommandHandler(
                _vendaRepositoryMock.Object,
                _apartamentoRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _loggerMock.Object
            );
        }

        [Fact(DisplayName = "Deve retornar erro quando a venda não existir")]
        public async Task Handle_ShouldReturnError_WhenVendaNotFound()
        {
            // Arrange
            var command = new DeletarVendaCommand(Guid.NewGuid());
            _vendaRepositoryMock.Setup(r => r.FindAsync(command.Id))
                                .ReturnsAsync((Venda)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeFalse();
            result.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            _vendaRepositoryMock.Verify(v => v.RemoveAsync(It.IsAny<Venda>()), Times.Never);
            _apartamentoRepositoryMock.Verify(a => a.UpdateAsync(It.IsAny<Apartamento>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Never);
        }

        [Fact(DisplayName = "Deve remover venda e reservar apartamento quando existir")]
        public async Task Handle_ShouldRemoveVenda_WhenExists()
        {
            // Arrange
            var apartamento = new Apartamento(202, "B");
            var venda = new Venda(Guid.NewGuid(), apartamento.Id, 5000m);

            var command = new DeletarVendaCommand(venda.Id);

            _vendaRepositoryMock.Setup(r => r.FindAsync(command.Id))
                                .ReturnsAsync(venda);

            _apartamentoRepositoryMock.Setup(a => a.FindAsync(venda.ApartamentoId))
                                      .ReturnsAsync(apartamento);

            _vendaRepositoryMock.Setup(r => r.RemoveAsync(venda))
                                .Returns(Task.CompletedTask);

            _apartamentoRepositoryMock.Setup(a => a.UpdateAsync(apartamento))
                                      .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.SaveAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Data.Should().BeNull(); // esse handler não retorna data
            _vendaRepositoryMock.Verify(v => v.RemoveAsync(venda), Times.Once);
            _apartamentoRepositoryMock.Verify(a => a.UpdateAsync(apartamento), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Once);
        }
    }
}
