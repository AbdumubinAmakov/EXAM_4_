using System;

namespace Domain.Obshi;

public class OrdderDTO
{
    public int id{get;set;}
    public string fullname{get;set;}=string.Empty;
    public decimal amount{get;set;}
    public DateTime createdat{get;set;}
}
