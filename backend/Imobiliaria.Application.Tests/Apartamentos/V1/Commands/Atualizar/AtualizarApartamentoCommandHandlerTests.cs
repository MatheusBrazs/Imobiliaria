using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Imobiliaria.Application.Apartamentos.V1.Commands.Atualizar;
using Imobiliaria.Domain.Base;
using Imobiliaria.Domain.Entities.Apartamentos;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Imobiliaria.Application.Tests.Apartamentos.V1.Commands.Atualizar
{
    public class AtualizarApartamentoCommandHandlerTests
    {
        private readonly Mock<IApartamentoRepository> _apartamentoRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<AtualizarApartamentoCommandHandler>> _loggerMock;
        private readonly AtualizarApartamentoCommandHandler _handler;

        public AtualizarApartamentoCommandHandlerTests()
        {
            _apartamentoRepositoryMock = new Mock<IApartamentoRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<AtualizarApartamentoCommandHandler>>();

            _handler = new AtualizarApartamentoCommandHandler(
                _apartamentoRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _loggerMock.Object
            );
        }

        [Fact(DisplayName = "Deve atualizar apartamento com sucesso quando existir")]
        public async Task Handle_ShouldUpdateApartamento_WhenExists()
        {
            // Arrange
            var apartamentoId = Guid.NewGuid();
            var apartamento = new Apartamento(101, "A");

            _apartamentoRepositoryMock
                .Setup(r => r.FindAsync(apartamentoId))
                .ReturnsAsync(apartamento);

            _apartamentoRepositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<Apartamento>()))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock
                .Setup(u => u.SaveAsync())
                .Returns(Task.CompletedTask);

            var command = new AtualizarApartamentoCommand(apartamentoId, 202, "B");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeTrue();
            apartamento.Numero.Should().Be(202);
            apartamento.Bloco.Should().Be("B");

            _apartamentoRepositoryMock.Verify(r => r.UpdateAsync(apartamento), Times.Once);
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

            var command = new AtualizarApartamentoCommand(apartamentoId, 303, "C");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsValid.Should().BeFalse();
            result.StatusCode.Should().Be(StatusCodes.Status404NotFound);

            _apartamentoRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Apartamento>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveAsync(), Times.Never);
        }
    }
}
