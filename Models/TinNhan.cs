using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TuVanTrucTuyen.Models;

public class TinNhan
{
    [Key]
    public int MaTinNhan { get; set; }

    [ForeignKey("TuVan"), Required]
    public int MaTuVan { get; set; }

    [Required]
    public string NoiDung { get; set; }

    [Required]
    public DateTime NgayGui { get; set; }

    public TuVan TuVan { get; set; }
}