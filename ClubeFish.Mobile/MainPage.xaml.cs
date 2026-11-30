using System.Collections.ObjectModel;
using System.Text.Json;

namespace ClubeFish.Mobile;

public partial class MainPage : ContentPage
{
    private const string Teal = "#117F76";
    private const string Ink = "#182C37";
    private const string Muted = "#718187";
    private const string Line = "#E8EEEB";
    private string _currentPage = "home";
    private readonly ObservableCollection<string> _reservations;
    private readonly ObservableCollection<string> _dependents;
    private readonly ObservableCollection<string> _messages;
    private readonly ObservableCollection<string> _interestedEvents;
    private readonly ObservableCollection<string> _paymentNotes;

    public MainPage()
    {
        InitializeComponent();
        _reservations = LoadList("reservations");
        _dependents = LoadList("dependents");
        _messages = LoadList("messages");
        _interestedEvents = LoadList("interested-events");
        _paymentNotes = LoadList("payment-notes");
        ShowHome();
    }

    private ObservableCollection<string> LoadList(string key)
    {
        try
        {
            var values = JsonSerializer.Deserialize<List<string>>(Preferences.Get($"clubefish.{key}", "[]")) ?? [];
            return new ObservableCollection<string>(values);
        }
        catch { return []; }
    }

    private void SaveList(string key, ObservableCollection<string> values) =>
        Preferences.Set($"clubefish.{key}", JsonSerializer.Serialize(values));

    private Label Text(string value, int size = 13, bool bold = false, string color = Ink) =>
        new() { Text = value, FontSize = size, FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None, TextColor = Color.FromArgb(color) };

    private VerticalStackLayout Stack(int spacing = 8) => new() { Spacing = spacing };

