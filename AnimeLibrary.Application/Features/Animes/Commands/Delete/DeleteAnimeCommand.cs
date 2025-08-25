using AnimeLibrary.Application.DTOs;
using AnimeLibrary.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeLibrary.Application.Features.Animes.Commands.Delete
{
    public record class DeleteAnimeCommand : IRequest<string>
    {
        public Guid Id { get; set; }

        public DeleteAnimeCommand(Guid id)
        {
            Id = id;
        }
    }
    
}
