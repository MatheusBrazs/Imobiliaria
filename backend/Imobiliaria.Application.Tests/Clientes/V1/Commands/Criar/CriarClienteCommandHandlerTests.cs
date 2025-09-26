using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Imobiliaria.Application.Clientes.V1.Commands.Criar;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Clientes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Imobiliaria.Application.Tests.Clientes.V1.Commands.Criar
{
    public class CriarClienteCommandHandlerTests
    {
        private readonly Mock<IClienteRepository> _clienteRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<CriarClienteCommandHandler>> _loggerMock;
        private readonly CriarClienteCommandHandler _handler;

        public CriarClienteCommandHandlerTests()
        {
            _clienteRepositoryMock = new Mock<IClienteRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<CriarClienteCommandHandler>>();

            _handler = new CriarClienteCommandHandler(
                _clienteRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _loggerMock.Object
            );
        }

        [Fact(DisplayName = "Deve retornar erro quando CPF já existir")]
        public async Task Handle_ShouldReturnError_WhenCpfAlreadyExists()
        {
            // Arrange
            var command = new CriarClienteCommand("João Silva", "joao@email.com", "12345678900");

            _clienteRepositoryMock.Setup(r => r.IsCpflDuplicate(command.Cpf))
                                  .ReturnsAsync(true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeFalse();
            result.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            _clienteRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Cliente>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Never);
        }

        [Fact(DisplayName = "Deve criar cliente quando CPF for válido")]
        public async Task Handle_ShouldCreateCliente_WhenCpfIsValid()
        {
            // Arrange
            var command = new CriarClienteCommand("Maria Souza", "maria@email.com", "98765432100");

            _clienteRepositoryMock.Setup(r => r.IsCpflDuplicate(command.Cpf))
                                  .ReturnsAsync(false);

            _clienteRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Cliente>()))
                                  .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.SaveAsync())
                           .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Data.Should().BeOfType<CriarClienteCommandResponse>();
            var response = result.Data as CriarClienteCommandResponse;
            response.Should().NotBeNull();
            response!.Id.Should().NotBeEmpty();

            _clienteRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Cliente>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Once);
        }
    }
}
