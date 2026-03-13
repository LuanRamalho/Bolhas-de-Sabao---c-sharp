using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EfeitoBolhas
{
    public partial class Form1 : Form
    {
        private List<Bolha> bolhas = new List<Bolha>();
        // Especificamos o namespace completo para evitar erro de ambiguidade
        private System.Windows.Forms.Timer animationTimer = new System.Windows.Forms.Timer();
        private Random rnd = new Random();

        public Form1()
        {
            // Se o VS criou o método InitializeComponent, mantenha a chamada abaixo:
            // InitializeComponent(); 

            this.DoubleBuffered = true;
            this.BackColor = Color.Black; // Fundo preto destaca mais as bolhas
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None; // Tela cheia sem bordas

            // Configuração do Timer
            animationTimer.Interval = 20; 
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();

            for (int i = 0; i < 30; i++) CriarBolha(true);
        }

        private void CriarBolha(bool inicial)
        {
            int tamanho = rnd.Next(15, 60);
            bolhas.Add(new Bolha
            {
                X = rnd.Next(0, this.Width),
                // Se for inicial, espalha na tela. Se for nova, nasce embaixo.
                Y = inicial ? rnd.Next(0, this.Height) : this.Height + rnd.Next(10, 100),
                Tamanho = tamanho,
                Velocidade = rnd.Next(1, 4),
                Opacidade = rnd.Next(50, 180)
            });
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            for (int i = bolhas.Count - 1; i >= 0; i--)
            {
                var b = bolhas[i];
                b.Y -= b.Velocidade;
                b.X += (float)Math.Sin(b.Y * 0.02f) * 2; // Oscilação suave

                // Resetar bolha ao topo
                if (b.Y + b.Tamanho < 0)
                {
                    b.Y = this.Height + 50;
                    b.X = rnd.Next(0, this.Width);
                }
            }
            this.Invalidate(); 
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            foreach (var b in bolhas)
            {
                // Criando um efeito de degradê simples na bolha
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(b.X, b.Y, b.Tamanho, b.Tamanho);
                    using (PathGradientBrush pgb = new PathGradientBrush(path))
                    {
                        pgb.CenterColor = Color.FromArgb(b.Opacidade / 4, Color.LightBlue);
                        pgb.SurroundColors = new Color[] { Color.FromArgb(b.Opacidade, Color.DeepSkyBlue) };
                        e.Graphics.FillEllipse(pgb, b.X, b.Y, b.Tamanho, b.Tamanho);
                    }
                }
                // Reflexo da bolha
                e.Graphics.DrawEllipse(new Pen(Color.FromArgb(b.Opacidade, Color.White), 1), b.X, b.Y, b.Tamanho, b.Tamanho);
            }
        }

        // Fecha o app ao apertar ESC
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Application.Exit();
        }
    }

    public class Bolha
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int Tamanho { get; set; }
        public int Velocidade { get; set; }
        public int Opacidade { get; set; }
    }
}