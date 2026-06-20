using AulaSolid_Estudos_Autonomo.Infraestrutura;
using AulaSolid_Estudos_Autonomo.Servicos;
using AulaSolid_Estudos_Autonomo.Interfaces;

namespace AulaSolid_Estudos_Autonomo
{
    class Program
    {
        static void Main(string[] args)
        {
            IPedidoRepository meuBanco = new PedidoRepository();
            INotificacaoService meuEmail = new EmailService();
            INotificacaoService meuWhats = new WhatsAppService();

            ProcessadorPedido processador = new ProcessadorPedido(meuBanco, meuEmail);
            ProcessadorPedido processadorWhats = new ProcessadorPedido(meuBanco, meuWhats);

            processadorWhats.Processar("Andrei", 2000, "(49) 9 9999-8888");


            processador.Processar("João", 1500, "joao@email.com");

        }
    }   
}
