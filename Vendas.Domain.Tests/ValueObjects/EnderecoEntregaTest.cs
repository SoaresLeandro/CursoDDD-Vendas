using FluentAssertions;
using Vendas.Domain.Common.Exceptions;
using Vendas.Domain.ValueObjects;

namespace Vendas.Domain.Tests.ValueObjects;

public class EnderecoEntregaTest
{
    string cep = "12345-678";
    string logradouro = "Rua dos bobos";
    string complemento = "Apto 101";
    string bairro = "Centro";
    string estado = "MS";
    string cidade = "Guia Lopes";
    string pais = "Brasil";

    [Fact(DisplayName = "Deve criar um endereço de entrega com sucesso quando todos os dados são válidos")]
    public void Criar_DeveRetornarEnderecoValido_QuandoDadosForemValidos()
    {
        //Arrange
        

        //Act
        var enderecoEntrega = EnderecoEntrega.Criar(cep, logradouro, complemento, bairro, estado, cidade, pais);

        //Assert
        enderecoEntrega.Should().NotBeNull();
        enderecoEntrega.Cep.Should().Be(cep);
        enderecoEntrega.Logradouro.Should().Be(logradouro);
        enderecoEntrega.Complemento.Should().Be(complemento);
        enderecoEntrega.Bairro.Should().Be(bairro);
        enderecoEntrega.Estado.Should().Be(estado);
        enderecoEntrega.Cidade.Should().Be(cidade);
        enderecoEntrega.Pais.Should().Be(pais);
        enderecoEntrega.FormatarEndereco().Should().Contain("Rua dos bobos");
    }

    [Theory(DisplayName = "Deve lançar DomainException quando o CEP for inválido")]
    [InlineData("12345678")]//Sem hífen
    [InlineData("12-345678")]//Formato incorreto
    [InlineData("ABCDE-123")]//Caracteres inválidos
    public void Criar_DeveLancarDomainException_QuandoCepForInvalido(string cepInvalido)
    {
        //Arrange
        cep = cepInvalido;

        //Act
        Action action = () => EnderecoEntrega.Criar(cep, logradouro, complemento, bairro, estado, cidade, pais);

        //Assert
        action.Should().Throw<DomainException>().WithMessage("CEP inválido*");
    }

    [Fact(DisplayName = "Dois endereços de entrega com os mesmos dados devem ser iguais (ValueObject)")]
    public void EnderecosDevemSerIguais_QuandoPossuemMesmosValores()
    {
        //Arrange

        //Act
        var endereco1 = EnderecoEntrega.Criar(cep, logradouro, complemento, bairro, estado, cidade, pais);
        var endereco2 = EnderecoEntrega.Criar(cep, logradouro, complemento, bairro, estado, cidade, pais);

        //Assert
        endereco1.Should().Be(endereco2);
        (endereco1 == endereco2).Should().BeTrue();
    }

    [Fact(DisplayName = "Dois endereços de entrega são diferentes quando algum valor for diferente (ValueObject)")]
    public void EnderecosDevemSerDiferentes_QuandoAlgumValorForDiferente()
    {
        //Arrange
        var cep2 = "12345-679";

        //Act
        var endereco1 = EnderecoEntrega.Criar(cep, logradouro, complemento, bairro, estado, cidade, pais);
        var endereco2 = EnderecoEntrega.Criar(cep2, logradouro, complemento, bairro, estado, cidade, pais);

        //Assert
        endereco1.Should().NotBe(endereco2);
        (endereco1 == endereco2).Should().BeFalse();
    }

    [Fact(DisplayName = "EnderecoEntrega deve ser imutável após criação")]
    public void EnderecoEntregaDeveSerImutavel_AposCriacao()
    {
        //Arrange
        

        //Act
        var endereco = EnderecoEntrega.Criar(cep, logradouro, complemento, bairro, estado, cidade, pais);

        //Assert
        endereco.GetType().GetProperties()
            .All(p => p.SetMethod is null || p.SetMethod.IsPrivate)
            .Should().BeTrue("As propriedades do VO devem ser imutáveis");
    }

    [Theory(DisplayName = "Deve lançar DomainException quando campos obrigatórios estiverem nulos ou vazios")]
    [InlineData(null, "logradouro", "complemento", "bairro", "estado", "cidade", "pais")]
    [InlineData("12345-678", null, "complemento", "bairro", "estado", "cidade", "pais")]
    [InlineData("12345-678", "logradouro", "complemento", "bairro", "estado", "cidade", null)]
    public void Criar_DeveLancarDomainException_QuandoCamposObrigatoriosEstiveremNulosOuVazios(string cep,
        string logradouro, string complemento, string bairro, string estado, string cidade, string pais)
    {
        //Arrange

        //Action
        Action act = () => EnderecoEntrega.Criar(null, logradouro, complemento, bairro, estado, cidade, pais);

        act.Should().Throw<DomainException>()
            .WithMessage("*não pode ser nulo ou vazio*");
    }
}