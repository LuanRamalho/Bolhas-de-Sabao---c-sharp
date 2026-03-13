using System;
using System.Windows.Forms;

namespace EfeitoBolhas
{
    static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread] // Indica que o modelo de threading para o app é Single-Threaded Apartment
        static void Main()
        {
            // Habilita estilos visuais modernos do Windows
            Application.EnableVisualStyles();
            
            // Define a renderização de texto padrão (mais nítida)
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Inicia o loop de mensagens da aplicação com o seu formulário
            Application.Run(new Form1());
        }
    }
}