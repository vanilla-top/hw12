using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Microsoft.AspNetCore.SignalR.Client;

namespace Chat.Client.Avalonia;

public partial class MainWindow : Window
{
    private HubConnection? _conn;

    public MainWindow()
    {
        InitializeComponent();
        SendBtn.Click += SendBtn_Click;
    }

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        _conn = new HubConnectionBuilder()
            .WithUrl("http://localhost:5000/chat")
            .Build();

        _conn.On<string, string>("Receive", (user, msg) =>
            Dispatcher.UIThread.Post(() =>
                MessagesList.Items.Add($"{user}: {msg}")));

        _conn.On<string>("ReceiveSystem", msg =>
            Dispatcher.UIThread.Post(() =>
                MessagesList.Items.Add($"[система] {msg}")));

        await _conn.StartAsync();
        Title = "SignalR Chat — подключено";
    }

    private async void SendBtn_Click(object? sender, RoutedEventArgs e)
    {
        if (_conn is null) return;
        await _conn.InvokeAsync("Send", Environment.UserName, MessageBox.Text);
        MessageBox.Text = "";
    }
}