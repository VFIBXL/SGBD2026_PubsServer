using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pubs.Infrastructure
{
    public class DatabaseOptions
    {
        public const string SectionName = "DBConnection";

        [Required(ErrorMessage = "ConnectionString is required.")]
        public string ConnectionString { get; set; } = string.Empty;

        [Range(1, 500, ErrorMessage = "CommandTimeout must be a positive integer.")]
        public int CommandTimeout { get; set; } = 30; // Default command timeout in seconds

    }
}
