using System;
using System.Collections.Generic;

namespace LibraryManagementSystem.Models;

public partial class BookIssue
{
    public int Id { get; set; }

    public int? BookId { get; set; }

    public DateTime? IssuedDate { get; set; }

    public DateTime? ReturnedDate { get; set; }

    public virtual Book? Book { get; set; }
}
