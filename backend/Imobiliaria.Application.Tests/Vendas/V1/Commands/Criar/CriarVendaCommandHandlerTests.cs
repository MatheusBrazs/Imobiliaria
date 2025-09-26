using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Imobiliaria.Application.Vendas.V1.Commands.Criar;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Reservas;
using Imobiliaria.Domain.Entities.Vendas;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Imobiliaria.Application.Tests.Vendas.V1.Commands.Criar
{
    public class CriarVendaCommandHandlerTests
    {
        private readonly Mock<IVendaRepository> _vendaRepositoryMock;
        private readonly Mock<IReservaRepository> _reservaRepositoryMock;
        private readonly Mock<IApartamentoRepository> _apartamentoRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<CriarVendaCommandHandler>> _loggerMock;
        private readonly CriarVendaCommandHandler _handler;

        public CriarVendaCommandHandlerTests()
        {
            _vendaRepositoryMock = new Mock<IVendaRepository>();
            _reservaRepositoryMock = new Mock<IReservaRepository>();
            _apartamentoRepositoryMock = new Mock<IApartamentoRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<CriarVendaCommandHandler>>();

            _handler = new CriarVendaCommandHandler(
                _vendaRepositoryMock.Object,
                _reservaRepositoryMock.Object,
                _apartamentoRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _loggerMock.Object
            );
        }

        [Fact(DisplayName = "Deve retornar erro quando a reserva não existir")]
        public async Task Handle_ShouldReturnError_WhenReservaNotFound()
        {
            // Arrange
            var command = new CriarVendaCommand(Guid.NewGuid(), 1000m);
            _reservaRepositoryMock.Setup(r => r.FindAsync(command.ReservaId))
                                  .ReturnsAsync((Reserva)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeFalse();
            result.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            _vendaRepositoryMock.Verify(v => v.AddAsync(It.IsAny<Venda>()), Times.Never);
            _apartamentoRepositoryMock.Verify(a => a.UpdateAsync(It.IsAny<Apartamento>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Never);
        }

        [Fact(DisplayName = "Deve criar venda e atualizar apartamento quando reserva existir")]
        public async Task Handle_ShouldCreateVenda_WhenReservaExists()
        {
            // Arrange
            var apartamento = new Apartamento(101, "A");
            var reserva = new Reserva(Guid.NewGuid(), apartamento.Id);
            var command = new CriarVendaCommand(reserva.Id, 3500m);

            _reservaRepositoryMock.Setup(r => r.FindAsync(command.ReservaId))
                                  .ReturnsAsync(reserva);

            _apartamentoRepositoryMock.Setup(a => a.FindAsync(reserva.ApartamentoId))
                                      .ReturnsAsync(apartamento);

            _vendaRepositoryMock.Setup(v => v.AddAsync(It.IsAny<Venda>()))
                                .Returns(Task.CompletedTask);

            _apartamentoRepositoryMock.Setup(a => a.UpdateAsync(apartamento))
                                      .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.SaveAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Data.Should().NotBeNull().And.BeOfType<CriarVendaCommandResponse>();

            _vendaRepositoryMock.Verify(v => v.AddAsync(It.IsAny<Venda>()), Times.Once);
            _apartamentoRepositoryMock.Verify(a => a.UpdateAsync(apartamento), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Once);
        }
    }
}
