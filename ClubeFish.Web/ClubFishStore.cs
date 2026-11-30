using System.Text.Json;

namespace ClubeFish.Web;

public sealed class ClubeFishData
{
    public List<Club> Clubs { get; set; } = [];
    public List<Member> Members { get; set; } = [];
    public List<Dependent> Dependents { get; set; } = [];
    public List<ClubEvent> Events { get; set; } = [];
    public List<Due> Dues { get; set; } = [];
    public List<Reservation> Reservations { get; set; } = [];
    public List<MemberMessage> Messages { get; set; } = [];
    public List<AccessRequest> AccessRequests { get; set; } = [];
}

public sealed class Club
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public string Acronym { get; set; } = "";
    public string Address { get; set; } = "";
    public string Neighborhood { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "PR";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public decimal MonthlyFee { get; set; } = 90m;
    public List<string> Spaces { get; set; } = ["Salão social", "Quiosque", "Campo de futebol"];
}

public sealed class Member
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ClubId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Cpf { get; set; } = "";
    public string Address { get; set; } = "";
    public string Neighborhood { get; set; } = "";
    public string Sex { get; set; } = "Não informado";
    public string MaritalStatus { get; set; } = "Não informado";
    public string City { get; set; } = "";
    public string State { get; set; } = "PR";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string BirthDate { get; set; } = "";
    public List<string> Interests { get; set; } = [];
    public string Type { get; set; } = "Sócio associado";
    public string Status { get; set; } = "Ativo";
    public string Role { get; set; } = "Associado";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public sealed class Dependent
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string MemberId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Relationship { get; set; } = "";
    public string BirthDate { get; set; } = "";
    public string Email { get; set; } = "";
}

public sealed class ClubEvent
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ClubId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Start { get; set; } = "";
    public string End { get; set; } = "";
    public string Audience { get; set; } = "Somente associados";
    public string Location { get; set; } = "";
    public List<string> Interests { get; set; } = [];
    public List<string> Registrations { get; set; } = [];
}

public sealed class Due
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ClubId { get; set; } = "";
    public string MemberId { get; set; } = "";
    public string Competence { get; set; } = "";
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
    public string Status { get; set; } = "Em aberto";
    public string PaidAt { get; set; } = "";
}

public sealed class Reservation
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ClubId { get; set; } = "";
    public string MemberId { get; set; } = "";
    public string MemberName { get; set; } = "";
    public string Space { get; set; } = "";
    public string Purpose { get; set; } = "";
    public string Start { get; set; } = "";
    public string End { get; set; } = "";
    public string Status { get; set; } = "Aguardando aprovação";
}

public sealed class MemberMessage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ClubId { get; set; } = "";
    public string MemberId { get; set; } = "";
    public string MemberName { get; set; } = "";
    public string Category { get; set; } = "Solicitação";
    public string Subject { get; set; } = "";
    public string Body { get; set; } = "";
    public string Status { get; set; } = "Aberta";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public sealed class AccessRequest
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ClubId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "Administrador do clube";
    public string Status { get; set; } = "Aguardando aprovação";
}

public sealed class ClubFishStore
{
    private readonly string _path;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private ClubeFishData _data;

    public ClubFishStore(IWebHostEnvironment environment)
    {
        var folder = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(folder);
        _path = Path.Combine(folder, "clubefish.json");
        _data = LoadOrSeed();
    }

    public async Task<ClubeFishData> ReadAsync()
    {
        await _gate.WaitAsync();
        try { return JsonSerializer.Deserialize<ClubeFishData>(JsonSerializer.Serialize(_data, _json), _json)!; }
        finally { _gate.Release(); }
    }

    public async Task UpdateAsync(Action<ClubeFishData> update)
    {
        await _gate.WaitAsync();
        try
        {
            update(_data);
            var temp = _path + ".tmp";
            await File.WriteAllTextAsync(temp, JsonSerializer.Serialize(_data, _json));
            File.Move(temp, _path, true);
        }
        finally { _gate.Release(); }
    }

    private ClubeFishData LoadOrSeed()
    {
        if (File.Exists(_path))
        {
            try { return JsonSerializer.Deserialize<ClubeFishData>(File.ReadAllText(_path), _json) ?? Seed(); }
            catch { return Seed(); }
        }
        var data = Seed();
        File.WriteAllText(_path, JsonSerializer.Serialize(data, _json));
        return data;
    }

