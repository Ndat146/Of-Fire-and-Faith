// Bạn có thể đặt struct này ở đầu file WaveData.cs
[System.Serializable] // Dòng này để nó có thể hiển thị trong Inspector
public struct MonsterSpawnInfo
{
    public MonsterData monsterData; // Loại quái
    public int count; // Số lượng
}