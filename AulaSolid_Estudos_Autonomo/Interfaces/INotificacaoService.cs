using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaSolid_Estudos_Autonomo.Interfaces
{
    public interface INotificacaoService
    {
       void EnviarNotificacao(string destinatario, string mensagem);
    }
}
