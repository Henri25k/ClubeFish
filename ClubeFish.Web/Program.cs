using ClubeFish.Web;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddSingleton<ClubFishStore>();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.MapGet("/api/state", async (ClubFishStore store) => Results.Ok(await store.ReadAsync()));
app.MapPost("/api/clubs", async (Club input, ClubFishStore store) =>
{
    if (string.IsNullOrWhiteSpace(input.Name)) return Results.BadRequest(new { error = "Informe o nome do clube." });
    input.Id = Guid.NewGuid().ToString();
    await store.UpdateAsync(data => data.Clubs.Add(input));
    return Results.Created($"/api/clubs/{input.Id}", input);
});
app.MapPut("/api/clubs/{id}", async (string id, Club input, ClubFishStore store) =>
{
    var found = false;
    await store.UpdateAsync(data => { var index = data.Clubs.FindIndex(x => x.Id == id); if (index >= 0) { input.Id = id; data.Clubs[index] = input; found = true; } });
    return found ? Results.Ok(input) : Results.NotFound();
});app.MapPost("/api/members", async (Member input, ClubFishStore store) =>
{
    var data = await store.ReadAsync();
    if (!data.Clubs.Any(c => c.Id == input.ClubId)) return Results.BadRequest(new { error = "Clube não encontrado." });
    input.Id = Guid.NewGuid().ToString();
    input.Status = input.Type is "Sócio convidado" or "Simpatizante" ? "Aguardando aprovação" : "Ativo";
    input.CreatedAt = DateTime.UtcNow;
    await store.UpdateAsync(s => s.Members.Add(input));
    if (input.Status == "Ativo") await EnsureCurrentDue(store, input);
    return Results.Created($"/api/members/{input.Id}", input);
});
app.MapPut("/api/members/{id}", async (string id, Member input, ClubFishStore store) =>
{
    var found = false;
    await store.UpdateAsync(data =>
    {
        var index = data.Members.FindIndex(x => x.Id == id);
        if (index < 0) return;
        input.Id = id;
        input.Status = data.Members[index].Status;
        input.CreatedAt = data.Members[index].CreatedAt;
        data.Members[index] = input;
        found = true;
    });
    return found ? Results.Ok(input) : Results.NotFound();
});app.MapPatch("/api/members/{id}/status", async (string id, StatusChange input, ClubFishStore store) =>
{
    var found = false;
    await store.UpdateAsync(data => { var member = data.Members.FirstOrDefault(x => x.Id == id); if (member is not null) { member.Status = input.Status; found = true; } });
    return found ? Results.Ok(new { id, input.Status }) : Results.NotFound();
});
app.MapPost("/api/dependents", async (Dependent input, ClubFishStore store) =>
{
    var data = await store.ReadAsync();
    var member = data.Members.FirstOrDefault(m => m.Id == input.MemberId);
    if (member is null) return Results.BadRequest(new { error = "Associado não encontrado." });
    input.Id = Guid.NewGuid().ToString();
    await store.UpdateAsync(s => s.Dependents.Add(input));
    return Results.Created($"/api/dependents/{input.Id}", input);
});
app.MapPost("/api/events", async (ClubEvent input, ClubFishStore store) =>
{
    var data = await store.ReadAsync();
    if (!data.Clubs.Any(c => c.Id == input.ClubId)) return Results.BadRequest(new { error = "Clube não encontrado." });
    input.Id = Guid.NewGuid().ToString();
    await store.UpdateAsync(s => s.Events.Add(input));
    return Results.Created($"/api/events/{input.Id}", input);
});
app.MapPost("/api/events/{id}/interest", async (string id, EventInterest input, ClubFishStore store) =>
{
    var response = "Interesse registrado.";
    var found = false;
    await store.UpdateAsync(data =>
    {
        var item = data.Events.FirstOrDefault(x => x.Id == id);
        var member = data.Members.FirstOrDefault(x => x.Id == input.MemberId && x.Status == "Ativo");
        if (item is null || member is null) return;
        if (item.Audience == "Somente associados" && member.Status != "Ativo") { response = "Este evento é exclusivo para associados ativos."; return; }
        if (!item.Registrations.Contains(member.Id)) item.Registrations.Add(member.Id);
        found = true;
    });
    return found ? Results.Ok(new { message = response }) : Results.BadRequest(new { error = "Associado ativo ou evento não encontrado." });
});
app.MapPost("/api/dues/generate", async (DueGeneration input, ClubFishStore store) =>
{
    var data = await store.ReadAsync();
    var club = data.Clubs.FirstOrDefault(c => c.Id == input.ClubId);
    if (club is null) return Results.BadRequest(new { error = "Clube não encontrado." });
    var created = new List<Due>();
    await store.UpdateAsync(s =>
    {
        foreach (var member in s.Members.Where(m => m.ClubId == input.ClubId && m.Status == "Ativo"))
        {
            if (s.Dues.Any(d => d.MemberId == member.Id && d.Competence == input.Competence)) continue;
            var due = new Due { ClubId = input.ClubId, MemberId = member.Id, Competence = input.Competence, Amount = club.MonthlyFee, DueDate = input.DueDate };
            s.Dues.Add(due); created.Add(due);
        }
    });
    return Results.Ok(new { created = created.Count });
});app.MapPost("/api/reservations", async (Reservation input, ClubFishStore store) =>
{
    if (!DateTime.TryParse(input.Start, out var start) || !DateTime.TryParse(input.End, out var end) || end <= start)
        return Results.BadRequest(new { error = "Informe início e término válidos; o término deve ser depois do início." });
    var data = await store.ReadAsync();
    var conflict = data.Reservations.Any(r => r.ClubId == input.ClubId && r.Space == input.Space && r.Status != "Recusada" && DateTime.TryParse(r.Start, out var a) && DateTime.TryParse(r.End, out var b) && start < b && end > a);
    if (conflict) return Results.Conflict(new { error = "Este espaço já tem uma reserva nesse horário." });
    input.Id = Guid.NewGuid().ToString();
    input.Status = "Aguardando aprovação";
    await store.UpdateAsync(s => s.Reservations.Add(input));
    return Results.Created($"/api/reservations/{input.Id}", input);
});
app.MapPatch("/api/reservations/{id}/status", async (string id, StatusChange input, ClubFishStore store) =>
{
    var found = false;
    await store.UpdateAsync(data => { var item = data.Reservations.FirstOrDefault(x => x.Id == id); if (item is not null) { item.Status = input.Status; found = true; } });
    return found ? Results.Ok(new { id, input.Status }) : Results.NotFound();
});
app.MapPost("/api/messages", async (MemberMessage input, ClubFishStore store) =>
{
    if (string.IsNullOrWhiteSpace(input.Subject) || string.IsNullOrWhiteSpace(input.Body)) return Results.BadRequest(new { error = "Informe assunto e mensagem." });
    input.Id = Guid.NewGuid().ToString(); input.CreatedAt = DateTime.UtcNow; input.Status = "Aberta";
    await store.UpdateAsync(s => s.Messages.Add(input));
    return Results.Created($"/api/messages/{input.Id}", input);
});
app.MapPatch("/api/messages/{id}/status", async (string id, StatusChange input, ClubFishStore store) =>
{
    var found = false;
    await store.UpdateAsync(data => { var item = data.Messages.FirstOrDefault(x => x.Id == id); if (item is not null) { item.Status = input.Status; found = true; } });
    return found ? Results.Ok(new { id, input.Status }) : Results.NotFound();
});
app.MapPost("/api/access-requests", async (AccessRequest input, ClubFishStore store) =>
{
    var data = await store.ReadAsync();
    if (!data.Clubs.Any(c => c.Id == input.ClubId)) return Results.BadRequest(new { error = "Clube não encontrado." });
    input.Id = Guid.NewGuid().ToString(); input.Status = "Aguardando aprovação";
    await store.UpdateAsync(s => s.AccessRequests.Add(input));
    return Results.Created($"/api/access-requests/{input.Id}", input);
});
app.MapPatch("/api/access-requests/{id}/status", async (string id, StatusChange input, ClubFishStore store) =>
{
    var found = false;
    await store.UpdateAsync(data => { var item = data.AccessRequests.FirstOrDefault(x => x.Id == id); if (item is not null) { item.Status = input.Status; found = true; } });
    return found ? Results.Ok(new { id, input.Status }) : Results.NotFound();
});
app.MapPatch("/api/dues/{id}/status", async (string id, StatusChange input, ClubFishStore store) =>
{
    var found = false;
    await store.UpdateAsync(data => { var item = data.Dues.FirstOrDefault(x => x.Id == id); if (item is not null) { item.Status = input.Status; if (input.Status == "Pago") item.PaidAt = DateTime.Today.ToString("yyyy-MM-dd"); found = true; } });
    return found ? Results.Ok(new { id, input.Status }) : Results.NotFound();
});
app.Run();

static async Task EnsureCurrentDue(ClubFishStore store, Member member)
{
    await store.UpdateAsync(data =>
    {
        if (data.Dues.Any(d => d.MemberId == member.Id && d.Competence == DateTime.Now.ToString("MM/yyyy"))) return;
        var club = data.Clubs.First(c => c.Id == member.ClubId);
        data.Dues.Add(new Due { ClubId = member.ClubId, MemberId = member.Id, Competence = DateTime.Now.ToString("MM/yyyy"), Amount = club.MonthlyFee, DueDate = DateTime.Today.AddDays(10).ToString("yyyy-MM-dd") });
    });
}

public sealed class StatusChange { public string Status { get; set; } = ""; }
public sealed class EventInterest { public string MemberId { get; set; } = ""; }
public sealed class DueGeneration { public string ClubId { get; set; } = ""; public string Competence { get; set; } = ""; public string DueDate { get; set; } = ""; }



