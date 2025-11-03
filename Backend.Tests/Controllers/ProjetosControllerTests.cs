using Backend.Application.DTOs;
using Backend.Controllers;
using Backend.Core.Entities;
using Backend.Core.Interfaces;
using Backend.Infrastructure.Data;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Backend.Tests.Controllers;

public class ProjetosControllerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapperService> _mapperMock;
    private readonly ApplicationDbContext _context;
    private readonly ProjetosController _controller;

    public ProjetosControllerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapperService>();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _controller = new ProjetosController(_unitOfWorkMock.Object, _mapperMock.Object, _context);
    }

    [Fact]
    public async Task Delete_DeveRetornarBadRequest_QuandoProjetoPossuiTarefas()
    {
        // Arrange
        var projeto = new Projeto
        {
            Id = 1,
            Nome = "Projeto Teste",
            Status = "Ativo"
        };

        var tarefa = new Tarefa
        {
            Id = 1,
            Titulo = "Tarefa Teste",
            ProjetoId = 1,
            Status = "Pendente",
            Responsavel = "Teste"
        };

        await _context.Projetos.AddAsync(projeto);
        await _context.Tarefas.AddAsync(tarefa);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.Delete(1);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = result as BadRequestObjectResult;
        badRequest!.Value!.ToString()!.Should().Contain("tarefas vinculadas");
    }

    [Fact]
    public async Task Delete_DeveExcluirComSucesso_QuandoProjetoNaoPossuiTarefas()
    {
        // Arrange
        var projeto = new Projeto
        {
            Id = 1,
            Nome = "Projeto Teste",
            Status = "Ativo"
        };

        await _context.Projetos.AddAsync(projeto);
        await _context.SaveChangesAsync();

        var repositoryMock = new Mock<IRepository<Projeto>>();
        repositoryMock.Setup(r => r.DeleteAsync(It.IsAny<Projeto>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.Repository<Projeto>()).Returns(repositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var result = await _controller.Delete(1);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Projeto>()), Times.Once);
    }
}