    private static ClubeFishData Seed()
    {
        var data = new ClubeFishData();
        var foz1 = new Club { Name = "Clube Foz Centro", Acronym = "FZC", City = "Foz do Iguaçu", Address = "Rua das Flores, 100", Neighborhood = "Centro", Email = "centro@example.invalid", Phone = "(00) 00000-0000" };
        var foz2 = new Club { Name = "Clube Foz Norte", Acronym = "FZN", City = "Foz do Iguaçu", Address = "Avenida Paraná, 200", Neighborhood = "Jardim América", Email = "norte@example.invalid", Phone = "(00) 00000-0000" };
        var guaira1 = new Club { Name = "Clube Guaíra Centro", Acronym = "GRC", City = "Guaíra", Address = "Rua Paraguai, 50", Neighborhood = "Centro", Email = "guaira1@example.invalid", Phone = "(00) 00000-0000" };
        var guaira2 = new Club { Name = "Clube Guaíra Lago", Acronym = "GRL", City = "Guaíra", Address = "Avenida Beira Rio, 300", Neighborhood = "Lago", Email = "guaira2@example.invalid", Phone = "(00) 00000-0000" };
        data.Clubs.AddRange([foz1, foz2, guaira1, guaira2]);

        var member = new Member { ClubId = foz1.Id, Name = "João Exemplo", Type = "Sócio fundador", Email = "joao@example.invalid", City = foz1.City, State = "PR", Interests = ["Pesca", "Churrasco"], Role = "Presidente" };
        var member2 = new Member { ClubId = foz1.Id, Name = "Maria Exemplo", Type = "Sócio associado", Email = "maria@example.invalid", City = foz1.City, State = "PR", Interests = ["Eventos", "Café"], Role = "Tesoureiro" };
        var guest = new Member { ClubId = foz1.Id, Name = "Pessoa Convidada (exemplo)", Type = "Sócio convidado", Email = "convidado@example.invalid", City = foz1.City, State = "PR", Status = "Aguardando aprovação", Interests = ["Eventos"] };
        data.Members.AddRange([member, member2, guest]);
        data.Dependents.Add(new Dependent { MemberId = member.Id, Name = "Dependente Exemplo", Relationship = "Filho(a)", BirthDate = "2015-05-10" });

        var now = DateTime.Now;
        var picnic = new ClubEvent { ClubId = foz1.Id, Name = "Almoço de confraternização", Description = "Almoço para a comunidade do clube.", Start = now.Date.AddDays(8).AddHours(12).ToString("O"), End = now.Date.AddDays(8).AddHours(16).ToString("O"), Audience = "Somente associados", Location = "Salão social", Interests = ["Comida", "Família"] };
        var charity = new ClubEvent { ClubId = foz1.Id, Name = "Feijoada beneficente", Description = "Evento beneficente aberto à comunidade.", Start = now.Date.AddDays(15).AddHours(11).ToString("O"), End = now.Date.AddDays(15).AddHours(17).ToString("O"), Audience = "Aberto ao público", Location = "Área externa", Interests = ["Comida", "Música"] };
        data.Events.AddRange([picnic, charity]);
        var competence = now.ToString("MM/yyyy");
        data.Dues.AddRange([
            new Due { ClubId = foz1.Id, MemberId = member.Id, Competence = competence, Amount = foz1.MonthlyFee, DueDate = now.Date.AddDays(10).ToString("yyyy-MM-dd"), Status = "Em aberto" },
            new Due { ClubId = foz1.Id, MemberId = member2.Id, Competence = competence, Amount = foz1.MonthlyFee, DueDate = now.Date.AddDays(10).ToString("yyyy-MM-dd"), Status = "Pago", PaidAt = now.Date.AddDays(-1).ToString("yyyy-MM-dd") }
        ]);
        data.Reservations.Add(new Reservation { ClubId = foz1.Id, MemberId = member.Id, MemberName = member.Name, Space = "Quiosque", Purpose = "Almoço em família (exemplo)", Start = now.Date.AddDays(4).AddHours(12).ToString("O"), End = now.Date.AddDays(4).AddHours(16).ToString("O") });
        data.Messages.Add(new MemberMessage { ClubId = foz1.Id, MemberId = member2.Id, MemberName = member2.Name, Category = "Solicitação", Subject = "Horário do clube", Body = "Mensagem de demonstração.", CreatedAt = DateTime.UtcNow });
        data.AccessRequests.Add(new AccessRequest { ClubId = foz1.Id, Name = "Administrador Exemplo", Email = "admin@example.invalid" });
        return data;
    }
}


