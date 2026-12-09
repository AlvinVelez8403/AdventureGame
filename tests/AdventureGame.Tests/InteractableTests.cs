using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class InteractableTests
{
   [Fact]
   public void TreasureChest_RequiresKeyUnlocksOnceAndPlacesTreasureInRoom()
   {
      Room room = new Room("Inner Hall", "A quiet hall.");
      Item key = new Item("Chest Key", "A brass key.");
      Item treasure = new Item("Treasure", "A golden relic.");
      TreasureChest chest = new TreasureChest("Treasure Chest", key, treasure);
      room.PlaceChest(chest);

      Player player = new Player(room);

      Assert.Equal("Treasure Chest", chest.Name);
      Assert.True(chest.IsLocked);
      Assert.False(chest.IsOpen);
      Assert.Same(treasure, chest.ContainedTreasure);
      Assert.Same(chest, room.FindOpenable("treasure chest"));

      Assert.False(chest.TryOpen(player, out string lockedMessage));
      Assert.Equal("The Treasure Chest is locked. You need its key.", lockedMessage);
      Assert.True(chest.IsLocked);
      Assert.False(chest.IsOpen);
      Assert.Null(room.FindItem("Treasure"));

      room.PlaceItem(key);
      Assert.True(player.TryTake("Chest Key", out _));

      Assert.True(chest.TryOpen(player, out string openedMessage));
      Assert.Equal("You unlock and open the Treasure Chest. The Treasure is now in Inner Hall.", openedMessage);
      Assert.False(chest.IsLocked);
      Assert.True(chest.IsOpen);
      Assert.Null(chest.ContainedTreasure);
      Assert.Same(treasure, room.FindItem("Treasure"));

      Assert.False(chest.TryOpen(player, out string alreadyOpenMessage));
      Assert.Equal("The Treasure Chest is already open.", alreadyOpenMessage);
   }

   [Fact]
   public void TreasureChest_ConstructorRejectsNullArguments()
   {
      Item key = new Item("Chest Key", "A brass key.");
      Item treasure = new Item("Treasure", "A golden relic.");

      Assert.Throws<ArgumentNullException>(() => new TreasureChest(null!, key, treasure));
      Assert.Throws<ArgumentNullException>(() => new TreasureChest("Chest", null!, treasure));
      Assert.Throws<ArgumentNullException>(() => new TreasureChest("Chest", key, null!));
   }

   [Fact]
   public void Room_EnforcesSingleChestAndFindOpenableChecksDoorsAndChests()
   {
      Room hall = new Room("Hall", "A lit hall.");
      Room sideRoom = new Room("Side Room", "A lit side room.");
      hall.Connect(Room.EAST, sideRoom);

      Item key = new Item("Iron Key", "A key.");
      Door door = new Door("Iron Door", key);
      hall.AttachDoor(Room.EAST, door);

      Item chestKey = new Item("Chest Key", "A brass key.");
      Item treasure = new Item("Treasure", "A relic.");
      TreasureChest chest = new TreasureChest("Treasure Chest", chestKey, treasure);
      hall.PlaceChest(chest);

      Assert.Same(door, hall.FindOpenable("iron door"));
      Assert.Same(chest, hall.FindOpenable("TREASURE CHEST"));
      Assert.Null(hall.FindOpenable("missing"));

      Assert.Throws<ArgumentNullException>(() => hall.PlaceChest(null!));
      Assert.Throws<InvalidOperationException>(() =>
         hall.PlaceChest(new TreasureChest("Second Chest", chestKey, new Item("Gem", "A gem."))));
   }

   [Fact]
   public void OpenCommand_OpensDoorAndTreasureChestPolymorphically()
   {
      Room hall = new Room("Hall", "A lit hall.");
      Room eastRoom = new Room("East Room", "A lit east room.");
      hall.Connect(Room.EAST, eastRoom);

      Item key = new Item("Chest Key", "A key.");
      Item treasure = new Item("Treasure", "A relic.");
      Door door = new Door("Oak Door");
      TreasureChest chest = new TreasureChest("Treasure Chest", key, treasure);

      hall.AttachDoor(Room.EAST, door);
      hall.PlaceChest(chest);
      hall.PlaceItem(key);

      Player player = new Player(hall);
      ICommand openCommand = new OpenCommand();

      string doorOutput = Capture(() => openCommand.Execute(player, "OAK DOOR"));
      Assert.Contains("You open the Oak Door.", doorOutput);
      Assert.True(door.IsOpen);

      string lockedChestOutput = Capture(() => openCommand.Execute(player, "TREASURE CHEST"));
      Assert.Contains("The Treasure Chest is locked. You need its key.", lockedChestOutput);

      Assert.True(player.TryTake("Chest Key", out _));
      string unlockedChestOutput = Capture(() => openCommand.Execute(player, "TREASURE CHEST"));
      Assert.Contains("You unlock and open the Treasure Chest. The Treasure is now in Hall.", unlockedChestOutput);
      Assert.Same(treasure, hall.FindItem("Treasure"));
   }

   [Fact]
   public void ShowRoom_DisplaysContainerStateAndMainLoopTriggersVictoryWhenTreasureTaken()
   {
      Room hall = new Room("Inner Hall", "A quiet hall.");
      Item key = new Item("Chest Key", "A brass key.");
      Item treasure = new Item("Treasure", "An ornate golden relic.");
      TreasureChest chest = new TreasureChest("Treasure Chest", key, treasure);

      hall.PlaceItem(key);
      hall.PlaceChest(chest);

      Player player = new Player(hall);
      string roomOutput = Capture(() => Program.ShowRoom(player));
      Assert.Contains("Container: Treasure Chest (locked)", roomOutput);

      string input = string.Join(Environment.NewLine, new[]
      {
         "GO EAST",
         "TAKE LAMP",
         "USE LAMP",
         "GO NORTH",
         "TAKE IRON KEY",
         "GO SOUTH",
         "OPEN IRON DOOR",
         "GO EAST",
         "TAKE WEAPON",
         "INTERACT LEVER",
         "GO NORTH",
         "USE WEAPON ON GOBLIN",
         "GO EAST",
         "TAKE CHEST KEY",
         "OPEN TREASURE CHEST",
         "TAKE TREASURE"
      }) + Environment.NewLine;

      TextReader originalIn = Console.In;
      using StringReader reader = new StringReader(input);
      string consoleOutput;

      try
      {
         Console.SetIn(reader);
         consoleOutput = Capture(Program.Main);
      }
      finally
      {
         Console.SetIn(originalIn);
      }

      Assert.Contains("You recovered the Treasure. Victory!", consoleOutput);
   }

   private static string Capture(Action action)
   {
      TextWriter original = Console.Out;
      using StringWriter output = new StringWriter();

      try
      {
         Console.SetOut(output);
         action();
      }
      finally
      {
         Console.SetOut(original);
      }

      return output.ToString();
   }
}