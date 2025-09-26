using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Imobiliaria.Application.Apartamentos.V1.Commands.Criar;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Imobiliaria.Application.Tests.Apartamentos.V1.Commands.Criar
{
    public class CriarApartamentoCommandHandlerTests
    {
        private readonly Mock<IApartamentoRepository> _apartamentoRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<CriarApartamentoCommandHandler>> _loggerMock;
        private readonly CriarApartamentoCommandHandler _handler;

        public CriarApartamentoCommandHandlerTests()
        {
            _apartamentoRepositoryMock = new Mock<IApartamentoRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<CriarApartamentoCommandHandler>>();

            _handler = new CriarApartamentoCommandHandler(
                _apartamentoRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _loggerMock.Object
            );
        }

        [Fact(DisplayName = "Deve criar um apartamento com sucesso")]
        public async Task Handle_ShouldCreateApartamento_WhenCommandIsValid()
        {
            // Arrange
            var command = new CriarApartamentoCommand(101, "A");

            _apartamentoRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Apartamento>()))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock
                .Setup(u => u.SaveAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Data.Should().BeOfType<CriarApartamentoCommandResponse>();

            var response = result.Data as CriarApartamentoCommandResponse;
            response!.Id.Should().NotBe(Guid.Empty);

            _apartamentoRepositoryMock.Verify(r => r.AddAsync(It.Is<Apartamento>(
                a => a.Numero == 101 && a.Bloco == "A")), Times.Once);

            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Once);
        }
    }
}
