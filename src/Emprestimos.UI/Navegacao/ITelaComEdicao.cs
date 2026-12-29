namespace Gerenciador_de_Emprestimos.Navegacao
{
    /// <summary>
    /// Tela que pode ter dados digitados e ainda não salvos.
    /// O navegador pede confirmação antes de sair dela.
    /// </summary>
    internal interface ITelaComEdicao
    {
        bool EdicaoEmAndamento { get; }
    }
}
