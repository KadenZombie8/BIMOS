using System.Collections.Generic;
using KadenZombie8.BIMOS.Rig.Grips;
using KadenZombie8.BIMOS.Sockets;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace KadenZombie8.BIMOS.Rig
{
    public partial class AmmoPouch : ItemSlot
    {
        [AutoStaticsCleanup]
        public static AmmoPouch Instance;

        public GameObject AmmoPrefab { get; private set; }

        [SerializeField]
        private int _maxSpawnedMagazines = 5;

        private readonly List<GameObject> _spawnedMagazines = new();

        protected override void Awake()
        {
            base.Awake();

            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void SetAmmoPrefab(GameObject ammoPrefab)
        {
            AmmoPrefab = ammoPrefab;
            SetItemSlotGripsEnabled(true);
        }

        public override void StoreItem(Storable storable)
        {
            base.StoreItem(storable);
            _spawnedMagazines.Remove(storable.gameObject);
            DestroyStoredItem();
        }

        public override void RetrieveItem(TargetGrip grip)
        {
            if (AmmoPrefab == null)
                return;

            var magazine = Instantiate(AmmoPrefab);
            _spawnedMagazines.Add(magazine);
            StoredStorable = magazine.GetComponent<Storable>();

            List<GameObject> ejectedMagazines = new();
            foreach (var spawnedMagazine in _spawnedMagazines)
            {
                var plug = spawnedMagazine.GetComponentInChildren<Plug>();
                if (!plug) continue;
                if (!plug.Socket) ejectedMagazines.Add(spawnedMagazine);
            }

            while (ejectedMagazines.Count > _maxSpawnedMagazines)
            {
                var magazineToRemove = ejectedMagazines[0];
                ejectedMagazines.Remove(magazineToRemove);

                _spawnedMagazines.Remove(magazineToRemove);
                Destroy(magazineToRemove);
            }

            base.RetrieveItem(grip);

            SetItemSlotGripsEnabled(true);
        }
    }
}
