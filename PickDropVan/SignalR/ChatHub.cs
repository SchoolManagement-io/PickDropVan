using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace PickDropVan.SignalR
{
    public class ChatHub : Hub
    {
        private static readonly Dictionary<string, List<string>> _customerGroups = new Dictionary<string, List<string>>();
        private static readonly Dictionary<string, string> _connectedAgents = new Dictionary<string, string>();

        /// <summary>
        /// Adds a customer to their specific chat group
        /// </summary>
        public async Task JoinCustomerGroup(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
                return;

            // Add to customer-specific group
            await Groups.AddToGroupAsync(Context.ConnectionId, GetCustomerGroupName(customerId));

            // Store connection in dictionary
            if (!_customerGroups.ContainsKey(customerId))
            {
                _customerGroups[customerId] = new List<string>();
            }

            _customerGroups[customerId].Add(Context.ConnectionId);

            // Notify any connected agents for this customer
            foreach (var agent in _connectedAgents.Where(a => a.Value == customerId))
            {
                await Clients.Client(agent.Key).SendAsync("CustomerJoined", customerId);
            }
        }

        /// <summary>
        /// Adds an agent to a customer's chat group
        /// </summary>
        public async Task JoinAsAgent(string agentName, string customerId)
        {
            if (string.IsNullOrEmpty(agentName) || string.IsNullOrEmpty(customerId))
                return;
                
            // Add to customer-specific group
            await Groups.AddToGroupAsync(Context.ConnectionId, GetCustomerGroupName(customerId));
            
            // Store agent connection
            _connectedAgents[Context.ConnectionId] = customerId;
            
            // Notify the customer that an agent has joined
            await Clients.Group(GetCustomerGroupName(customerId))
                .SendAsync("AgentJoined", agentName);
        }

        /// <summary>
        /// Sends a message to a customer's chat group
        /// </summary>
        public async Task SendMessage(string customerId, string message)
        {
            if (string.IsNullOrEmpty(customerId) || string.IsNullOrEmpty(message))
                return;
                
            string sender = GetSenderName();
            bool isAgent = _connectedAgents.ContainsKey(Context.ConnectionId);
            
            // Send to all connections in the group
            await Clients.Group(GetCustomerGroupName(customerId))
                .SendAsync("ReceiveMessage", sender, message, DateTime.Now);
            
            // Store message in database (not implemented in this sample)
            await StoreMessage(customerId, sender, message, isAgent);
        }

        /// <summary>
        /// Notifies when a customer is typing
        /// </summary>
        public async Task CustomerIsTyping(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
                return;
                
            // Only notify agents
            foreach (var agent in _connectedAgents.Where(a => a.Value == customerId))
            {
                await Clients.Client(agent.Key).SendAsync("CustomerIsTyping", customerId);
            }
        }

        /// <summary>
        /// Notifies when a customer stops typing
        /// </summary>
        public async Task CustomerStoppedTyping(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
                return;
                
            // Only notify agents
            foreach (var agent in _connectedAgents.Where(a => a.Value == customerId))
            {
                await Clients.Client(agent.Key).SendAsync("CustomerStoppedTyping", customerId);
            }
        }

        /// <summary>
        /// Notifies when an agent is typing
        /// </summary>
        public async Task AgentIsTyping(string customerId)
        {
            if (string.IsNullOrEmpty(customerId) || !_connectedAgents.ContainsKey(Context.ConnectionId))
                return;
                
            // Notify everyone in the customer group
            await Clients.Group(GetCustomerGroupName(customerId))
                .SendAsync("AgentIsTyping");
        }

        /// <summary>
        /// Handles disconnection
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // Check if this is an agent connection
            if (_connectedAgents.TryGetValue(Context.ConnectionId, out string customerId))
            {
                string agentName = GetSenderName();
                
                // Notify the customer that the agent has left
                await Clients.Group(GetCustomerGroupName(customerId))
                    .SendAsync("AgentLeft", agentName);
                    
                // Remove from dictionary
                _connectedAgents.Remove(Context.ConnectionId);
            }
            else
            {
                // Find and remove customer connection
                foreach (var group in _customerGroups)
                {
                    if (group.Value.Contains(Context.ConnectionId))
                    {
                        group.Value.Remove(Context.ConnectionId);
                        
                        // If no more connections for this customer, notify agents
                        if (group.Value.Count == 0)
                        {
                            foreach (var agent in _connectedAgents.Where(a => a.Value == group.Key))
                            {
                                await Clients.Client(agent.Key).SendAsync("CustomerLeft", group.Key);
                            }
                        }
                        
                        break;
                    }
                }
            }
            
            await base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// Gets the group name for a customer
        /// </summary>
        private string GetCustomerGroupName(string customerId)
        {
            return $"customer_{customerId}";
        }

        /// <summary>
        /// Gets the sender name from connection data
        /// </summary>
        private string GetSenderName()
        {
            // In a real implementation, you would get this from claims or a database
            // For simplicity, we'll use a fallback name
            return Context.User?.Identity?.Name ?? "Support Agent";
        }

        /// <summary>
        /// Stores a message in the database
        /// </summary>
        private Task StoreMessage(string customerId, string sender, string message, bool isAgent)
        {
            // In a real implementation, you would store the message in a database
            // For this sample, we'll just return a completed task
            return Task.CompletedTask;
        }
    }
} 