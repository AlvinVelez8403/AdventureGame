using System;
using System.IO;
using Xunit;
using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class DoorTests
{
   [Fact]
   public void UnlockedDoor_OpensAndBlocksOrPermitsMovementProperly()
   {
      Room start = new Room("Start", "Starting room.");
      Room next = new Room("Next", "Next room.");
      start.Connect(EAST, next);

      Door door = new Door("Wooden Door");
      start.AttachDoor(EAST, door);

      Assert.False(door.IsLocked);
      Assert.False(door.IsOpen);

      Player player = new Player(start);
      bool movedWhileClosed = player.TryMove(EAST, out string blockedMessage);

      Assert.False(movedWhileClosed);
      Assert.Same(start, player.CurrentRoom);
      Assert.Null(player.ReturnDirection);
      Assert.Contains("closed", blockedMessage, StringComparison.OrdinalIgnoreCase);

      bool opened = door.TryOpen(player, out string openMessage);
      Assert.True(opened);
      Assert.True(door.IsOpen);
      Assert.Contains("open", openMessage, StringComparison.OrdinalIgnoreCase);

      bool movedAfterOpen = player.TryMove(EAST, out string moveMessage);
      Assert.True(movedAfterOpen);
      Assert.Same(next, player.CurrentRoom);
      Assert.Equal(WEST, player.ReturnDirection);
      Assert.Contains("Next", moveMessage, StringComparison.OrdinalIgnoreCase);
   }

   [Fact]
   public void LockedDoor_RequiresExactKeyReferenceWithoutConsumingKey()
   {
      Room start = new Room("Start", "Starting room.");
      Room vault = new Room("Vault", "Locked vault.");
      start.Connect(NORTH, vault);

      Item realKey = new Item("Iron Key", "A heavy iron key.");
      Item fakeKey = new Item("Iron Key", "A fake iron key.");
      Door door = new Door("Iron Door", realKey);
      start.AttachDoor(NORTH, door);

      Assert.True(door.IsLocked);
      Assert.False(door.IsOpen);

      Player player = new Player(start);
      player.TryTake("Iron Key", out _);

      // Colocamos la llave falsa en el cuarto para que el jugador la tome
      Item droppedFake = new Item("Iron Key", "Different instance.");
      start.PlaceItem(droppedFake);
      Player wrongKeyPlayer = new Player(start);
      wrongKeyPlayer.TryTake("Iron Key", out _);

      bool openedWithWrongKey = door.TryOpen(wrongKeyPlayer, out string wrongKeyMsg);
      Assert.False(openedWithWrongKey);
      Assert.True(door.IsLocked);
      Assert.False(door.IsOpen);
      Assert.Contains("locked", wrongKeyMsg, StringComparison.OrdinalIgnoreCase);

      // Ahora probamos con un jugador que tiene la llave real
      Item exactKey = new Item("Iron Key", "Exact key.");
      Door exactDoor = new Door("Iron Door", exactKey);
      Room r1 = new Room("R1", "Room 1");
      Room r2 = new Room("R2", "Room 2");
      r1.Connect(EAST, r2);
      r1.AttachDoor(EAST, exactDoor);

      r1.PlaceItem(exactKey);
      Player rightKeyPlayer = new Player(r1);
      Assert.True(rightKeyPlayer.TryTake("Iron Key", out _));
      Assert.Single(rightKeyPlayer.Inventory);

      bool openedWithRightKey = exactDoor.TryOpen(rightKeyPlayer, out string unlockedMsg);
      Assert.True(openedWithRightKey);
      Assert.False(exactDoor.IsLocked);
      Assert.True(exactDoor.IsOpen);
      Assert.Contains("unlock", unlockedMsg, StringComparison.OrdinalIgnoreCase);
      Assert.Single(rightKeyPlayer.Inventory);

      // Intentar abrir una puerta ya abierta
      bool openedAgain = exactDoor.TryOpen(rightKeyPlayer, out string alreadyOpenMsg);
      Assert.False(openedAgain);
      Assert.Contains("already open", alreadyOpenMsg, StringComparison.OrdinalIgnoreCase);

      _ = fakeKey;
      _ = realKey;
      _ = player;
   }

   [Fact]
   public void AttachDoor_RejectsDuplicateOrMissingReciprocalPassage()
   {
      Room a = new Room("A", "Room A");
      Room b = new Room("B", "Room B");
      Door door1 = new Door("Door 1");
      Door door2 = new Door("Door 2");

      // Sin conexión recíproca
      Assert.Throws<InvalidOperationException>(() => a.AttachDoor(EAST, door1));

      // Conectamos y asociamos una puerta
      a.Connect(EAST, b);
      a.AttachDoor(EAST, door1);

      Assert.Same(door1, a.GetDoor(EAST));
      Assert.Same(door1, b.GetDoor(WEST));
      Assert.Same(door1, a.FindDoor("door 1"));
      Assert.Same(door1, b.FindDoor("DOOR 1"));

      // Duplicada en el mismo pasaje (desde A o desde B)
      Assert.Throws<InvalidOperationException>(() => a.AttachDoor(EAST, door2));
      Assert.Throws<InvalidOperationException>(() => b.AttachDoor(WEST, door2));
   }

   [Fact]
   public void OpenCommand_ValidatesArgumentsAndOpensDoor()
   {
      Room roomA = new Room("Room A", "First room");
      Room roomB = new Room("Room B", "Second room");
      roomA.Connect(EAST, roomB);

      Door door = new Door("Oak Door");
      roomA.AttachDoor(EAST, door);

      Player player = new Player(roomA);
      OpenCommand cmd = new OpenCommand();

      Assert.False(cmd.HasValidArguments(new[] { "OPEN" }, out string missingArgMsg));
      Assert.NotEmpty(missingArgMsg);

      Assert.True(cmd.HasValidArguments(new[] { "OPEN", "OAK", "DOOR" }, out string validMsg));
      Assert.Equal(string.Empty, validMsg);

      StringWriter output = new StringWriter();
      TextWriter originalOut = Console.Out;
      Console.SetOut(output);

      try
      {
         cmd.Execute(player, "Missing Door");
         Assert.False(door.IsOpen);

         cmd.Execute(player, "Oak Door");
         Assert.True(door.IsOpen);
      }
      finally
      {
         Console.SetOut(originalOut);
      }

      Assert.Contains("open", output.ToString(), StringComparison.OrdinalIgnoreCase);
   }

   [Fact]
   public void ShowRoom_RespectsDarknessAndDisplaysDoorStatus()
   {
      Room gallery = new Room("Gallery", "Main gallery.");
      Room storage = new Room("Storage", "Storage room.");
      gallery.Connect(EAST, storage);

      Item key = new Item("Iron Key", "Key");
      Door ironDoor = new Door("Iron Door", key);
      gallery.AttachDoor(EAST, ironDoor);

      Room darkRoom = new Room("Dark Room", "Pitch black.", false);
      Player darkPlayer = new Player(darkRoom);

      StringWriter darkOutput = new StringWriter();
      TextWriter originalOut = Console.Out;
      Console.SetOut(darkOutput);

      try
      {
         Program.ShowRoom(darkPlayer);
      }
      finally
      {
         Console.SetOut(originalOut);
      }

      string darkText = darkOutput.ToString();
      Assert.Contains("dark", darkText, StringComparison.OrdinalIgnoreCase);
      Assert.DoesNotContain("Iron Door", darkText, StringComparison.OrdinalIgnoreCase);

      Player litPlayer = new Player(gallery);
      StringWriter litOutput = new StringWriter();
      Console.SetOut(litOutput);

      try
      {
         Program.ShowRoom(litPlayer);
      }
      finally
      {
         Console.SetOut(originalOut);
      }

      string litText = litOutput.ToString();
      Assert.Contains("EAST door: Iron Door (locked)", litText);
   }
}