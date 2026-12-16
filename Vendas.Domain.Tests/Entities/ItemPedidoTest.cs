using FluentAssertions;
using Vendas.Domain.Common.Base;
using Vendas.Domain.Common.Exceptions;
using Vendas.Domain.Entities;

namespace Vendas.Domain.Tests.Entities;

public class ItemPedidoTest
{
    private static ItemPedido CriarItemPedidoValido(decimal preco = 100m, int quantidade = 2) =>
        new ItemPedido(Guid.NewGuid(), "Produto Teste", preco, quantidade);

    // --- TESTES DE CRIAÇÃO ---    

    [Fact(DisplayName = "Deve criar ItemPedido com sucesso quando os dados estiverem validos")]
    public void Criar_DeveRetornarItemPedido_QuandoDadosEstiveremValidos()
    {
        //Arrange
        var produtoId = Guid.NewGuid();
        var nomeProduto = "Teclado Mecânico";
        var precoUnitario = 250m;
        var quantidade = 2;

        //Act
        var itemPedido = new ItemPedido(produtoId, nomeProduto, precoUnitario, quantidade);

        //Assert
        itemPedido.ProdutoId.Should().Be(produtoId);
        itemPedido.NomeProduto.Should().Be(nomeProduto);
        itemPedido.PrecoUnitario.Should().Be(precoUnitario);
        itemPedido.Quantidade.Should().Be(quantidade);
        itemPedido.DescontoAplicado.Should().Be(0);
        itemPedido.ValorTotal.Should().Be(500m);
    }

    [Theory(DisplayName = "Deve lançar DomainException quandos houver parâmetro(s) inválido(s)")]
    [InlineData("", "Produto A", 10, 1, "ProdutoId inválido.")]
    [InlineData("guid", "", 10, 1, "O nome do produto é obrigatório.")]
    [InlineData("guid", "Produto B", 0, 1, "O preço unitário deve ser maior que zero!")]
    [InlineData("guid", "Produto C", 10, 0, "A quantidade deve ser maior que zero!")]
    public void Criar_DeveLancarExcecao_QuandoParametrosInvalidos(
        string tipo, string nomeProduto, decimal preco, int quantidade, string mensagem)
    {
        //Arrange
        var produtoId = tipo == "guid" ? Guid.NewGuid() : Guid.Empty;

        //Act
        Action act = () => new ItemPedido(produtoId, nomeProduto, preco, quantidade);

        //Assert
        act.Should().Throw<DomainException>().WithMessage(mensagem);
    }

    // --- TESTES COM DESCONTO ---

    [Fact(DisplayName = "Deve aplicar desconto com sucesso quando o valor estiver válido")]
    public void AplicarDesconto_DeveAplicarComSucesso_QuandoOValorEstiverValido()
    {
        //Arrange
        var itemPedido = CriarItemPedidoValido();

        //Act
        itemPedido.AplicarDesconto(50m);

        //Assert
        itemPedido.DescontoAplicado.Should().Be(50m);
        itemPedido.ValorTotal.Should().Be(150m);
        itemPedido.DataAtualizacao.Should().NotBe(null);
    }

    [Theory(DisplayName = "Deve lançar exceção ao aplicar desconto inválido")]
    [InlineData(-10, "O desconto não pode ser negativo!")]
    [InlineData(1000, "O desconto não pode exceder o valor total do item!")]
    public void AplicarDesconto_DeveLancarExcecao_QuandoOValorEstiverInvalido(decimal desconto, string mensagem)
    {
        //Arrange
        var itemPedido = CriarItemPedidoValido(preco: 100m, quantidade: 2);

        //Act
        Action act = () => itemPedido.AplicarDesconto(desconto);

        //Assert
        act.Should().Throw<DomainException>().WithMessage(mensagem);
    }

    // --- TESTES DE ADIÇÃO DE UNIDADES ---

