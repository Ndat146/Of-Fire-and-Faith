// File: CharacterProgression.cs
using UnityEngine;

public static class CharacterProgression
{
    // Hàm này nhận vào dữ liệu nhân vật, lượng exp kiếm được,
    // và "công thức" lên cấp (từ SO)
    public static int AddExpAndLevelUp(CharacterData character, int expGained, CharacterProgressionData progressionData)
    {
        character.exp += expGained;
        int levelsGained = 0;

        // Vòng lặp while để xử lý trường hợp lên nhiều cấp cùng lúc
        while (character.exp >= progressionData.GetExpForLevel(character.level))
        {
            // Trừ exp cần thiết
            character.exp -= progressionData.GetExpForLevel(character.level);
            
            // Tăng cấp và cộng điểm kỹ năng
            character.level++;
            character.skillPoints++;
            levelsGained++;
        }

        // Trả về số cấp đã tăng được để hiển thị thông báo
        return levelsGained;
    }
}