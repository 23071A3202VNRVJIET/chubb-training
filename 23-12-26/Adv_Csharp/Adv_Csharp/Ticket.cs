using System;
using System.Collections.Generic;

namespace Adv_Csharp
{
    public class SupportTicket
    {
        public int TicketId { get; set; }
        public string Description { get; set; } = "";
        public int Priority { get; set; }
        public string Status { get; set; } = "";
    }

    public class TicketClassification
    {
        // 1. Switch expression to classify priorities
        public string ClassifyPriority(int priority) => priority switch
        {
            1 => "Critical",
            2 => "High",
            3 => "Medium",
            4 => "Low",
            _ => "Invalid"
        };

        public void EvaluateTicket(SupportTicket? ticket)
        {
            // 3. Null pattern matching
            if (ticket is null)
            {
                Console.WriteLine("   Ticket is missing (null).");
                return;
            }

            string classification = ClassifyPriority(ticket.Priority);

            // 2. Property pattern matching for Priority 1 and Status "Open"
            string extraNote = ticket is { Priority: 1, Status: "Open" }
                ? " [URGENT: Immediate action required!]"
                : "";

            // 4. Display classification
            Console.WriteLine($"   ID {ticket.TicketId}: {ticket.Description} | Status: {ticket.Status} | Priority: {classification}{extraNote}");
        }

        public void Run()
        {
            Console.WriteLine("=== Exercise 6: Ticket Classification using Pattern Matching ===");

            List<SupportTicket?> tickets = new List<SupportTicket?>
            {
                new SupportTicket { TicketId = 1, Description = "Server down", Priority = 1, Status = "Open" },
                new SupportTicket { TicketId = 2, Description = "Login issue", Priority = 2, Status = "In Progress" },
                new SupportTicket { TicketId = 3, Description = "Password reset", Priority = 3, Status = "Open" },
                new SupportTicket { TicketId = 4, Description = "UI alignment", Priority = 4, Status = "Closed" },
                new SupportTicket { TicketId = 5, Description = "Unknown error", Priority = 9, Status = "Open" },
                null // Missing ticket to test null pattern matching
            };

            foreach (var ticket in tickets)
            {
                EvaluateTicket(ticket);
            }

            Console.WriteLine();
        }
    }
}