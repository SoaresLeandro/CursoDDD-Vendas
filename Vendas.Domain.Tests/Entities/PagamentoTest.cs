using FluentAssertions;
using Vendas.Domain.Common.Enums;
using Vendas.Domain.Common.Exceptions;
using Vendas.Domain.Entities;
using Vendas.Domain.Events;

namespace Vendas.Domain.Tests.Entities;

public class PagamentoTest
{
    [Fact(DisplayName = "Deve criar um pagamento válido com status pendente")]
    public void DeveCriarPagamentoValidoComStatusPendente()
    {
        //Arrange
        var pedidoId = Guid.NewGuid();
        var metodo = MetodoPagamento.CartaoCredito;
        var valor = 100m;

        //Act
        var pagamento = new Pagamento(pedidoId, metodo, valor);

        //Assert
        pagamento.PedidoId.Should().Be(pedidoId);
        pagamento.MetodoPagamento.Should().Be(metodo);
        pagamento.Valor.Should().Be(valor);
        pagamento.StatusPagamento.Should().Be(StatusPagamento.Pendente);
        pagamento.DataPagamento.Should().BeNull();
        pagamento.CodigoTransacao.Should().BeNull();
    }

    [Fact(DisplayName = "Não deve criar pagamento com valor inválido")]
    public void NaoDeveCriarPagamentoComValorInvalido()
    {
        //Arrange
        var pedidoId = Guid.NewGuid();

        //Act
        Action act = () => new Pagamento(pedidoId, MetodoPagamento.Pix, 0);

        //Assert
        act.Should()
            .Throw<DomainException>()
            .WithMessage("O valor do pagamento deve ser maior que zero.");
    }

    [Fact(DisplayName = "Não deve definir código de transação nulo ou vazio")]
    public void NaoDeveDefinirCodigoDeTransacaoNuloOuVazio()
    {
        //Arrange
        var pagamento = new Pagamento(Guid.NewGuid(), MetodoPagamento.Pix, 100m);

        //Act
        Action act = () => pagamento.DefinirCodigoTransacao(string.Empty);

        //Assert
        act.Should()
            .Throw<DomainException>()
            .WithMessage("Código de transação inválido.");
    }

    [Fact(DisplayName = "Deve definir um código de transação válido e atualizar DataAtualizacao")]
    public void DeveDefinirUmCodigoDeTransacaoValidoEAtualizarDataAtualizacao()
    {
        //Arrange
        var pagamento = new Pagamento(Guid.NewGuid(), MetodoPagamento.Boleto, 100m);
        var codigo = "TXN-12345";

        //Act
        pagamento.DefinirCodigoTransacao(codigo);

        pagamento.CodigoTransacao.Should().Be(codigo);
        pagamento.DataAtualizacao.Should().NotBe(null);
    }

    [Fact(DisplayName = "Não deve redefinir código de transação já definido")]
    public void NaoDeveRedefinirCodigoTransacaoJaDefinido()
    {
        //Arrange
        var pagamento = new Pagamento(Guid.NewGuid(), MetodoPagamento.CartaoCredito, 100m);
        pagamento.DefinirCodigoTransacao("TXN-001");

        //Act
        Action act = () => pagamento.DefinirCodigoTransacao("TXN-002");

        //Assert
        act.Should()
            .Throw<DomainException>()
            .WithMessage("O código de transação já foi atribuído.");
    }

    [Fact(DisplayName = "Deve gerar código de transação local automaticamente")]
    public void DeveGerarCodigoTransacaoLocalAutomaticamente()
    {
        //Arrange
        var pagamento = new Pagamento(Guid.NewGuid(), MetodoPagamento.CartaoCredito, 100m);

        //Act
        pagamento.GerarCodigoTransacaoLocal();

        //Assert
        pagamento.CodigoTransacao.Should().StartWith("LOCAL-");
        pagamento.CodigoTransacao.Should().HaveLength(14);
        pagamento.DataAtualizacao.Should().NotBe(null);
    }

