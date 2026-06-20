using AulaSolid_Estudos_Autonomo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaSolid_Estudos_Autonomo.Infraestrutura
{
    public class PedidoRepository : IPedidoRepository
    {
        public void Salvar(string cliente, double valorTotal)
        {
            Console.WriteLine($"\nSalvando pedido de {cliente}...\nValor Total de: {valorTotal}");
        }
    }
}
