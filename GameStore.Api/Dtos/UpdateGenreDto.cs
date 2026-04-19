using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;
public record UpdateGenreDto(
    [Required][StringLength(20)]string Name
);