    [Fact(DisplayName = "Deve confirmar pagamento pendente com código válido e gerar evento completo")]
    public void DeveConfirmarPagamentoComCodigoValidoEGerarEventoCompleto()
    {
        //Arrange
        var pagamento = new Pagamento(Guid.NewGuid(), MetodoPagamento.CartaoDebito, 300m);
        pagamento.GerarCodigoTransacaoLocal();

        //Act
        pagamento.ConfirmarPagamento();

        //Assert
        pagamento.StatusPagamento.Should().Be(StatusPagamento.Aprovado);
        pagamento.DataPagamento.Should().NotBe(null);
        pagamento.DataAtualizacao.Should().NotBe(null);

        var evento = pagamento.DomainEvents.OfType<PagamentoAprovadoEvent>().FirstOrDefault();
        evento.Should().NotBeNull();
        evento!.PagamentoId.Should().Be(pagamento.Id);
        evento.PedidoId.Should().Be(pagamento.PedidoId);
        evento.Valor.Should().Be(pagamento.Valor);
        evento.CodigoTransacao.Should().Be(pagamento.CodigoTransacao);
        evento.DataPagamento.Should().Be(pagamento.DataPagamento);
    }

    [Fact(DisplayName = "Não deve confirmar pagamento sem código de transação")]
    public void NaoDeveConfirmarPagamentoSemCodigoTransacao()
    {
        //Arrange
        var pagamento = new Pagamento(Guid.NewGuid(), MetodoPagamento.TransferenciaBancaria, 100m);

        //Act
        Action act = () => pagamento.ConfirmarPagamento();

        //Assert
        act.Should()
            .Throw<DomainException>()
            .WithMessage("O pagamento não pode ser confirmado sem um código de transação.");
    }

    [Fact(DisplayName = "Não deve confirmar pagamento que não está pendente")]
    public void NaoDeveConfirmarPagamentoQueNaoEstaPendente()
    {
        //Arrange
        var pagamento = new Pagamento(Guid.NewGuid(), MetodoPagamento.TransferenciaBancaria, 100m);
        pagamento.GerarCodigoTransacaoLocal();
        pagamento.ConfirmarPagamento();

        //Act
        Action act = () => pagamento.ConfirmarPagamento();

        //Assert
        act.Should()
            .Throw<DomainException>()
            .WithMessage("Apenas pagamentos pendentes podem ser confirmados.");
    }

    [Fact(DisplayName = "Deve recusar pagamento pendente e gerar evento de rejeição com dados corretos")]
    public void DeveRecusarPagamentoPendenteEGerarEventoDeRejeicaoComDadosCorretos()
    {
        //Arrange
        var pagamento = new Pagamento(Guid.NewGuid(), MetodoPagamento.CartaoCredito, 120m);

        //Act
        pagamento.RejeitarPagamento();

        //Assert
        pagamento.StatusPagamento.Should().Be(StatusPagamento.Recusado);
        pagamento.DataPagamento.Should().NotBe(null);
        pagamento.DataAtualizacao.Should().NotBe(null);

        var evento = pagamento.DomainEvents.OfType<PagamentoRejeitadoEvent>().FirstOrDefault();
        evento.Should().NotBeNull();
        evento!.PagamentoId.Should().Be(pagamento.Id);
        evento!.PedidoId.Should().Be(pagamento.PedidoId);
        evento!.Valor.Should().Be(pagamento.Valor);
        evento!.CodigoTransacao.Should().Be(pagamento.CodigoTransacao);
        evento!.DataPagamento.Should().Be(pagamento.DataPagamento);
    }

    [Fact(DisplayName = "Não deve recusar pagamento que não está pendente")]
    public void NaoDeveRecusarPagamentoQueNaoEstaPendente()
    {
        //Arrange
        var pagamento = new Pagamento(Guid.NewGuid(), MetodoPagamento.Pix, 120m);
        pagamento.GerarCodigoTransacaoLocal();
        pagamento.ConfirmarPagamento();

        //Act
        Action act = () => pagamento.RejeitarPagamento();

        //Assert
        act.Should()
            .Throw<DomainException>()
            .WithMessage("Apenas pagamentos pendentes podem ser recusados.");
    }
}