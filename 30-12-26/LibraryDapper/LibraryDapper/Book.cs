using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryDapper;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int AvailableCopies { get; set; }
}