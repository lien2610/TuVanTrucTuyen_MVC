using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TuVanTrucTuyen.Models;

public class DanhGia
{
    [Key]
    public int MaDanhGia { get; set; }

    [ForeignKey("TuVan"), Required]
    public int MaTuVan { get; set; }

    [Required, Range(1, 5)]
    public int SoSao { get; set; }

    public string BinhLuan { get; set; }

    [Required]
    public DateTime NgayDanhGia { get; set; }

    public TuVan TuVan { get; set; }



}