    private Border Card(View content, string background = "#FFFFFF") => new()
    {
        Content = content,
        Padding = 15,
        BackgroundColor = Color.FromArgb(background),
        Stroke = Color.FromArgb(Line),
        StrokeThickness = 1,
        StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 13 }
    };

    private Button Action(string title, EventHandler handler, bool primary = true)
    {
        var button = new Button
        {
            Text = title,
            FontSize = 12,
            FontAttributes = FontAttributes.Bold,
            CornerRadius = 9,
            HeightRequest = 44,
            BackgroundColor = Color.FromArgb(primary ? Teal : "#EAF4F1"),
            TextColor = Color.FromArgb(primary ? "#FFFFFF" : Teal)
        };
        button.Clicked += handler;
        return button;
    }

    private void PageTitle(string eyebrow, string title, string subtitle)
    {
        PageContent.Children.Clear();
        PageContent.Children.Add(Text(eyebrow.ToUpperInvariant(), 9, true, Teal));
        PageContent.Children.Add(Text(title, 25, true));
        PageContent.Children.Add(Text(subtitle, 12, false, Muted));
    }

    private void ShowHome()
    {
        _currentPage = "home";
        SetTabColors();
        PageTitle("Área do associado", "Olá, João! 👋", "Bem-vindo de volta ao Clube Foz.");

        var welcome = Stack(9);
        welcome.Children.Add(Text("SÓCIO ASSOCIADO", 9, true, "#C5E8DF"));
        welcome.Children.Add(Text("Seu clube, sempre perto.", 20, true, "#FFFFFF"));
        welcome.Children.Add(Text("Cadastro ativo · Clube Foz", 11, false, "#DDF1EA"));
        PageContent.Children.Add(Card(welcome, Teal));

        var next = Stack(5);
        next.Children.Add(Text("PRÓXIMO EVENTO", 9, true, Muted));
        next.Children.Add(Text("Feijoada beneficente", 15, true));
        next.Children.Add(Text("15 de novembro · 11h · Área externa", 11, false, Muted));
        next.Children.Add(Action("Ver eventos", OnEventsTab));
        PageContent.Children.Add(Card(next));

        PageContent.Children.Add(Text("O que você precisa?", 16, true));
        AddQuickAction("Reservar um espaço", "Solicite salão, quiosque ou campo.", OnBookingsTab);
        AddQuickAction("Consultar mensalidades", "Veja os valores e informe um pagamento.", OnDuesTab);
        AddQuickAction("Adicionar dependente", "Inclua pessoas da sua família.", OnProfileTab);
        PageContent.Children.Add(Card(new VerticalStackLayout
        {
            Spacing = 5,
            Children = { Text("Aviso", 12, true, Teal), Text("Este protótipo salva suas solicitações neste aparelho. Para enviar ao clube e sincronizar com o painel, será necessário conectar o sistema a um servidor.", 10, false, Muted) }
        }, "#EAF4F1"));
    }

    private void AddQuickAction(string title, string detail, EventHandler handler)
    {
        var row = new Grid { ColumnDefinitions = new ColumnDefinitionCollection { new(GridLength.Star), new(40) }, ColumnSpacing = 8 };
        var text = Stack(3);
        text.Children.Add(Text(title, 13, true));
        text.Children.Add(Text(detail, 10, false, Muted));
        row.Children.Add(text);
        var go = new Button { Text = "›", FontSize = 24, BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb(Teal), Padding = 0 };
        go.Clicked += handler;
        Grid.SetColumn(go, 1);
        row.Children.Add(go);
        PageContent.Children.Add(Card(row));
    }

    private void ShowEvents()
    {
        _currentPage = "events";
        SetTabColors();
        PageTitle("Agenda do clube", "Eventos", "Escolha um evento e confirme seu interesse.");
        AddEvent("Feijoada beneficente", "08 nov · 12h às 16h", "Somente associados", "Salão social");
        AddEvent("Feijoada beneficente", "15 nov · 11h às 17h", "Aberto ao público", "Área externa");
        AddEvent("Jantar de confraternização", "28 nov · 19h", "Somente associados", "Salão social");
        PageContent.Children.Add(Text("Minhas inscrições", 15, true));
        AddSavedItems(_interestedEvents, "Você ainda não demonstrou interesse em eventos.");
    }

    private void AddEvent(string name, string date, string audience, string place)
    {
        var content = Stack(7);
        content.Children.Add(Text(date, 10, true, Teal));
        content.Children.Add(Text(name, 15, true));
        content.Children.Add(Text($"{audience} · {place}", 10, false, Muted));
        content.Children.Add(Action("Tenho interesse", async (_, _) =>
        {
            if (!_interestedEvents.Contains(name))
            {
                _interestedEvents.Insert(0, $"{name} · {date}");
                SaveList("interested-events", _interestedEvents);
            }
            await DisplayAlertAsync("Interesse registrado", "O evento foi salvo em Minhas inscrições neste aparelho. O clube ainda não recebeu a inscrição.", "Entendi");
            ShowEvents();
        }));
        PageContent.Children.Add(Card(content));
    }

    private void ShowBookings()
    {
        _currentPage = "bookings";
        SetTabColors();
        PageTitle("Espaços do clube", "Reservas", "Peça uma data para usar um espaço do clube.");
        PageContent.Children.Add(Text("Nova solicitação", 15, true));
        var space = new Picker { Title = "Escolha o espaço", ItemsSource = new List<string> { "Salão social", "Quiosque", "Campo de futebol" }, HeightRequest = 48 };
        var date = new DatePicker { Date = DateTime.Today.AddDays(1), MinimumDate = DateTime.Today, Format = "dd/MM/yyyy", HeightRequest = 48 };
        var time = new TimePicker { Time = new TimeSpan(14, 0, 0), HeightRequest = 48 };
        var purpose = new Entry { Placeholder = "Motivo da reserva (ex.: aniversário)", HeightRequest = 48 };
        var form = Stack(9);
        form.Children.Add(Text("Espaço", 10, true, Muted)); form.Children.Add(space);
        form.Children.Add(Text("Data", 10, true, Muted)); form.Children.Add(date);
        form.Children.Add(Text("Horário", 10, true, Muted)); form.Children.Add(time);
        form.Children.Add(Text("Finalidade", 10, true, Muted)); form.Children.Add(purpose);
        form.Children.Add(Action("Salvar solicitação", async (_, _) =>
        {
            if (space.SelectedItem is null) { await DisplayAlertAsync("Falta escolher", "Escolha o espaço que deseja reservar.", "OK"); return; }
            if (string.IsNullOrWhiteSpace(purpose.Text)) { await DisplayAlertAsync("Falta informar", "Escreva a finalidade da reserva.", "OK"); return; }
            var item = $"{space.SelectedItem} · {date.Date:dd/MM/yyyy} às {time.Time:hh\\:mm} · {purpose.Text.Trim()} · Aguardando";
            _reservations.Insert(0, item); SaveList("reservations", _reservations);
            await DisplayAlertAsync("Salvo no aparelho", "Sua solicitação foi salva localmente. Ela ainda não foi enviada ao clube.", "OK");
            ShowBookings();
        }));
        PageContent.Children.Add(Card(form));
        PageContent.Children.Add(Text("Minhas solicitações", 15, true));
        AddSavedItems(_reservations, "Você ainda não tem solicitações de reserva.");
    }

    private void ShowDues()
    {
        _currentPage = "dues";
        SetTabColors();
        PageTitle("Financeiro", "Mensalidades", "Consulte os valores demonstrativos do associado.");
        var bill = Stack(7);
        bill.Children.Add(Text("NOVEMBRO · 2026", 9, true, Muted));
        bill.Children.Add(Text("R$ 90,00", 24, true));
        bill.Children.Add(Text("Vencimento em 10/11/2026", 11, false, Muted));
        bill.Children.Add(Text("Situação demonstrativa: em aberto", 10, true, "#B48229"));
        bill.Children.Add(Action("Anotar pagamento feito", async (_, _) =>
        {
            var proof = await DisplayPromptAsync("Informar pagamento", "Digite uma referência ou observação (ex.: Pix feito hoje).", "Salvar", "Cancelar", "Referência", maxLength: 80);
            if (!string.IsNullOrWhiteSpace(proof))
            {
                _paymentNotes.Insert(0, $"Novembro/2026 · {proof.Trim()} · Aguardando conferência");
                SaveList("payment-notes", _paymentNotes);
                await DisplayAlertAsync("Anotado neste aparelho", "O clube não foi notificado. Esta anotação não confirma nem efetua um pagamento.", "Entendi");
                ShowDues();
            }
        }));
        PageContent.Children.Add(Card(bill));
        PageContent.Children.Add(Text("Anotações de pagamento", 15, true));
        AddSavedItems(_paymentNotes, "Nenhuma anotação de pagamento.");
    }

    private void ShowProfile()
    {
        _currentPage = "profile";
        SetTabColors();
        PageTitle("Minha conta", "Perfil e ajuda", "Dependentes, solicitações e contato com o clube.");
        var dependents = Stack(8);
        dependents.Children.Add(Text("Dependentes", 15, true));
        dependents.Children.Add(Text("Cadastre pessoas vinculadas ao seu associado.", 10, false, Muted));
        dependents.Children.Add(Action("＋ Adicionar dependente", async (_, _) =>
        {
            var name = await DisplayPromptAsync("Novo dependente", "Nome completo", "Salvar", "Cancelar", "Nome");
            if (string.IsNullOrWhiteSpace(name)) return;
            var relation = await DisplayActionSheetAsync("Parentesco", "Cancelar", null, "Cônjuge", "Filho(a)", "Outro");
            if (relation is null or "Cancelar") return;
            _dependents.Insert(0, $"{name.Trim()} · {relation}"); SaveList("dependents", _dependents); ShowProfile();
        }));
        PageContent.Children.Add(Card(dependents));
        AddSavedItems(_dependents, "Nenhum dependente cadastrado.");
        PageContent.Children.Add(Text("Fale com o clube", 15, true));
        var type = new Picker { Title = "Tipo de contato", ItemsSource = new List<string> { "Dúvida", "Solicitação", "Reclamação" }, HeightRequest = 48 };
        var subject = new Entry { Placeholder = "Assunto", HeightRequest = 48 };
        var message = new Editor { Placeholder = "Escreva sua mensagem", AutoSize = EditorAutoSizeOption.TextChanges, HeightRequest = 95 };
        var contact = Stack(8);
        contact.Children.Add(type); contact.Children.Add(subject); contact.Children.Add(message);
        contact.Children.Add(Action("Salvar mensagem", async (_, _) =>
        {
            if (type.SelectedItem is null || string.IsNullOrWhiteSpace(subject.Text) || string.IsNullOrWhiteSpace(message.Text))
            { await DisplayAlertAsync("Preencha os campos", "Escolha o tipo e informe o assunto e a mensagem.", "OK"); return; }
            _messages.Insert(0, $"{DateTime.Now:dd/MM HH:mm} · {type.SelectedItem}: {subject.Text.Trim()} — {message.Text.Trim()}");
            SaveList("messages", _messages);
            await DisplayAlertAsync("Salvo neste aparelho", "A mensagem foi guardada localmente e ainda não chegou ao clube.", "OK");
            ShowProfile();
        }));
        PageContent.Children.Add(Card(contact));
        PageContent.Children.Add(Text("Minhas mensagens", 15, true));
        AddSavedItems(_messages, "Você ainda não salvou mensagens.");
    }

    private void AddSavedItems(ObservableCollection<string> items, string emptyText)
    {
        if (items.Count == 0) { PageContent.Children.Add(Text(emptyText, 10, false, Muted)); return; }
        foreach (var item in items) PageContent.Children.Add(Card(Text(item, 11)));
    }

    private async void OnHelpClicked(object? sender, EventArgs e) =>
        await DisplayAlertAsync("ClubeFish", "Use as abas no rodapé para abrir Início, Eventos, Reservas, Financeiro e Perfil. Os dados deste protótipo ficam neste aparelho.", "Entendi");

    private void SetTabColors()
    {
        var active = Color.FromArgb(Teal); var inactive = Color.FromArgb(Muted);
        HomeTab.TextColor = _currentPage == "home" ? active : inactive;
        EventsTab.TextColor = _currentPage == "events" ? active : inactive;
        BookingsTab.TextColor = _currentPage == "bookings" ? active : inactive;
        DuesTab.TextColor = _currentPage == "dues" ? active : inactive;
        ProfileTab.TextColor = _currentPage == "profile" ? active : inactive;
    }

    private void OnHomeTab(object? sender, EventArgs e) => ShowHome();
    private void OnEventsTab(object? sender, EventArgs e) => ShowEvents();
    private void OnBookingsTab(object? sender, EventArgs e) => ShowBookings();
    private void OnDuesTab(object? sender, EventArgs e) => ShowDues();
    private void OnProfileTab(object? sender, EventArgs e) => ShowProfile();
}

