using Vendas.Domain.Common.Base;
using Vendas.Domain.Common.Enums;
using Vendas.Domain.Common.Exceptions;
using Vendas.Domain.Common.Validations;
using Vendas.Domain.Events;

namespace Vendas.Domain.Entities;

public sealed class Pagamento : Entity
{
    public Guid PedidoId { get; private set; }
    public MetodoPagamento MetodoPagamento { get; private set; }
    public StatusPagamento StatusPagamento { get; private set; }
    public decimal Valor { get; private set; }
    public DateTime? DataPagamento { get; private set; }
    public string? CodigoTransacao { get; private set; }

    public Pagamento(Guid pedidoId, MetodoPagamento metodoPagamento, decimal valor)
    {
        Guard.AgainstEmptyGuid(pedidoId, nameof(pedidoId), "Pedido inválido.");
        Guard.Against<DomainException>(valor <= 0, "O valor do pagamento deve ser maior que zero.");
        Guard.Against<DomainException>
            (
                !Enum.IsDefined(typeof(MetodoPagamento), metodoPagamento),
                "Método de pagamento inválido."
            );

        PedidoId = pedidoId;
        MetodoPagamento = metodoPagamento;
        Valor = valor;

        //Status inicial do pagamento
        StatusPagamento = StatusPagamento.Pendente;
        DataPagamento = null;
        CodigoTransacao = null;
    }

    public void GerarCodigoTransacaoLocal()
    {
        if (CodigoTransacao is not null) return;

        var codigo = $"LOCAL-{Guid.NewGuid().ToString()[0..8].ToUpper()}";
        DefinirCodigoTransacao(codigo);
    }

    public void DefinirCodigoTransacao(string codigo)
    {
        Guard.AgainstNullOrWhiteSpace(codigo, nameof(codigo), "Código de transação inválido.");
        Guard.Against<DomainException>(CodigoTransacao is not null, "O código de transação já foi atribuído.");
        Guard.Against<DomainException>
            (
                StatusPagamento != StatusPagamento.Pendente,
                "Não é permitido registrar código de transação após a confirmação ou recusa do pagamento."
            );

        //Gerado apenas uma vez, quando o pagamento é aprovado
        CodigoTransacao = codigo;
        SetDataAtualizacao();
    }

    public void ConfirmarPagamento()
    {
        Guard.Against<DomainException>
            (
                StatusPagamento != StatusPagamento.Pendente,
                "Apenas pagamentos pendentes podem ser confirmados."
            );

        Guard.AgainstNullOrWhiteSpace
            (
                CodigoTransacao ?? string.Empty,
                nameof(CodigoTransacao),
                "O pagamento não pode ser confirmado sem um código de transação."
            );

        StatusPagamento = StatusPagamento.Aprovado;
        DataPagamento = DateTime.UtcNow;
        SetDataAtualizacao();

        AddDomainEvent(new PagamentoAprovadoEvent(Id, PedidoId, Valor, DataPagamento.Value, CodigoTransacao));
    }

    public void RejeitarPagamento()
    {
        Guard.Against<DomainException>
            (
                StatusPagamento != StatusPagamento.Pendente,
                "Apenas pagamentos pendentes podem ser recusados."
            );

        StatusPagamento = StatusPagamento.Recusado;
        DataPagamento = DateTime.UtcNow;
        SetDataAtualizacao();

        AddDomainEvent(new PagamentoRejeitadoEvent(Id, PedidoId, Valor, DataPagamento.Value, CodigoTransacao));
    }
}