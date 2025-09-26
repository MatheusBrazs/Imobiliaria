using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Imobiliaria.Application.Reservas.V1.Commands.Criar;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Clientes;
using Imobiliaria.Domain.Entities.Reservas;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Imobiliaria.Application.Tests.Reservas.V1.Commands.Criar
{
    public class CriarReservaCommandHandlerTests
    {
        private readonly Mock<IReservaRepository> _reservaRepositoryMock;
        private readonly Mock<IApartamentoRepository> _apartamentoRepositoryMock;
        private readonly Mock<IClienteRepository> _clienteRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<CriarReservaCommandHandler>> _loggerMock;
        private readonly CriarReservaCommandHandler _handler;

        public CriarReservaCommandHandlerTests()
        {
            _reservaRepositoryMock = new Mock<IReservaRepository>();
            _apartamentoRepositoryMock = new Mock<IApartamentoRepository>();
            _clienteRepositoryMock = new Mock<IClienteRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<CriarReservaCommandHandler>>();

            _handler = new CriarReservaCommandHandler(
                _reservaRepositoryMock.Object,
                _apartamentoRepositoryMock.Object,
                _clienteRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _loggerMock.Object
            );
        }

        [Fact(DisplayName = "Deve retornar erro quando apartamento não for encontrado")]
        public async Task Handle_ShouldReturnError_WhenApartamentoNotFound()
        {
            // Arrange
            var command = new CriarReservaCommand(Guid.NewGuid(), Guid.NewGuid());
            _apartamentoRepositoryMock.Setup(r => r.FindAsync(command.ApartamentoId))
                                      .ReturnsAsync((Apartamento)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeFalse();
            result.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            _clienteRepositoryMock.Verify(r => r.FindAsync(It.IsAny<Guid>()), Times.Never);
            _reservaRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Reserva>()), Times.Never);
        }

        [Fact(DisplayName = "Deve retornar erro quando cliente não for encontrado")]
        public async Task Handle_ShouldReturnError_WhenClienteNotFound()
        {
            // Arrange
            var command = new CriarReservaCommand(Guid.NewGuid(), Guid.NewGuid());
            var apartamento = new Apartamento(101, "A");
            _apartamentoRepositoryMock.Setup(r => r.FindAsync(command.ApartamentoId))
                                      .ReturnsAsync(apartamento);

            _clienteRepositoryMock.Setup(r => r.FindAsync(command.ClienteId))
                                  .ReturnsAsync((Cliente)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeFalse();
            result.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            _reservaRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Reserva>()), Times.Never);
        }

        [Fact(DisplayName = "Deve criar reserva com sucesso")]
        public async Task Handle_ShouldCreateReserva_WhenDataIsValid()
        {
            // Arrange
            var command = new CriarReservaCommand(Guid.NewGuid(), Guid.NewGuid());
            var apartamento = new Apartamento(202, "A");
            var cliente = new Cliente("João", "joao@email.com", "4005");

            _apartamentoRepositoryMock.Setup(r => r.FindAsync(command.ApartamentoId))
                                      .ReturnsAsync(apartamento);

            _clienteRepositoryMock.Setup(r => r.FindAsync(command.ClienteId))
                                  .ReturnsAsync(cliente);

            _reservaRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Reserva>()))
                                  .Returns(Task.CompletedTask);

            _apartamentoRepositoryMock.Setup(r => r.UpdateAsync(apartamento))
                                      .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.SaveAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Data.Should().BeOfType<CriarReservaCommandResponse>();
            var response = result.Data as CriarReservaCommandResponse;
            response.Id.Should().NotBeEmpty();

            _reservaRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Reserva>()), Times.Once);
            _apartamentoRepositoryMock.Verify(r => r.UpdateAsync(apartamento), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Once);
        }
    }
}