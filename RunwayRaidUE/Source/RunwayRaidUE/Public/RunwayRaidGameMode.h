#pragma once

#include "CoreMinimal.h"
#include "GameFramework/GameModeBase.h"
#include "RunwayRaidGameMode.generated.h"

class ARunwayRaidHUD;
class ARunwayRaidPlayerController;
class UMaterialInterface;
class UStaticMesh;

UENUM()
enum class ERunwayRaidPhase : uint8
{
    Show,
    Raid,
    Mess
};

UCLASS()
class RUNWAYRAIDUE_API ARunwayRaidGameMode : public AGameModeBase
{
    GENERATED_BODY()

public:
    ARunwayRaidGameMode();
    virtual void BeginPlay() override;
    virtual void Tick(float DeltaSeconds) override;

    void MovePlayer(const FVector2D& Direction, float DeltaSeconds);
    void GrabOrThrow();
    FString GetStatusText() const;

private:
    struct FCharacter
    {
        AActor* Root = nullptr;
        int32 Hearts = 3;
        FVector Home = FVector::ZeroVector;
        float SafeUntil = 0.0f;
        float StunnedUntil = 0.0f;
        float NextAttack = 0.0f;
        float WalkOffset = 0.0f;
    };

    void BuildVenue();
    void SpawnCast();
    void EnterPhase(ERunwayRaidPhase NewPhase);
    void AdvancePhase();
    void DamageModel(int32 ModelIndex);
    int32 NearestStandingModel(const FVector& From) const;
    int32 StandingModels() const;
    AActor* AddPrimitive(const FString& Name, UStaticMesh* Mesh, const FVector& Location,
        const FVector& Scale, UMaterialInterface* Material, AActor* Parent = nullptr);
    void AddFlower(const FVector& Location, const FLinearColor& Color, float Size);

    UPROPERTY()
    TObjectPtr<UStaticMesh> CubeMesh;
    UPROPERTY()
    TObjectPtr<UStaticMesh> SphereMesh;
    UPROPERTY()
    TObjectPtr<UStaticMesh> CylinderMesh;
    UPROPERTY()
    TObjectPtr<UMaterialInterface> ModelMaterial;
    UPROPERTY()
    TObjectPtr<UMaterialInterface> RaiderMaterial;
    UPROPERTY()
    TObjectPtr<UMaterialInterface> GoldMaterial;
    UPROPERTY()
    TObjectPtr<UMaterialInterface> FlowerMaterial;
    UPROPERTY()
    TObjectPtr<AActor> PlayerActor;

    TArray<FCharacter> Models;
    TArray<FCharacter> Raiders;
    ERunwayRaidPhase Phase = ERunwayRaidPhase::Show;
    float PhaseElapsed = 0.0f;
    float MatchTime = 0.0f;
    int32 HeldRaider = INDEX_NONE;
    int32 ModelWins = 0;
    int32 StaticWins = 0;
    FString Status;
};