    [Fact(DisplayName = "Deve adicionar unidades com sucesso quando o valor estiver válido")]
    public void AdicionarUnidades_DeveAdicionarComSucesso_QuandoOsValoresEstiveremValidos()
    {
        //Arrange
        var itemPedido = CriarItemPedidoValido();

        //Act
        itemPedido.AdicionarUnidades(2);

        //Assert
        itemPedido.Quantidade.Should().Be(4);
        itemPedido.ValorTotal.Should().Be(400m);
        itemPedido.DataAtualizacao.Should().NotBe(null);
    }

    [Fact(DisplayName = "Deve lançar exceção quando as unidades estiverem inválidas")]
    public void AdicionarUnidades_DeveLancarExcecao_QuandoAsUnidadesEstiveremInvalidas()
    {
        //Arrange
        var itemPedido = CriarItemPedidoValido();

        //Act
        Action act = () => itemPedido.AdicionarUnidades(0);

        //Assert
        act.Should().Throw<DomainException>()
            .WithMessage("Adicione ao menos uma unidade.");
    }

    // --- TESTES DE REMOÇÃO DE UNIDADES ---

    [Fact(DisplayName = "Deve remover unidades com sucesso quando as unidades estiverem válidas")]
    public void RemoverUnidades_DeveRemoverComSucesso_QuandoAsUnidadesEstiveremValidas()
    {
        //Arrange
        var itemPedido = CriarItemPedidoValido(preco: 100m, quantidade: 5);

        //Act
        itemPedido.RemoverUnidades(2);

        //Assert
        itemPedido.Quantidade.Should().Be(3);
        itemPedido.ValorTotal.Should().Be(300m);
        itemPedido.DataAtualizacao.Should().NotBe(null);
    }

    [Fact(DisplayName = "Deve lançar exceção quando as unidades estiverem inválidas")]
    public void RemoverUnidades_DeveLancarExcecao_QuandoAsUnidadesEstiveremInvalidas()
    {
        //Arrange
        var itemPedido = CriarItemPedidoValido(preco: 100m, quantidade: 2);

        //Act
        Action act = () => itemPedido.RemoverUnidades(2);

        //Assert
        act.Should().Throw<DomainException>()
            .WithMessage("Um item de pedido não pode ter quantidade igual a zero." +
            "Use o método da classe Pedido para removê-lo");
    }

    // --- TESTES DE ATUALIZAÇÃO DE PREÇO ---

    [Fact(DisplayName = "Deve atualizar o preço unitário com sucesso quando o valor estiver válido")]
    public void AtualizarPrecoUnitario_DeveAtualizarComSucesso_QuandoOValorEstiverValido()
    {
        //Arrange
        var itemPedido = CriarItemPedidoValido(preco: 100m, quantidade: 3);

        //Act
        itemPedido.AtualizarPrecoUnitario(150m);

        //Assert
        itemPedido.PrecoUnitario.Should().Be(150m);
        itemPedido.ValorTotal.Should().Be(450m);
        itemPedido.DataAtualizacao.Should().NotBe(null);
    }

    [Fact(DisplayName = "Deve lançar exceção quando o valor estiver inválido")]
    public void AtualizarPrecoUnitario_DeveLancarExcecao_QuandoOValorEstiverInvalido()
    {
        //Arrange
        var itemPedido = CriarItemPedidoValido();

        //Act
        Action act = () => itemPedido.AtualizarPrecoUnitario(0);

        //Assert
        act.Should().Throw<DomainException>()
            .WithMessage("O preço unitário deve ser maior que zero.");
    }

    // --- TESTES DE IGUALDADE ENTRE ENTIDADES ---

    [Fact(DisplayName = "Dois itens com mesmo Id devem ser considerados iguais")]
    public void Equals_DeveRetornarTrue_QuandoIdEhOMesmo()
    {
        //Arrange
        var itemPedido1 = CriarItemPedidoValido();
        var itemPedido2 = CriarItemPedidoValido();

        //Forçar o mesmo Id por reflexão
        typeof(Entity).GetProperty("Id")!.SetValue(itemPedido2, itemPedido1.Id);

        //Act & Assert
        (itemPedido1 == itemPedido2).Should().BeTrue();
        itemPedido1.Equals(itemPedido2).Should().BeTrue();
    }
}