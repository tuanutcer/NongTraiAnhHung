using UnityEngine;
using NongTraiAnhHung.Area;
using NongTraiAnhHung.Family;

namespace NongTraiAnhHung.Core
{
    public class BattleTestBootstrap : MonoBehaviour
    {
        [SerializeField] private WaveManager waveManager;
        [SerializeField] private FamilyManager familyManager;
        [SerializeField] private AreaManager areaManager;
        [Range(1, 5)][SerializeField] private int startAreaNumber = 1;

        private void Start()
        {
            familyManager.SetUnlocked(MemberType.Bo);
            familyManager.SetUnlocked(MemberType.Me);
            familyManager.SetUnlocked(MemberType.ConTrai);
            familyManager.SetUnlocked(MemberType.ConGai);

            foreach (var member in familyManager.ActiveMembers())
                member.ApplyStats(0, 0, 0, 0);

            areaManager.LoadFrom(startAreaNumber, 5);
            waveManager.StartArea();
        }
    }
}