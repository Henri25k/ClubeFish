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
    private readonly ObservableCollection<LocalReservation> _reservations;
    private readonly ObservableCollection<LocalDependent> _dependents;
    private readonly ObservableCollection<LocalMessage> _messages;
    private readonly ObservableCollection<string> _interestedEvents;
    private readonly ObservableCollection<string> _paymentNotes;
    private readonly ObservableCollection<LocalMembershipApplication> _applications;

    public MainPage()
    {
        InitializeComponent();
        _reservations = LoadItems<LocalReservation>("reservations");
        _dependents = LoadItems<LocalDependent>("dependents");
        _messages = LoadItems<LocalMessage>("messages");
        _interestedEvents = LoadItems<string>("interested-events");
        _paymentNotes = LoadItems<string>("payment-notes");
        _applications = LoadItems<LocalMembershipApplication>("membership-applications");
        ShowHome();
    }

    private ObservableCollection<T> LoadItems<T>(string key)
    {
        try { return new ObservableCollection<T>(JsonSerializer.Deserialize<List<T>>(Preferences.Get($"clubefish.{key}", "[]")) ?? []); }
        catch { return []; }
    }

    private void SaveItems<T>(string key, ObservableCollection<T> values) =>
        Preferences.Set($"clubefish.{key}", JsonSerializer.Serialize(values));

    private Label Text(string value, int size = 13, bool bold = false, string color = Ink) =>
        new() { Text = value, FontSize = size, FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None, TextColor = Color.FromArgb(color) };

    private VerticalStackLayout Stack(int spacing = 8) => new() { Spacing = spacing };

    private Border Card(View content, string background = "#FFFFFF") => new()
    {
        Content = content, Padding = 15, BackgroundColor = Color.FromArgb(background), Stroke = Color.FromArgb(Line),
        StrokeThickness = 1, StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 13 }
    };

    private Button Action(string title, EventHandler handler, bool primary = true)
    {
        var button = new Button { Text = title, FontSize = 12, FontAttributes = FontAttributes.Bold, CornerRadius = 9, HeightRequest = 44,
            BackgroundColor = Color.FromArgb(primary ? Teal : "#EAF4F1"), TextColor = Color.FromArgb(primary ? "#FFFFFF" : Teal) };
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
        _currentPage = "home"; SetTabColors();
        PageTitle("Área do associado", "Olá, João! 👋", "Bem-vindo de volta ao Clube Foz.");
        var welcome = Stack(9);
        welcome.Children.Add(Text("SÓCIO ASSOCIADO · COM DIREITO A VOTO", 9, true, "#C5E8DF"));
        welcome.Children.Add(Text("Seu clube, sempre perto.", 20, true, "#FFFFFF"));
        welcome.Children.Add(Text("Cadastro ativo · Clube Foz", 11, false, "#DDF1EA"));
        PageContent.Children.Add(Card(welcome, Teal));
        var upcoming = UpcomingEvents().First();
        var next = Stack(5);
        next.Children.Add(Text("PRÓXIMO EVENTO", 9, true, Muted));
        next.Children.Add(Text(upcoming.Name, 15, true));
        next.Children.Add(Text($"{upcoming.Start:dd/MM} · {upcoming.Start:HH:mm} · {upcoming.Place}", 11, false, Muted));
        next.Children.Add(Action("Ver eventos", OnEventsTab));
        PageContent.Children.Add(Card(next));
        PageContent.Children.Add(Text("O que você precisa?", 16, true));
        AddQuickAction("Reservar um espaço", "Escolha espaço, início e término.", OnBookingsTab);
        AddQuickAction("Consultar mensalidades", "Veja vencimentos e situação financeira.", OnDuesTab);
        AddQuickAction("Adicionar dependente", "Inclua pessoas da sua família.", OnProfileTab);
        PageContent.Children.Add(Card(new VerticalStackLayout { Spacing = 5, Children = {
            Text("Dados desta demonstração", 12, true, Teal),
            Text("O app salva localmente no aparelho. O envio ao painel web ainda não está conectado nesta versão.", 10, false, Muted)
        }}, "#EAF4F1"));
    }

    private void AddQuickAction(string title, string detail, EventHandler handler)
    {
        var row = new Grid { ColumnDefinitions = new ColumnDefinitionCollection { new(GridLength.Star), new(40) }, ColumnSpacing = 8 };
        var copy = Stack(3); copy.Children.Add(Text(title, 13, true)); copy.Children.Add(Text(detail, 10, false, Muted)); row.Children.Add(copy);
        var go = new Button { Text = "›", FontSize = 24, BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb(Teal), Padding = 0 };
        go.Clicked += handler; Grid.SetColumn(go, 1); row.Children.Add(go); PageContent.Children.Add(Card(row));
    }

    private (string Name, DateTime Start, DateTime End, string Audience, string Place)[] UpcomingEvents()
    {
        var first = DateTime.Today.AddDays(7).AddHours(12);
        var second = DateTime.Today.AddDays(14).AddHours(11);
        var third = DateTime.Today.AddDays(27).AddHours(19);
        return [
            ("Almoço do clube", first, first.AddHours(4), "Somente associados", "Salão social"),
            ("Feijoada beneficente", second, second.AddHours(6), "Aberto ao público", "Área externa"),
            ("Jantar de confraternização", third, third.AddHours(3), "Somente associados", "Salão social")
        ];
    }

    private void ShowEvents()
    {
        _currentPage = "events"; SetTabColors();
        PageTitle("Agenda do clube", "Eventos", "Confira o público, local e horário e registre interesse.");
        foreach (var item in UpcomingEvents()) AddEvent(item.Name, item.Start, item.End, item.Audience, item.Place);
        PageContent.Children.Add(Text("Minhas inscrições", 15, true));
        AddSavedItems(_interestedEvents, "Você ainda não demonstrou interesse em eventos.");
    }

    private void AddEvent(string name, DateTime start, DateTime end, string audience, string place)
    {
        var content = Stack(7);
        content.Children.Add(Text($"{start:ddd, dd/MM} · {start:HH:mm} às {end:HH:mm}", 10, true, Teal));
        content.Children.Add(Text(name, 15, true));
        content.Children.Add(Text($"{audience} · {place}", 10, false, Muted));
        content.Children.Add(Action("Tenho interesse", async (_, _) =>
        {
            var item = $"{name} · {start:dd/MM/yyyy HH:mm}";
            if (!_interestedEvents.Contains(item)) { _interestedEvents.Insert(0, item); SaveItems("interested-events", _interestedEvents); }
            await DisplayAlertAsync("Interesse anotado", "O interesse ficou salvo neste aparelho; o clube ainda não recebeu a inscrição.", "Entendi");
            ShowEvents();
        }));
        PageContent.Children.Add(Card(content));
    }

    private void ShowBookings()
    {
        _currentPage = "bookings"; SetTabColors();
        PageTitle("Espaços do clube", "Reservas", "Informe o período completo para solicitar um espaço.");
        var space = new Picker { Title = "Escolha o espaço", ItemsSource = new List<string> { "Salão social", "Quiosque", "Campo de futebol" }, HeightRequest = 48 };
        var startDate = new DatePicker { Date = DateTime.Today.AddDays(1), MinimumDate = DateTime.Today, Format = "dd/MM/yyyy", HeightRequest = 48 };
        var startTime = new TimePicker { Time = new TimeSpan(14, 0, 0), HeightRequest = 48 };
        var endDate = new DatePicker { Date = DateTime.Today.AddDays(1), MinimumDate = DateTime.Today, Format = "dd/MM/yyyy", HeightRequest = 48 };
        var endTime = new TimePicker { Time = new TimeSpan(18, 0, 0), HeightRequest = 48 };
        var purpose = new Entry { Placeholder = "Finalidade (festa, churrasco, feijoada…)", HeightRequest = 48 };
        var form = Stack(8);
        form.Children.Add(Text("Espaço", 10, true, Muted)); form.Children.Add(space);
        form.Children.Add(Text("Início · data e horário", 10, true, Muted)); form.Children.Add(startDate); form.Children.Add(startTime);
        form.Children.Add(Text("Término · data e horário", 10, true, Muted)); form.Children.Add(endDate); form.Children.Add(endTime);
        form.Children.Add(purpose);
        form.Children.Add(Action("Salvar pedido de reserva", async (_, _) =>
        {
            if (space.SelectedItem is null) { await DisplayAlertAsync("Falta escolher", "Escolha o espaço desejado.", "OK"); return; }
            if (string.IsNullOrWhiteSpace(purpose.Text)) { await DisplayAlertAsync("Falta informar", "Escreva a finalidade da reserva.", "OK"); return; }
            var start = (startDate.Date?.Date ?? DateTime.Today) + (startTime.Time ?? TimeSpan.Zero); var end = (endDate.Date?.Date ?? DateTime.Today) + (endTime.Time ?? TimeSpan.Zero);
            if (end <= start) { await DisplayAlertAsync("Período inválido", "O término precisa ser depois do início.", "OK"); return; }
            var conflict = _reservations.Any(r => r.Space == (string)space.SelectedItem && r.Status != "Recusada" && start < r.End && end > r.Start);
            if (conflict) { await DisplayAlertAsync("Conflito de horário", "Já existe uma solicitação para esse espaço nesse período.", "OK"); return; }
            _reservations.Insert(0, new LocalReservation { Space = (string)space.SelectedItem, Purpose = purpose.Text.Trim(), Start = start, End = end, Status = "Aguardando aprovação" });
            SaveItems("reservations", _reservations);
            await DisplayAlertAsync("Pedido salvo", "O pedido ficou salvo no aparelho. O clube ainda não foi notificado.", "OK"); ShowBookings();
        }));
        PageContent.Children.Add(Card(form));
        PageContent.Children.Add(Text("Meus pedidos", 15, true));
        if (_reservations.Count == 0) PageContent.Children.Add(Text("Você ainda não fez pedidos de reserva.", 10, false, Muted));
        foreach (var r in _reservations) PageContent.Children.Add(Card(Text($"{r.Space} · {r.Start:dd/MM/yyyy HH:mm} – {r.End:dd/MM/yyyy HH:mm}\n{r.Purpose}\nSituação: {r.Status}", 11)));
    }

    private void ShowDues()
    {
        _currentPage = "dues"; SetTabColors();
        PageTitle("Financeiro", "Mensalidades", "Consulte as competências demonstrativas do associado.");
        var current = DateTime.Today;
        var open = Stack(7);
        open.Children.Add(Text(current.ToString("MMMM · yyyy").ToUpperInvariant(), 9, true, Muted));
        open.Children.Add(Text("R$ 90,00", 24, true));
        open.Children.Add(Text($"Vencimento em {new DateTime(current.Year,current.Month,Math.Min(10,DateTime.DaysInMonth(current.Year,current.Month))):dd/MM/yyyy}", 11, false, Muted));
        open.Children.Add(Text("Situação: em aberto (demonstração)", 10, true, "#B48229"));
        open.Children.Add(Action("Anotar pagamento feito", async (_, _) =>
        {
            var note = await DisplayPromptAsync("Informar pagamento", "Digite uma referência (ex.: Pix feito hoje).", "Salvar", "Cancelar", "Referência", maxLength: 80);
            if (string.IsNullOrWhiteSpace(note)) return;
            var item = $"{current:MM/yyyy} · {note.Trim()} · Aguardando conferência";
            _paymentNotes.Insert(0, item); SaveItems("payment-notes", _paymentNotes);
            await DisplayAlertAsync("Anotado no aparelho", "A anotação não confirma nem efetua o pagamento e ainda não chegou ao tesoureiro.", "Entendi"); ShowDues();
        }));
        PageContent.Children.Add(Card(open));
        var previous = current.AddMonths(-1);
        PageContent.Children.Add(Card(Text($"{previous:MM/yyyy} · R$ 90,00 · Pago (demonstração)", 11)));
        PageContent.Children.Add(Text("Anotações de pagamento", 15, true));
        AddSavedItems(_paymentNotes, "Nenhuma anotação de pagamento.");
    }

    private void ShowProfile()
    {
        _currentPage = "profile"; SetTabColors();
        PageTitle("Minha conta", "Perfil e ajuda", "Dependentes, cadastro, solicitações e reclamações.");
        var profile = Stack(7);
        profile.Children.Add(Text("João Exemplo", 15, true));
        profile.Children.Add(Text("Clube Foz · Sócio associado · Ativo · com direito a voto", 10, false, Muted));
        profile.Children.Add(Action("Solicitar cadastro de associado", OnMembershipRequest, false));
        PageContent.Children.Add(Card(profile));
        PageContent.Children.Add(Text("Dependentes", 15, true));
        PageContent.Children.Add(Action("＋ Adicionar dependente", OnAddDependent));
        foreach (var d in _dependents) PageContent.Children.Add(Card(Text($"{d.Name} · {d.Relationship}\nNascimento: {d.BirthDate} · {d.Email}", 11)));
        if (_dependents.Count == 0) PageContent.Children.Add(Text("Nenhum dependente cadastrado.", 10, false, Muted));
        PageContent.Children.Add(Text("Fale com o clube", 15, true));
        var type = new Picker { Title = "Tipo de mensagem", ItemsSource = new List<string> { "Solicitação", "Reclamação", "Dúvida" }, HeightRequest = 48 };
        var subject = new Entry { Placeholder = "Assunto", HeightRequest = 48 };
        var message = new Editor { Placeholder = "Escreva sua mensagem", AutoSize = EditorAutoSizeOption.TextChanges, HeightRequest = 95 };
        var contact = Stack(8); contact.Children.Add(type); contact.Children.Add(subject); contact.Children.Add(message);
        contact.Children.Add(Action("Salvar mensagem", async (_, _) =>
        {
            if (type.SelectedItem is null || string.IsNullOrWhiteSpace(subject.Text) || string.IsNullOrWhiteSpace(message.Text))
            { await DisplayAlertAsync("Preencha os campos", "Escolha o tipo e informe o assunto e a mensagem.", "OK"); return; }
            _messages.Insert(0, new LocalMessage { Category = type.SelectedItem.ToString()!, Subject = subject.Text.Trim(), Body = message.Text.Trim(), CreatedAt = DateTime.Now, Status = "Aberta" });
            SaveItems("messages", _messages);
            await DisplayAlertAsync("Mensagem salva", "Ela ficou no aparelho e ainda não chegou ao clube.", "OK"); ShowProfile();
        }));
        PageContent.Children.Add(Card(contact));
        PageContent.Children.Add(Text("Minhas mensagens", 15, true));
        foreach (var m in _messages) PageContent.Children.Add(Card(Text($"{m.Category} · {m.CreatedAt:dd/MM HH:mm}\n{m.Subject}\n{m.Body}\nSituação: {m.Status}", 11)));
        if (_messages.Count == 0) PageContent.Children.Add(Text("Nenhuma mensagem salva.", 10, false, Muted));
        PageContent.Children.Add(Text("Cadastros solicitados", 15, true));
        foreach (var a in _applications) PageContent.Children.Add(Card(Text($"{a.Name} · {a.Type} · {a.Club}\nSituação: {a.Status}", 11)));
        if (_applications.Count == 0) PageContent.Children.Add(Text("Nenhuma solicitação de cadastro.", 10, false, Muted));
        PageContent.Children.Add(Card(Text("Os registros deste app são locais. Login, análise pelo presidente e sincronização com o painel ainda não estão conectados.", 10, false, Muted), "#EAF4F1"));
    }

    private async void OnAddDependent(object? sender, EventArgs e)
    {
        var name = await DisplayPromptAsync("Novo dependente", "Nome completo", "Continuar", "Cancelar", "Nome");
        if (string.IsNullOrWhiteSpace(name)) return;
        var relation = await DisplayPromptAsync("Parentesco", "Ex.: cônjuge, filho(a)", "Continuar", "Cancelar", "Parentesco");
        if (string.IsNullOrWhiteSpace(relation)) return;
        var birth = await DisplayPromptAsync("Nascimento", "Data no formato dd/MM/aaaa", "Salvar", "Cancelar", "Data");
        var email = await DisplayPromptAsync("E-mail", "E-mail do dependente (opcional)", "Salvar", "Pular", "E-mail");
        _dependents.Insert(0, new LocalDependent { Name = name.Trim(), Relationship = relation.Trim(), BirthDate = birth?.Trim() ?? "", Email = email?.Trim() ?? "" });
        SaveItems("dependents", _dependents); ShowProfile();
    }

    private async void OnMembershipRequest(object? sender, EventArgs e)
    {
        var club = await DisplayActionSheetAsync("Escolha o clube", "Cancelar", null, "Clube Foz Centro", "Clube Foz Norte", "Clube Guaíra Centro", "Clube Guaíra Lago");
        if (string.IsNullOrWhiteSpace(club) || club == "Cancelar") return;
        var type = await DisplayActionSheetAsync("Tipo de associado", "Cancelar", null, "Sócio associado", "Sócio fundador", "Sócio convidado", "Simpatizante");
        if (string.IsNullOrWhiteSpace(type) || type == "Cancelar") return;
        var name = await DisplayPromptAsync("Cadastro", "Nome completo", "Continuar", "Cancelar", "Nome");
        if (string.IsNullOrWhiteSpace(name)) return;
        var cpf = await DisplayPromptAsync("Cadastro", "CPF", "Continuar", "Cancelar", "CPF");
        var birth = await DisplayPromptAsync("Cadastro", "Data de nascimento (dd/MM/aaaa)", "Continuar", "Cancelar", "Nascimento");
        var sex = await DisplayActionSheetAsync("Sexo", "Cancelar", null, "Feminino", "Masculino", "Outro", "Não informado");
        if (sex == "Cancelar" || string.IsNullOrEmpty(sex)) return;
        var marital = await DisplayActionSheetAsync("Estado civil", "Cancelar", null, "Solteiro(a)", "Casado(a)", "União estável", "Divorciado(a)", "Viúvo(a)", "Não informado");
        if (marital == "Cancelar" || string.IsNullOrEmpty(marital)) return;
        var address = await DisplayPromptAsync("Cadastro", "Endereço", "Continuar", "Cancelar", "Endereço");
        var neighborhood = await DisplayPromptAsync("Cadastro", "Bairro", "Continuar", "Cancelar", "Bairro");
        var city = await DisplayPromptAsync("Cadastro", "Cidade", "Continuar", "Cancelar", "Cidade");
        var state = await DisplayPromptAsync("Cadastro", "UF", "Continuar", "Cancelar", "UF", maxLength: 2);
        var phone = await DisplayPromptAsync("Cadastro", "Telefone", "Continuar", "Cancelar", "Telefone");
        var email = await DisplayPromptAsync("Cadastro", "E-mail", "Continuar", "Cancelar", "E-mail", keyboard: Keyboard.Email);
        var interests = await DisplayPromptAsync("Interesses", "Separe por vírgulas (pesca, comida, bebida…)", "Salvar", "Cancelar", "Interesses");
        if (string.IsNullOrWhiteSpace(email)) return;
        var status = type is "Sócio convidado" or "Simpatizante" ? "Aguardando aprovação" : "Ativo";
        _applications.Insert(0, new LocalMembershipApplication { Club = club, Name = name.Trim(), Type = type, Cpf = cpf ?? "", BirthDate = birth ?? "", Sex = sex, MaritalStatus = marital, Address = address ?? "", Neighborhood = neighborhood ?? "", City = city ?? "", State = state ?? "", Phone = phone ?? "", Email = email.Trim(), Interests = interests ?? "", Status = status });
        SaveItems("membership-applications", _applications);
        await DisplayAlertAsync("Cadastro salvo", status == "Aguardando aprovação" ? "O cadastro está aguardando aprovação. Ele ficou salvo neste aparelho; o presidente ainda não foi notificado." : "O cadastro de demonstração foi salvo neste aparelho.", "Entendi");
        ShowProfile();
    }

    private void AddSavedItems(ObservableCollection<string> items, string emptyText)
    {
        if (items.Count == 0) { PageContent.Children.Add(Text(emptyText, 10, false, Muted)); return; }
        foreach (var item in items) PageContent.Children.Add(Card(Text(item, 11)));
    }

    private async void OnHelpClicked(object? sender, EventArgs e) =>
        await DisplayAlertAsync("ClubeFish", "Use as abas no rodapé para abrir Início, Eventos, Reservas, Financeiro e Perfil. Os dados são locais neste protótipo.", "Entendi");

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

public sealed class LocalReservation { public string Space { get; set; } = ""; public string Purpose { get; set; } = ""; public DateTime Start { get; set; } public DateTime End { get; set; } public string Status { get; set; } = ""; }
public sealed class LocalDependent { public string Name { get; set; } = ""; public string Relationship { get; set; } = ""; public string BirthDate { get; set; } = ""; public string Email { get; set; } = ""; }
public sealed class LocalMessage { public string Category { get; set; } = ""; public string Subject { get; set; } = ""; public string Body { get; set; } = ""; public DateTime CreatedAt { get; set; } public string Status { get; set; } = ""; }
public sealed class LocalMembershipApplication { public string Club { get; set; } = ""; public string Name { get; set; } = ""; public string Type { get; set; } = ""; public string Cpf { get; set; } = ""; public string BirthDate { get; set; } = ""; public string Sex { get; set; } = ""; public string MaritalStatus { get; set; } = ""; public string Address { get; set; } = ""; public string Neighborhood { get; set; } = ""; public string City { get; set; } = ""; public string State { get; set; } = ""; public string Phone { get; set; } = ""; public string Email { get; set; } = ""; public string Interests { get; set; } = ""; public string Status { get; set; } = ""; }



