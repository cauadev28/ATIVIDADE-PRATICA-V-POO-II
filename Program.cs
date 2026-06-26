using System;
using System.Windows.Forms;
using Estacionamento.Data;

namespace Estacionamento
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Captura erros não tratados na thread da interface gráfica
            Application.ThreadException += (sender, e) => {
                MessageBox.Show($"Erro de Thread: {e.Exception.Message}\n\nStacktrace:\n{e.Exception.StackTrace}", 
                                "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            // Captura erros não tratados em outras threads do domínio
            AppDomain.CurrentDomain.UnhandledException += (sender, e) => {
                var ex = e.ExceptionObject as Exception;
                MessageBox.Show($"Erro de Domínio: {ex?.Message}\n\nStacktrace:\n{ex?.StackTrace}", 
                                "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            
            // Inicializa banco de dados
            Conexao.InicializarBanco();

            // Roda o formulário principal
            Application.Run(new FormPrincipal());
        }
    }
}
