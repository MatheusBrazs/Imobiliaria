using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Imobiliaria.Application.Clientes.V1.Commands.Deletar;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Clientes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Imobiliaria.Application.Tests.Clientes.V1.Commands.Deletar
{
    public class DeletarClienteCommandHandlerTests
    {
        private readonly Mock<IClienteRepository> _clienteRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<DeletarClienteCommandHandler>> _loggerMock;
        private readonly DeletarClienteCommandHandler _handler;

        public DeletarClienteCommandHandlerTests()
        {
            _clienteRepositoryMock = new Mock<IClienteRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<DeletarClienteCommandHandler>>();

            _handler = new DeletarClienteCommandHandler(
                _clienteRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _loggerMock.Object
            );
        }

        [Fact(DisplayName = "Deve retornar erro quando cliente não for encontrado")]
        public async Task Handle_ShouldReturnError_WhenClienteNotFound()
        {
            // Arrange
            var command = new DeletarClienteCommand(Guid.NewGuid());

            _clienteRepositoryMock.Setup(r => r.FindAsync(command.Id))
                                  .ReturnsAsync((Cliente)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeFalse();
            result.StatusCode.Should().Be(StatusCodes.Status404NotFound);

            _clienteRepositoryMock.Verify(r => r.RemoveAsync(It.IsAny<Cliente>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Never);
        }

        [Fact(DisplayName = "Deve deletar cliente quando encontrado")]
        public async Task Handle_ShouldDeleteCliente_WhenClienteExists()
        {
            // Arrange
            var cliente = new Cliente("João Silva", "joao@email.com", "12345678900");
            var command = new DeletarClienteCommand(cliente.Id);

            _clienteRepositoryMock.Setup(r => r.FindAsync(command.Id))
                                  .ReturnsAsync(cliente);

            _clienteRepositoryMock.Setup(r => r.RemoveAsync(cliente))
                                  .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.SaveAsync())
                           .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeTrue();
            _clienteRepositoryMock.Verify(r => r.RemoveAsync(cliente), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Once);
        }
    }
}
