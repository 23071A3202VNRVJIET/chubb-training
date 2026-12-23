using System;
using System.Collections.Generic;

namespace Collections_ex
{
    public class Ticket
    {
        public int TicketId { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public Ticket(int ticketId, string description, string status)
        {
            TicketId = ticketId;
            Description = description;
            Status = status;
        }
    }

    public class TechnicalSupportSystem
    {
        private Queue<Ticket> pendingQueue = new Queue<Ticket>();
        private Stack<Ticket> resolvedStack = new Stack<Ticket>();

        public TechnicalSupportSystem()
        {
            pendingQueue.Enqueue(new Ticket(101, "Password reset", "Pending"));
            pendingQueue.Enqueue(new Ticket(102, "Network issue", "Pending"));
            pendingQueue.Enqueue(new Ticket(103, "Software installation", "Pending"));
            pendingQueue.Enqueue(new Ticket(104, "Printer issue", "Pending"));
            pendingQueue.Enqueue(new Ticket(105, "Email configuration", "Pending"));
        }

        public void Run()
        {
            Console.WriteLine("=== Exercise 3: Technical Support System ===");

            // 1. Add new tickets to the queue
            AddTicket(new Ticket(106, "VPN setup", "Pending"));
            AddTicket(new Ticket(101, "Duplicate ticket", "Pending")); // Test duplicate ID

            // 2, 3, 4. Process tickets in FIFO order, mark Resolved, move to stack
            ProcessNextTicket();
            ProcessNextTicket();

            // 5. Display all pending tickets
            Console.WriteLine("\nPending Tickets:");
            foreach (Ticket t in pendingQueue)
            {
                Console.WriteLine($"  ID: {t.TicketId} | {t.Description} | Status: {t.Status}");
            }

            // 6. Display the most recently resolved ticket without removing it (Peek)
            if (resolvedStack.Count > 0)
            {
                Ticket recent = resolvedStack.Peek();
                Console.WriteLine($"\nMost Recently Resolved (Peek): ID {recent.TicketId} - {recent.Description} ({recent.Status})");
            }
            else
            {
                Console.WriteLine("\nNo resolved tickets.");
            }

            // 7. Reopen the most recently resolved ticket
            ReopenMostRecentTicket();

            // 8. Display pending and resolved ticket counts
            Console.WriteLine($"\nPending Tickets Count: {pendingQueue.Count}");
            Console.WriteLine($"Resolved Tickets Count: {resolvedStack.Count}\n");
        }

        private bool TicketIdExists(int id)
        {
            foreach (Ticket t in pendingQueue)
            {
                if (t.TicketId == id) return true;
            }
            foreach (Ticket t in resolvedStack)
            {
                if (t.TicketId == id) return true;
            }
            return false;
        }

        private void AddTicket(Ticket ticket)
        {
            if (TicketIdExists(ticket.TicketId))
            {
                Console.WriteLine($"Cannot add ticket: ID {ticket.TicketId} already exists.");
                return;
            }
            pendingQueue.Enqueue(ticket);
            Console.WriteLine($"Added ticket: ID {ticket.TicketId} - {ticket.Description}");
        }

        private void ProcessNextTicket()
        {
            if (pendingQueue.Count == 0)
            {
                Console.WriteLine("No pending tickets to process.");
                return;
            }

            Ticket ticket = pendingQueue.Dequeue();
            ticket.Status = "Resolved";
            resolvedStack.Push(ticket);
            Console.WriteLine($"Processed & Resolved: ID {ticket.TicketId} - {ticket.Description}");
        }

        private void ReopenMostRecentTicket()
        {
            if (resolvedStack.Count == 0)
            {
                Console.WriteLine("No resolved tickets to reopen.");
                return;
            }

            Ticket ticket = resolvedStack.Pop();
            ticket.Status = "Pending";
            pendingQueue.Enqueue(ticket);
            Console.WriteLine($"Reopened Ticket: ID {ticket.TicketId} - {ticket.Description} (moved back to queue as Pending)");
        }
    }
}