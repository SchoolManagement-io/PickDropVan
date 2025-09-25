using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using System.Linq;

namespace PickDropVan.Hubs
{
    /// <summary>
    /// SignalR Hub for handling chat communication
    /// </summary>
    public class ChatHub : Hub
    {
        private static Dictionary<string, string> _userConnections = new Dictionary<string, string>();
        private static Dictionary<string, List<string>> _activeChats = new Dictionary<string, List<string>>();
        
        /// <summary>
        /// Sends a message to all clients
        /// </summary>
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
        
        /// <summary>
        /// Sends a message to a specific user
        /// </summary>
        public async Task SendPrivateMessage(string userId, string message)
        {
            if (_userConnections.TryGetValue(userId, out string connectionId))
            {
                await Clients.Client(connectionId).SendAsync("ReceiveMessage", "Support Agent", message);
            }
        }
        
        /// <summary>
        /// Notifies clients that a user is typing
        /// </summary>
        public async Task UserTyping()
        {
            await Clients.Others.SendAsync("UserTyping");
        }
        
        /// <summary>
        /// Returns the connection ID to the caller
        /// </summary>
        public string GetConnectionId()
        {
            return Context.ConnectionId;
        }
        
        /// <summary>
        /// Registers a user connection
        /// </summary>
        public async Task RegisterUser(string userId)
        {
            if (!string.IsNullOrEmpty(userId))
            {
                if (_userConnections.ContainsKey(userId))
                {
                    _userConnections[userId] = Context.ConnectionId;
                }
                else
                {
                    _userConnections.Add(userId, Context.ConnectionId);
                }
                
                await Clients.Caller.SendAsync("RegistrationConfirmed", userId);
            }
        }
        
        /// <summary>
        /// Creates a new chat session between a customer and an agent
        /// </summary>
        public async Task CreateChatSession(string customerId, string agentId)
        {
            string sessionId = Guid.NewGuid().ToString();
            
            // Store chat participants
            _activeChats[sessionId] = new List<string> { customerId, agentId };
            
            // Notify users of new chat session
            await SendToChatParticipants(sessionId, "ChatSessionCreated", sessionId);
        }
        
        /// <summary>
        /// Sends a message within a chat session
        /// </summary>
        public async Task SendChatMessage(string sessionId, string sender, string message)
        {
            if (_activeChats.TryGetValue(sessionId, out List<string> participants))
            {
                await SendToChatParticipants(sessionId, "ReceiveChatMessage", sender, message);
            }
        }
        
        /// <summary>
        /// Helper to send to all participants in a chat
        /// </summary>
        private async Task SendToChatParticipants(string sessionId, string method, params object[] args)
        {
            if (_activeChats.TryGetValue(sessionId, out List<string> participants))
            {
                foreach (var userId in participants)
                {
                    if (_userConnections.TryGetValue(userId, out string connectionId))
                    {
                        await Clients.Client(connectionId).SendAsync(method, args);
                    }
                }
            }
        }
        
        /// <summary>
        /// Called when a connection is established
        /// </summary>
        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync("Connected", Context.ConnectionId);
            await base.OnConnectedAsync();
        }
        
        /// <summary>
        /// Called when a connection is terminated
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // Remove the user connection
            string userId = _userConnections.FirstOrDefault(x => x.Value == Context.ConnectionId).Key;
            
            if (!string.IsNullOrEmpty(userId))
            {
                _userConnections.Remove(userId);
                
                // Remove user from active chats
                foreach (var sessionId in _activeChats.Keys.ToList())
                {
                    if (_activeChats[sessionId].Contains(userId))
                    {
                        _activeChats[sessionId].Remove(userId);
                        
                        // Notify other participants
                        await SendToChatParticipants(sessionId, "UserDisconnected", userId);
                        
                        // Remove chat if empty
                        if (_activeChats[sessionId].Count == 0)
                        {
                            _activeChats.Remove(sessionId);
                        }
                    }
                }
            }
            
            await base.OnDisconnectedAsync(exception);
        }
    }
} 