namespace AuraDock.UseCases.Computer.Printing;

public sealed record PrintJob(int Id, string Document, string User, int Pages);
