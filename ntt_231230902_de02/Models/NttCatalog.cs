using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ntt_231230902_de02.Models;

public partial class NttCatalog
{
    public string NttId { get; set; } = null!;

    public string? NttCateName { get; set; }
    [Required(ErrorMessage = "Giá không được để trống")]
    [Range(100, 5000, ErrorMessage = "Giá phải nằm trong khoảng từ 100 đến 5000")]
    public double? NttCatePrice { get; set; }

    public int? NttCateQty { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên file ảnh")]
    [RegularExpression(@"^.*\.(jpg|jpeg|png|gif)$", ErrorMessage = "Tên file ảnh phải có đuôi .jpg, .jpeg, .png hoặc .gif")]
    public string? NttPicture { get; set; }

    public bool? NttCateActive { get; set; }

    [NotMapped]
    public IFormFile? UploadImage { get; set; }
}
