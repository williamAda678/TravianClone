using backend.Models;

public class VillageDto(
    Guid Id,
    string Name,
    int X,
    int Y,
    VillageResourcesDto Resources,
    List<BuildingDto> Buildings,
    List<VillageTroopDto> Troops
);

public class VillageResourcesDto(
    int Wood,
    int Clay,
    int Iron,
    int Crop,
    DateTime LastUpdatedAt
);

public class BuildingDto(
    Guid Id,
    BuildingTypeEnum BuildingType,
    int Level
);

public class VillageTroopDto(
    int TroopTypeId,
    int Amount
);

// Requests
public class TrainTroopRequest(int TroopTypeId, int Amount);
public class UpgradeBuildingRequest(BuildingTypeEnum BuildingType);

public class TroopRequest(
    int TroopTypeId,
    int Amount
);

public class SendTroopRequest(
    Guid TargetVillageId,
    List<TroopRequest> Troops
);

public class TroopMovementDto(
    Guid Id,
    Guid FromVillageId,
    Guid ToVillageId,
    MovementTypeEnum MovementType,
    DateTime CreatedAt,
    DateTime ArrivalAt,
    List<MovementTroopDto> Troops
);

public class MovementTroopDto(
    int TroopTypeId,
    int Amount
);

public class CombatReportDto(
    Guid Id,
    Guid AttackerVillageId,
    Guid DefenderVillageId,
    string Outcome,
    List<VillageTroopDto> AttackerLosses,
    List<VillageTroopDto> DefenderLosses,
    DateTime HappenedAt
);
