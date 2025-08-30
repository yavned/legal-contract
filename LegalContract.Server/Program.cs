using LegalContract.Server.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CRUD Endpoints
// In-memory storage for legal contracts
var contracts = new List<LegalContractEntity>
{
    new LegalContractEntity
    {
        Id = Guid.NewGuid(),
        AuthorName = "King John of England",
        LegalEntityName = "Magna Carta",
        Description = "A charter of rights agreed to by King John of England in 1215, often seen as a cornerstone of constitutional governance.",
        CreatedAt = new DateTime(1215, 6, 15),
    },
    new LegalContractEntity
    {
        Id = Guid.NewGuid(),
        AuthorName = "Thomas Jefferson",
        LegalEntityName = "Declaration of Independence",
        Description = "The declaration adopted on July 4, 1776, announcing that the thirteen American colonies regarded themselves as independent states.",
        CreatedAt = new DateTime(1776, 7, 4),
        UpdatedAt = new DateTime(1776, 7, 5) // Just for fun
    },
    new LegalContractEntity
    {
        Id = Guid.NewGuid(),
        AuthorName = "Constitutional Convention Delegates",
        LegalEntityName = "U.S. Constitution",
        Description = "The supreme law of the United States, drafted in 1787 and establishing America's national government and fundamental laws.",
        CreatedAt = new DateTime(1787, 9, 17),
        UpdatedAt = new DateTime(1791, 12, 15) // Bill of Rights ratification
    },
    new LegalContractEntity
    {
        Id = Guid.NewGuid(),
        AuthorName = "Napoleon Bonaparte",
        LegalEntityName = "Napoleonic Code",
        Description = "Civil code established in 1804 under Napoleon, influencing modern legal systems worldwide.",
        CreatedAt = new DateTime(1804, 3, 21),
        UpdatedAt = new DateTime(1807, 1, 1) // Example later amendment
    },
    new LegalContractEntity
    {
        Id = Guid.NewGuid(),
        AuthorName = "United Nations",
        LegalEntityName = "Universal Declaration of Human Rights",
        Description = "Adopted by the United Nations General Assembly in 1948, setting out fundamental human rights to be universally protected.",
        CreatedAt = new DateTime(1948, 12, 10),
    }
};

// Get all contracts
app.MapGet("/api/legalcontract", () => contracts)
    .WithName("GetAllContracts")
    .WithOpenApi();

// Get contract by id
app.MapGet("/api/legalcontract/{id}", (Guid id) =>
{
    var contract = contracts.FirstOrDefault(c => c.Id == id);
    return contract is not null ? Results.Ok(contract) : Results.NotFound();
})
.WithName("GetContractById")
.WithOpenApi();

// Create contract
app.MapPost("/api/legalcontract", (LegalContractCreateDto dto) =>
{
    var contract = new LegalContractEntity
    {
        Id = Guid.NewGuid(),
        AuthorName = dto.AuthorName,
        LegalEntityName = dto.LegalEntityName,
        Description = dto.Description,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = null
    };
    contracts.Add(contract);
    return Results.Created($"/api/legalcontract/{contract.Id}", contract);
})
.WithName("CreateContract")
.WithOpenApi();

// Update contract
app.MapPut("/api/legalcontract/{id}", (Guid id, LegalContractUpdateDto dto) =>
{
    var contract = contracts.FirstOrDefault(c => c.Id == id);
    if (contract is null) return Results.NotFound();

    contract.AuthorName = dto.AuthorName;
    contract.LegalEntityName = dto.LegalEntityName;
    contract.Description = dto.Description;
    contract.UpdatedAt = DateTime.UtcNow;
    return Results.Ok(contract);
})
.WithName("UpdateContract")
.WithOpenApi();

// Delete contract
app.MapDelete("/api/legalcontract/{id}", (Guid id) =>
{
    var contract = contracts.FirstOrDefault(c => c.Id == id);
    if (contract is null) return Results.NotFound();

    contracts.Remove(contract);
    return Results.NoContent();
})
.WithName("DeleteContract")
.WithOpenApi();

app.MapFallbackToFile("/index.html");

app.Run();

