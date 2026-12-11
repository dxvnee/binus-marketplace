using System.ComponentModel.DataAnnotations;

﻿namespace BinusMarketplace.Api.Features.Comments.Dtos;

public class CreateCommentRequest
{
    [Required(ErrorMessage = "Komentar tidak boleh kosong")]
    [MaxLength(AppConstants.MaxCommentLength, ErrorMessage = "Komentar maksimal 500 karakter")]
    public string Text { get; set; } = "";
}

public record CommentDto(int Id, int UserId, string Name, string Text, bool IsSeller, DateTime CreatedAt);
