using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTelegramBot.Services
{
    public interface IFileHandler
    {
        Task Download(string fileID, CancellationToken ct);
        string Process(string param);
    }
}
