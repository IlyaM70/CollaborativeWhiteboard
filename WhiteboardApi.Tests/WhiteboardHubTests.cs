using Microsoft.AspNetCore.SignalR.Client;

namespace WhiteboardApi.Tests;

public class WhiteboardHubTests
{
	// IT-01: User can join a room
	[Fact]
	public async Task IT01_UserCanJoinRoom()
	{
		// Arrange
		await using var factory = new WhiteboardWebApplicationFactory();

		var connection = new HubConnectionBuilder()
			.WithUrl("http://localhost:5173/board", options =>
			{
				options.HttpMessageHandlerFactory =
					_ => factory.Server.CreateHandler();
			})
			.Build();

		try
		{
			string? receivedRoomId = null;

			connection.On<string>("JoinedRoom", roomId =>
			{
				receivedRoomId = roomId;
			});

			// Act
			await connection.StartAsync();
			await connection.InvokeAsync("JoinRoom", "test-room");

			// Assert
			Assert.Equal("test-room", receivedRoomId);
		}
		finally
		{
			await connection.DisposeAsync();
		}
	}
}