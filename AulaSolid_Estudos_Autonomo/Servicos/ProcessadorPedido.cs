using AulaSolid_Estudos_Autonomo.Interfaces;

namespace AulaSolid_Estudos_Autonomo.Servicos
{
    public class ProcessadorPedido
    {
            private readonly IPedidoRepository _repositorio;
            private readonly INotificacaoService _notificador;

            public ProcessadorPedido(IPedidoRepository repositorio, INotificacaoService notificador) {
                _repositorio = repositorio;
                _notificador = notificador;
            }



            public void Processar(string cliente, double valorTotal, string contatoCliente)
            {
                if (valorTotal <= 0) {               
                    throw new ArgumentException("Valor do pedido inválido.");
                }



                if (valorTotal > 1000) { 
                    valorTotal -= 100;
                }


                _repositorio.Salvar(cliente, valorTotal);
                _notificador.EnviarNotificacao(contatoCliente, "Seu pedido foi processado com sucesso!");

            }
    }
}

