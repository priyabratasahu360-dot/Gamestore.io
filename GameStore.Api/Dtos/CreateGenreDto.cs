using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;
public record CreateGenreDto(
    [Required][StringLength(20)]string Name
);