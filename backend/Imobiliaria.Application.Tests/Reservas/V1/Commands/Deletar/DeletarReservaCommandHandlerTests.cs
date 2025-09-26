using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Imobiliaria.Application.Reservas.V1.Commands.Deletar;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Reservas;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Imobiliaria.Application.Tests.Reservas.V1.Commands.Deletar
{
    public class DeletarReservaCommandHandlerTests
    {
        private readonly Mock<IReservaRepository> _reservaRepositoryMock;
        private readonly Mock<IApartamentoRepository> _apartamentoRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<DeletarReservaCommandHandler>> _loggerMock;
        private readonly DeletarReservaCommandHandler _handler;

        public DeletarReservaCommandHandlerTests()
        {
            _reservaRepositoryMock = new Mock<IReservaRepository>();
            _apartamentoRepositoryMock = new Mock<IApartamentoRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<DeletarReservaCommandHandler>>();

            _handler = new DeletarReservaCommandHandler(
                _reservaRepositoryMock.Object,
                _apartamentoRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _loggerMock.Object
            );
        }

        [Fact(DisplayName = "Deve retornar erro quando reserva não for encontrada")]
        public async Task Handle_ShouldReturnError_WhenReservaNotFound()
        {
            // Arrange
            var command = new DeletarReservaCommand(Guid.NewGuid());
            _reservaRepositoryMock.Setup(r => r.FindAsync(command.Id))
                                  .ReturnsAsync((Reserva)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeFalse();
            result.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            _reservaRepositoryMock.Verify(r => r.RemoveAsync(It.IsAny<Reserva>()), Times.Never);
            _apartamentoRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Apartamento>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Never);
        }

        [Fact(DisplayName = "Deve remover reserva e disponibilizar apartamento quando existir")]
        public async Task Handle_ShouldRemoveReserva_WhenReservaExists()
        {
            // Arrange
            var apartamento = new Apartamento(303, "A");
            var reserva = new Reserva(Guid.NewGuid(), apartamento.Id);

            var command = new DeletarReservaCommand(reserva.Id);

            _reservaRepositoryMock.Setup(r => r.FindAsync(command.Id))
                                  .ReturnsAsync(reserva);

            _apartamentoRepositoryMock.Setup(r => r.FindAsync(reserva.ApartamentoId))
                                      .ReturnsAsync(apartamento);

            _reservaRepositoryMock.Setup(r => r.RemoveAsync(reserva))
                                  .Returns(Task.CompletedTask);

            _apartamentoRepositoryMock.Setup(r => r.UpdateAsync(apartamento))
                                      .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.SaveAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeTrue();
            _reservaRepositoryMock.Verify(r => r.RemoveAsync(reserva), Times.Once);
            _apartamentoRepositoryMock.Verify(r => r.UpdateAsync(apartamento), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Once);
        }
    }
}
