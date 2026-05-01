using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asinxron6_1;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private async void btnStart_Click(object sender, EventArgs e)
    {
        txtOutput.Clear();
        Log("Готовим\r\n");

        Task cofa = delaemcofa();
        Task jaiko = delaemjaiko();
        Task bekon = delaembekon();
        Task tost = delaemtost();
        Task sok = delaemsok();

        await Task.WhenAll(cofa, jaiko, bekon, tost, sok);

        Log("\r\nЗавтрак готов");
    }

    async Task delaemcofa()
    {
        Log("Наливаем кофе");
        await Task.Delay(1000);
        Log("Кофе готово");
    }

    async Task delaemjaiko()
    {
        Log("Начали готовить яйца");
        await Task.Delay(2000);
        Log("Яйца готовы");
    }

    async Task delaembekon()
    {
        Log("Начали готовить бекон");
        await Task.Delay(2200);
        Log("Бекон готов");
    }

    async Task delaemtost()
    {
        Log("Начали готовить тост");
        await Task.Delay(1700);

        Log("Наносим варенье");
        await Task.Delay(400);

        Log("Тост готов");
    }

    async Task delaemsok()
    {
        Log("Начали наливать сок");
        await Task.Delay(10000);
        Log("Сок готов");
    }

    void Log(string text)
    {
        if (InvokeRequired)
        {
            Invoke(new Action<string>(Log), text);
            return;
        }

        txtOutput.AppendText(text + Environment.NewLine);
    }
}