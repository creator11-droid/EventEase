using System;
using System.ComponentModel.DataAnnotations;

public class EventModel
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(100, ErrorMessage = "Title must be less than 100 characters")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Date is required")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Location is required")]
    [StringLength(200, ErrorMessage = "Location must be less than 200 characters")]
    public string Location { get; set; }

    [StringLength(500, ErrorMessage = "Description must be less than 500 characters")]
    public string Description { get; set; }
}
