using AulaSolid_Estudos_Autonomo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaSolid_Estudos_Autonomo.Infraestrutura
{
    public class EmailService : INotificacaoService
    {
        public void EnviarNotificacao(string destinatario, string mensagem)
        {
            Console.WriteLine($"Enviado E-mail para {destinatario}: {mensagem}\n");
        }
    }
}
