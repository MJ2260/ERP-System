using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MJERPBusinessLayer.AI.Services.Interfaces
{
    public interface IOpenAIService
    {
        Task<string> GetCompletionAsync(
            string prompt,
            string model
        );
    }
}
