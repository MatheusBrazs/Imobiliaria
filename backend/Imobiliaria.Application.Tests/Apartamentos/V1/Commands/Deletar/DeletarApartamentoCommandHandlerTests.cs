using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Imobiliaria.Application.Apartamentos.V1.Commands.Deletar;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Imobiliaria.Application.Tests.Apartamentos.V1.Commands.Deletar
{
    public class DeletarApartamentoCommandHandlerTests
    {
        private readonly Mock<IApartamentoRepository> _apartamentoRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<DeletarApartamentoCommandHandler>> _loggerMock;
        private readonly DeletarApartamentoCommandHandler _handler;

        public DeletarApartamentoCommandHandlerTests()
        {
            _apartamentoRepositoryMock = new Mock<IApartamentoRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<DeletarApartamentoCommandHandler>>();

            _handler = new DeletarApartamentoCommandHandler(
                _apartamentoRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _loggerMock.Object
            );
        }

        [Fact(DisplayName = "Deve deletar apartamento com sucesso quando existir")]
        public async Task Handle_ShouldDeleteApartamento_WhenExists()
        {
            // Arrange
            var apartamentoId = Guid.NewGuid();
            var apartamento = new Apartamento(101, "A");

            _apartamentoRepositoryMock
                .Setup(r => r.FindAsync(apartamentoId))
                .ReturnsAsync(apartamento);

            _apartamentoRepositoryMock
                .Setup(r => r.RemoveAsync(apartamento))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock
                .Setup(u => u.SaveAsync())
                .Returns(Task.CompletedTask);

            var command = new DeletarApartamentoCommand(apartamentoId);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeTrue();

            _apartamentoRepositoryMock.Verify(r => r.FindAsync(apartamentoId), Times.Once);
            _apartamentoRepositoryMock.Verify(r => r.RemoveAsync(apartamento), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Once);
        }

        [Fact(DisplayName = "Deve retornar erro 404 quando apartamento não for encontrado")]
        public async Task Handle_ShouldReturnNotFound_WhenApartamentoDoesNotExist()
        {
            // Arrange
            var apartamentoId = Guid.NewGuid();

            _apartamentoRepositoryMock
                .Setup(r => r.FindAsync(apartamentoId))
                .ReturnsAsync((Apartamento)null);

            var command = new DeletarApartamentoCommand(apartamentoId);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeFalse();
            result.StatusCode.Should().Be(StatusCodes.Status404NotFound);

            _apartamentoRepositoryMock.Verify(r => r.RemoveAsync(It.IsAny<Apartamento>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Never);
        }
    }
}
